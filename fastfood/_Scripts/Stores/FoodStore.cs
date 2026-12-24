using Godot;
using System.Collections.Generic;
using System.Linq;

// Uma barraca. Guarda as comidas compradas, abastece o balcão e recebe os clientes
public partial class FoodStore : FloatingWindow
{
    // Grupo com todas as barracas da cena
    public const string GroupName = "Stores";

    private const string OwnedKey = "owned_foods";
    private const string EquippedKey = "equipped_foods";

    // Volume dos clientes de uma barraca com Atendente, que funciona sozinha
    private const float AutomaticVolume = -12f;

    // Tempo entre uma comida e outra ao repor o balcão, em segundos
    private const float StockInterval = 0.07f;

    // Avisa que algo foi comprado ou trocado nesta barraca
    [Signal] public delegate void ShopChangedEventHandler();

    // Avisa que uma parte do Shop abriu ou fechou nesta barraca
    [Signal] public delegate void OpenSectionChangedEventHandler();

    /// <summary>Cena usada para criar cada comida.</summary>
    [Export] public PackedScene FoodScene { get; private set; }

    /// <summary>Cena do valor que sobe a cada entrega.</summary>
    [Export] public PackedScene MoneyPopupScene { get; private set; }

    /// <summary>Ajustes de tempo e de pedido desta barraca.</summary>
    [Export] public StoreSettings Settings { get; private set; }

    // Onde ficam as comidas que estão na barraca, atrás da barra de cima
    public Node2D FoodContainer { get; private set; }

    // Etiqueta que mostra algo sobre esta barraca, como o nível de um upgrade
    public StoreTag Tag { get; private set; }

    // Upgrades e skins desta barraca
    public StoreUpgrades Upgrades { get; private set; }
    public StoreSkins Skins { get; private set; }

    // Faturamento, vendas e clientes desta barraca
    public StoreStats Stats { get; } = new();

    // Moldura das janelas coladas nesta barraca, ou nulo se a skin em uso não tem uma
    public Texture2D MenuFrame => Skins.GetEquipped(SkinCategory.Frame)?.MenuTexture;

    // Diz se é a barraca de um jogo que está começando agora. Os primeiros clientes chegam mais rápido
    public bool IsNewGame { get; set; }

    // Parte do Shop aberta nesta barraca, ou nulo
    public ShopSection? OpenSection { get; private set; }

    // Clientes que estão fazendo um pedido
    public IReadOnlyList<Customer> Customers => _spawner.Customers;

    // Comidas desta barraca que ainda não foram entregues
    public IReadOnlyCollection<Food> CounterFoods => _foods.Values;

    // Área usada no encaixe: só a parte visível da janela, com metade do espaço entre lojas em volta
    public Rect2 SnapRect => VisibleRect.Grow(WindowSettings.SnapGap / 2f);

    // Diz se está na mão do jogador, ou acabou de ser solta e ainda não achou o lugar dela
    public bool IsHeld => IsBeingMoved || _needsPlace;

    private readonly HashSet<FoodData> _owned = new();
    private readonly Dictionary<FoodCategory, FoodData> _equipped = new();
    private readonly Dictionary<FoodCategory, Food> _foods = new();
    private MoneyManager _money;
    private CustomerSpawner _spawner;
    private MoneyCounter _moneyCounter;
    private bool _isSnapped;
    private bool _needsPlace;

    // Parte de dentro da janela, onde ficam os clientes e o balcão
    private static readonly Rect2 InnerArea = new(-70f, -83f, 139f, 162f);

    // Altura, dentro da barraca, em que o balcão esconde o que cai
    private float CounterLineY => GetNode<Node2D>("CounterLine").Position.Y;

    // Prepara a barraca, coloca as comidas e começa a receber clientes
    public override void _Ready()
    {
        base._Ready();
        AddToGroup(GroupName);
        _money = GetNode<MoneyManager>("/root/MoneyManager");
        _moneyCounter = GetNode<MoneyCounter>("MoneyLabel");
        _spawner = GetNode<CustomerSpawner>("CustomerSpawner");
        FoodContainer = GetNode<Node2D>("Foods");
        Tag = GetNode<StoreTag>("Tag");

        var catalog = GetNode<ContentCatalog>("/root/ContentCatalog");
        Stats.Load(SaveManager.Data, SaveSection);
        LoadFoods(catalog.Foods);
        LoadUpgradesAndSkins(catalog);
        RefillCounter();

        _spawner.OrderFinished += OnOrderFinished;
        _spawner.Open(_equipped.Values, Settings, IsNewGame ? Settings.QuickCustomers : 0);
    }

