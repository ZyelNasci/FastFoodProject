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

    /// <summary>Cena usada para criar cada comida.</summary>
    [Export] public PackedScene FoodScene { get; private set; }

    /// <summary>Cena do valor que sobe a cada entrega.</summary>
    [Export] public PackedScene MoneyPopupScene { get; private set; }

    /// <summary>Ajustes de tempo e de pedido desta barraca.</summary>
    [Export] public StoreSettings Settings { get; private set; }

    // Onde ficam as comidas que estão na barraca, atrás da barra de cima
    public Node2D FoodContainer { get; private set; }

    // Upgrades e skins desta barraca
    public StoreUpgrades Upgrades { get; private set; }
    public StoreSkins Skins { get; private set; }

    // Faturamento, vendas e clientes desta barraca
    public StoreStats Stats { get; } = new();

    // Moldura das janelas coladas nesta barraca, ou nulo se a skin em uso não tem uma
    public Texture2D MenuFrame => Skins.GetEquipped(SkinCategory.Frame)?.MenuTexture;

    // Cliente que está fazendo um pedido, ou nulo
    public Customer CurrentCustomer => _spawner.CurrentCustomer;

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

        var catalog = GetNode<ContentCatalog>("/root/ContentCatalog");
        Stats.Load(SaveManager.Data, SaveSection);
        LoadFoods(catalog.Foods);
        LoadUpgradesAndSkins(catalog);
        RefillCounter();

        _spawner.OrderFinished += OnOrderFinished;
        _spawner.Open(_equipped.Values, Settings);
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
        if (isNewCategory || !_spawner.HasOpenOrder)
            StockSlot(food.Category);

        OnShopChanged();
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
        _spawner.DelayMultiplier = Mathf.Max(1f - Upgrades.GetBonus(UpgradeType.CustomerSpeed), 0f);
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
        FoodData data = _equipped[category];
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
        Earn(GetSalePrice(food.Data), food.Position.X, customer.SoundVolume);
        customer.FinishItem();
    }

    // Soma um valor no dinheiro do jogador, mostra ele subindo do balcão e joga moedas até o visor
    private void Earn(double value, float x, float volume)
    {
        _money.Add(value);
        Stats.AddSale(value);
        SoundManager.Play(Sfx.Cash, volumeDb: volume);

        var start = new Vector2(x, CounterLineY);
        Vector2 end = _moneyCounter.Position + new Vector2(8f, _moneyCounter.Size.Y / 2f);
        PixelBurst.Play(this, BurstType.Sparkles, start);
        CoinFlight.Play(this, start, end, value, index =>
        {
            _moneyCounter.Bump();
            SoundManager.Play(Sfx.Coin, 1f + 0.05f * index, volume - 6f);
        });

        var popup = MoneyPopupScene.Instantiate<MoneyPopup>();
        AddChild(popup);
        popup.Play(value, start);
    }

    // Conta o cliente e repõe o balcão depois do fim do pedido
    private void OnOrderFinished()
    {
        Stats.AddCustomer();
        SaveManager.RequestSave();

        Tween tween = CreateTween();
        tween.TweenInterval(Settings.RestockDelay);
        tween.TweenCallback(Callable.From(RefillCounter));
    }
}