    // Festa de uma barraca recém-comprada, com confete em volta
    public void Celebrate()
    {
        SoundManager.Play(Sfx.Fanfare);
        Juice.PopIn(0f, 0.2f);
        PixelBurst.Play(GetParent(), BurstType.Confetti, GlobalPosition, scale: Scale.X);
    }

    // Esquece o encaixe anterior ao pegar, para o som tocar só ao encaixar de novo
    public override void StartDragging()
    {
        base.StartDragging();
        _isSnapped = true;
    }

    // Ao ser arrastada, encaixa nas barracas próximas e por fora dos grupos, e entra ou sai dos grupos pelo caminho
    public override void DragTo(Vector2 target)
    {
        if (IsBeingMoved)
        {
            _needsPlace = true;
            var groups = StoreGroupManager.Find(GetTree());
            groups.TryEnter(this, target - GlobalPosition);

            List<Rect2> others = groups.GetSnapTargets(this);
            var window = new Rect2(SnapRect.Position + target - GlobalPosition, SnapRect.Size);
            Vector2 snapped = WindowSnapper.Snap(window, others, WindowSettings.SnapDistance);
            target += snapped - window.Position;

            groups.TryLeave(this, target - GlobalPosition);
            UpdateSnapped(others.Any(other => StoreSnapper.AreJoined(other, new Rect2(snapped, window.Size))));
        }

        base.DragTo(target);
    }

    // Ao ser solta, por ela ou pela janela colada nela, se arruma no grupo em que estiver
    public override void _Process(double delta)
    {
        base._Process(delta);
        if (!_needsPlace || IsBeingMoved) return;

        _needsPlace = false;
        StoreGroupManager.Find(GetTree()).Drop(this);
    }

    // Diz se a comida já foi comprada para esta barraca
    public bool IsOwned(FoodData food)
    {
        return _owned.Contains(food);
    }

    // Diz se a comida é a que está sendo vendida na categoria dela
    public bool IsEquipped(FoodData food)
    {
        return _equipped.GetValueOrDefault(food.Category) == food;
    }

    // Compra a comida e já começa a vender. Devolve falso se o dinheiro não dá
    public bool TryBuy(FoodData food)
    {
        if (IsOwned(food) || !_money.TrySpend(food.UnlockPrice)) return false;

        _owned.Add(food);
        Equip(food);
        return true;
    }

    // Passa a vender a comida no lugar da outra da mesma categoria
    public void Equip(FoodData food)
    {
        if (!IsOwned(food) || IsEquipped(food)) return;

        bool isNewCategory = !_equipped.ContainsKey(food.Category);
        _equipped[food.Category] = food;

        // Com um pedido aberto, a comida antiga ainda pode ser necessária. A troca espera o balcão ser reposto
        if (isNewCategory || !_spawner.HasOpenOrder || Settings.IsCrowded)
            StockSlot(food.Category);

        OnShopChanged();
    }

    // Troca a parte do Shop aberta nesta barraca. Só o ShopWindow deve usar
    public void SetOpenSection(ShopSection? section)
    {
        OpenSection = section;
        EmitSignal(SignalName.OpenSectionChanged);
    }

    // Diz se uma comida está fora da parte de dentro desta janela
    public bool IsOutside(Food food)
    {
        return !InnerArea.HasPoint(ToLocal(food.GlobalPosition));
    }

    // Lugar de uma categoria no balcão, na posição dentro da barraca
    public Vector2 GetSlotPosition(FoodCategory category)
    {
        return GetNode<Node2D>($"FoodSlots/{category}").Position;
    }

    // Liga ou desliga o evento Rush hour, com a festa em volta da janela
    public void SetRush(bool isRush)
    {
        _spawner.IsRush = isRush;
        GetNode<RushLights>("RushLights").SetOn(isRush);
    }

    // Joga para fora da janela uma comida do balcão que ninguém esteja segurando
    public void TossFood()
    {
        List<Food> foods = _foods.Values.Where(food => food.IsResting && !IsOutside(food)).ToList();
        if (foods.Count == 0) return;

        Food tossed = foods[GD.RandRange(0, foods.Count - 1)];
        tossed.Fling(ChooseTossTarget(tossed.HalfSize));
    }

    // Sorteia onde a comida cai no fim da tela, dos dois lados da janela. Procura um lugar livre, sem nenhuma barraca na frente.
    // Cada tentativa pode ir mais longe que a anterior. Sem lugar livre, usa a última
    private float ChooseTossTarget(Vector2 halfSize)
    {
        const int attempts = 40;
        const float reachPerAttempt = 25f;

        Vector2 screen = GetViewportRect().Size;
        List<Rect2> windows = GetTree().GetNodesInGroup(GroupName).OfType<FoodStore>().Select(store => store.VisibleRect).ToList();
        float x = 0f;
        for (int i = 0; i < attempts; i++)
        {
            float distance = halfSize.X + (float)GD.RandRange(15.0, 120.0 + reachPerAttempt * i);
            x = GD.Randf() < 0.5f ? VisibleRect.Position.X - distance : VisibleRect.End.X + distance;
            x = Mathf.Clamp(x, halfSize.X, screen.X - halfSize.X);

            var landing = new Rect2(x - halfSize.X, screen.Y - halfSize.Y * 2f, halfSize * 2f);
            if (!windows.Any(window => window.Intersects(landing) || window == VisibleRect && x > window.Position.X && x < window.End.X)) return x;
        }

        return x;
    }

    // Preço de venda de uma comida, já com os upgrades
    public double GetSalePrice(FoodData food)
    {
        return System.Math.Round(food.Price * (1.0 + Upgrades.GetBonus(UpgradeType.SalePrice)), System.MidpointRounding.AwayFromZero);
    }

    // Guarda também as compras
    protected override void WriteSave(ConfigFile data)
    {
        base.WriteSave(data);
        data.SetValue(SaveSection, OwnedKey, _owned.Select(food => food.Id).ToArray());
        data.SetValue(SaveSection, EquippedKey, _equipped.Values.Select(food => food.Id).ToArray());
        Upgrades.Save(data, SaveSection);
        Skins.Save(data, SaveSection);
        Stats.Save(data, SaveSection);
    }

    // Ajusta as comidas soltas desta barraca ao novo tamanho
    protected override void OnResized()
    {
        foreach (Food food in _foods.Values)
            food.MatchWindowScale(Scale);
    }

    // Faz um clique e um tranco quando a barraca encosta em outra
    private void UpdateSnapped(bool isSnapped)
    {
        if (isSnapped && !_isSnapped)
        {
            SoundManager.Play(Sfx.Snap);
            Juice.Punch(0.03f);
        }

        _isSnapped = isSnapped;
    }

    // Lê do save as comidas compradas e as que estão à venda. As de preço 0 toda barraca já tem
    private void LoadFoods(IEnumerable<FoodData> foods)
    {
        string[] owned = SaveManager.Data.GetValue(SaveSection, OwnedKey, System.Array.Empty<string>()).AsStringArray();
        string[] equipped = SaveManager.Data.GetValue(SaveSection, EquippedKey, System.Array.Empty<string>()).AsStringArray();

        foreach (FoodData food in foods)
        {
            if (food.UnlockPrice > 0 && !owned.Contains(food.Id)) continue;

            _owned.Add(food);
            if (equipped.Contains(food.Id) || !_equipped.ContainsKey(food.Category))
                _equipped[food.Category] = food;
        }
    }

    // Lê do save os upgrades e as skins, e aplica
    private void LoadUpgradesAndSkins(ContentCatalog catalog)
    {
        Upgrades = new StoreUpgrades(_money);
        Upgrades.Load(SaveManager.Data, SaveSection, catalog.Upgrades);
        Upgrades.Changed += ApplyUpgrades;
        Upgrades.Changed += OnShopChanged;
        Upgrades.Changed += ShowImprovement;
        ApplyUpgrades();

        Skins = new StoreSkins(GetNode<SkinManager>("/root/SkinManager"));
        Skins.Load(SaveManager.Data, SaveSection, catalog.Skins);
        Skins.Changed += ApplySkins;
        Skins.Changed += OnShopChanged;
        Skins.Changed += ShowImprovement;
        ApplySkins();
    }

    // Brilha quando ganha um upgrade ou troca de skin
    private void ShowImprovement()
    {
        Juice.Flash();
        Juice.Punch(0.04f);
        PixelBurst.Play(this, BurstType.Sparkles, new Vector2(0f, -30f), 3f);
    }

    // Aplica a velocidade em que os clientes chegam, e abaixa o som de quem é atendido sozinho
    private void ApplyUpgrades()
    {
        _spawner.SoundVolume = Upgrades.GetBonus(UpgradeType.Attendant) > 0f ? AutomaticVolume : 0f;
        _spawner.DelayMultiplier = 1f / (1f + Upgrades.GetBonus(UpgradeType.CustomerSpeed));
    }

    // Põe na janela a moldura e o fundo em uso
    private void ApplySkins()
    {
        foreach (SkinData skin in Skins.Equipped)
        {
            Sprite2D target = skin.Category == SkinCategory.Frame ? Sprite : GetNode<Sprite2D>("Background");
            target.Texture = skin.Texture;
        }
    }

    // Avisa o Shop e salva
    private void OnShopChanged()
    {
        EmitSignal(SignalName.ShopChanged);
        SaveManager.RequestSave();
    }

    // Deixa o balcão completo, com as comidas que estão à venda
    private void RefillCounter()
    {
        float delay = 0f;
        foreach (FoodCategory category in _equipped.Keys)
        {
            if (StockSlot(category, delay))
                delay += StockInterval;
        }
    }

    // Põe no balcão a comida à venda na categoria, tirando a antiga se for outra. Ela aparece depois do delay, em segundos.
    // Devolve falso se a comida certa já estava lá
    private bool StockSlot(FoodCategory category, float delay = 0f)
    {
        FoodData data = ChooseStock(category);
        if (_foods.TryGetValue(category, out Food current))
        {
            if (current.Data == data) return false;
            current.QueueFree();
        }

        var food = FoodScene.Instantiate<Food>();
        food.Data = data;
        food.Store = this;
        food.Delivered += customer => OnFoodDelivered(food, customer);
        _foods[category] = food;
        FoodContainer.AddChild(food);
        food.GlobalPosition = GetNode<Node2D>($"FoodSlots/{category}").GlobalPosition;
        food.Appear(delay);
        return true;
    }

    // Escolhe a comida que vai para o balcão: a que está à venda ou, depois de uma troca, a antiga enquanto alguém ainda esperar por ela
    private FoodData ChooseStock(FoodCategory category)
    {
        FoodData current = _equipped[category];
        return Customers.Select(customer => customer.FindPending(category)).FirstOrDefault(item => item != null && item != current) ?? current;
    }

    // Faz a comida cair por trás do balcão. O lugar dela fica vazio até o fim do pedido
    private void OnFoodDelivered(Food food, Customer customer)
    {
        _foods.Remove(food.Data.Category);
        food.Vanished += () => OnFoodVanished(food, customer);
        food.FallBehind(_spawner, CounterLineY);
    }

    // Quando a comida some atrás do balcão, o pagamento entra e o cliente pode ir embora
    private void OnFoodVanished(Food food, Customer customer)
    {
        double price = GetSalePrice(food.Data);
        Stats.AddSale(price);
        Earn(price, new Vector2(food.Position.X, CounterLineY), customer.SoundVolume);
        customer.Pay(price);
        if (customer.IsFinishing)
            TryTip(customer);

        customer.FinishItem();

        // Com vários clientes, outro pode estar esperando pela mesma comida
        if (Settings.IsCrowded)
            RestockSoon();
    }

    // Sorteia se o cliente que recebeu tudo dá gorjeta. Ela sai da cabeça dele, em dourado
    private void TryTip(Customer customer)
    {
        if (GD.Randf() >= Settings.TipChance + Upgrades.GetBonus(UpgradeType.TipChance)) return;

        double tip = System.Math.Max(System.Math.Round(customer.Paid * Settings.TipRate), 1.0);
        Stats.AddTip(tip);
        PixelBurst.Play(this, BurstType.Confetti, customer.HeadPosition);
        Earn(tip, customer.HeadPosition, customer.SoundVolume, true);
    }

    // Soma um valor no dinheiro do jogador, mostra ele subindo do lugar de onde saiu e joga moedas até o visor
    private void Earn(double value, Vector2 start, float volume, bool isTip = false)
    {
        _money.Add(value);
        SoundManager.Play(Sfx.Cash, volumeDb: volume);

        Vector2 end = _moneyCounter.Position + new Vector2(8f, _moneyCounter.Size.Y / 2f);
        PixelBurst.Play(this, BurstType.Sparkles, start);
        CoinFlight.Play(this, start, end, value, index =>
        {
            _moneyCounter.Bump();
            SoundManager.Play(Sfx.Coin, 1f + 0.05f * index, volume - 6f);
        });

        var popup = MoneyPopupScene.Instantiate<MoneyPopup>();
        AddChild(popup);
        popup.Play(value, start, isTip);
    }

    // Conta o cliente e repõe o balcão depois do fim do pedido
    private void OnOrderFinished()
    {
        Stats.AddCustomer();
        SaveManager.RequestSave();
        RestockSoon();
    }

    // Repõe o balcão depois de um instante
    private void RestockSoon()
    {
        Tween tween = CreateTween();
        tween.TweenInterval(Settings.RestockDelay);
        tween.TweenCallback(Callable.From(RefillCounter));
    }
}
