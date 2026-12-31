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
    private const string MoneyKey = "money";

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

    // Beirada do balcão onde os mini gerentes andam
    public Node2D ManagerFloor { get; private set; }

    // Etiqueta que mostra algo sobre esta barraca, como o nível de um upgrade
    public StoreTag Tag { get; private set; }

    // Dinheiro só desta barraca, que paga as compras dela
    public Wallet Money { get; private set; }

    // Níveis das comidas desta barraca
    public StoreFoodLevels FoodLevels { get; private set; }

    // Upgrades e skins desta barraca
    public StoreUpgrades Upgrades { get; private set; }
    public StoreSkins Skins { get; private set; }

    // Moldura do menu que abre ao lado desta barraca, igual à dela. Nulo se a skin não tem uma
    public Texture2D MenuFrame => Skins.GetEquipped(SkinCategory.Frame)?.MenuTexture;

    // Faturamento, vendas e clientes desta barraca
    public StoreStats Stats { get; } = new();

    // Menus só desta barraca, que abrem ao lado ou por cima dela
    public ShopWindow Shop { get; private set; }
    public StatsWindow StatsMenu { get; private set; }


    // Diz se é a barraca de um jogo que está começando agora. Os primeiros clientes chegam mais rápido
    public bool IsNewGame { get; set; }

    // Parte do Shop aberta nesta barraca, ou nulo
    public ShopSection? OpenSection { get; private set; }

    // Comidas que esta barraca já tem
    public IReadOnlyCollection<FoodData> OwnedFoods => _owned;

    // Clientes que estão fazendo um pedido
    public IReadOnlyList<Customer> Customers => _spawner.Customers;

    // Comidas desta barraca que ainda não foram entregues
    public IReadOnlyCollection<Food> CounterFoods => _foods.Values;

    // Encaixa nas outras barracas e entra nos grupos
    public override bool CanGroup => true;

    private readonly HashSet<FoodData> _owned = new();
    private readonly Dictionary<FoodCategory, FoodData> _equipped = new();
    private readonly Dictionary<FoodCategory, Food> _foods = new();
    private MoneyManager _money;
    private PrestigeManager _prestige;
    private AchievementManager _achievements;
    private ContentCatalog _catalog;
    private CustomerSpawner _spawner;
    private MoneyCounter _moneyCounter;

    // Entregas seguidas feitas na mão, e o tempo que falta para a sequência acabar, em segundos
    private int _streak;
    private double _streakLeft;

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
        _prestige = GetNode<PrestigeManager>("/root/PrestigeManager");
        _achievements = GetNode<AchievementManager>("/root/AchievementManager");
        Money = new Wallet(LoadMoney());
        Money.Changed += _ => SaveManager.RequestSave();
        _moneyCounter = GetNode<MoneyCounter>("MoneyLabel");
        _moneyCounter.Follow(Money, MoneyManager.Format);
        _spawner = GetNode<CustomerSpawner>("CustomerSpawner");
        FoodContainer = GetNode<Node2D>("Foods");
        ManagerFloor = GetNode<Node2D>("Managers");
        Tag = GetNode<StoreTag>("Tag");

        _catalog = GetNode<ContentCatalog>("/root/ContentCatalog");
        Stats.Load(SaveManager.Data, SaveSection);
        LoadFoods(_catalog.Foods);
        if (GetCombo() is { } combo)
            GetNode<RecipeManager>("/root/RecipeManager").Discover(combo, true);

        LoadUpgradesAndSkins(_catalog);
        ReceivePerks(null);
        _prestige.PerkBought += ReceivePerks;
        _achievements.Unlocked += OnShopChanged;
        RefillCounter();

        _spawner.OrderFinished += OnOrderFinished;
        _spawner.Open(_equipped.Values, Settings, IsNewGame ? Settings.QuickCustomers : 0);
    }

    // Deixa de acompanhar o prestígio e as conquistas ao sair da cena
    public override void _ExitTree()
    {
        base._ExitTree();
        _prestige.PerkBought -= ReceivePerks;
        _achievements.Unlocked -= OnShopChanged;
    }

    // Aplica as vantagens permanentes que mudam a barraca: o Atendente de graça e as dos clientes
    private void ReceivePerks(PerkData perk)
    {
        ApplyUpgrades();
        if (_prestige.GetBonus(PerkType.TrainedStaff) > 0f)
            Upgrades.Grant(_catalog.Upgrades, UpgradeType.Attendant);
    }

    // Conta o tempo da sequência de entregas na mão. Sem ninguém esperando, o tempo não passa
    public override void _Process(double delta)
    {
        base._Process(delta);
        if (_streak == 0 || !Customers.Any(customer => customer.IsWaiting)) return;

        _streakLeft -= delta;
        if (_streakLeft <= 0)
            _streak = 0;
    }

    // Festa de uma barraca recém-comprada, com confete em volta
    public void Celebrate()
    {
        SoundManager.Play(Sfx.Fanfare);
        Juice.PopIn(0f, 0.2f);
        PixelBurst.Play(GetParent(), BurstType.Confetti, GlobalPosition, scale: Scale.X);
    }

    // Soma um valor no dinheiro desta barraca, e a parte dos Royalties no menu principal
    public void AddMoney(double value)
    {
        Money.Add(value);
        _money.AddRoyalties(value);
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

    // Preço para comprar uma comida, com o desconto das conquistas
    public double GetUnlockPrice(FoodData food)
    {
        return System.Math.Round(food.UnlockPrice * (1.0 - _achievements.GetDiscount(food)));
    }

    // Compra a comida e já começa a vender. Devolve falso se o dinheiro não dá
    public bool TryBuy(FoodData food)
    {
        if (IsOwned(food) || !Money.TrySpend(GetUnlockPrice(food))) return false;

        _owned.Add(food);
        Equip(food);
        return true;
    }

    // Sobe um nível da comida, se ela já foi comprada e o dinheiro dá
    public void TryLevelUp(FoodData food)
    {
        if (IsOwned(food))
            FoodLevels.TryBuy(food);
    }

    // Passa a vender a comida no lugar da outra da mesma categoria
    public void Equip(FoodData food)
    {
        if (!IsOwned(food) || IsEquipped(food)) return;

        bool isNewCategory = !_equipped.ContainsKey(food.Category);
        ComboData oldCombo = GetCombo();
        _equipped[food.Category] = food;
        if (GetCombo() is { } combo && combo != oldCombo)
        {
            CelebrateCombo(combo);
            GetNode<RecipeManager>("/root/RecipeManager").Discover(combo);
        }

        // Com um pedido aberto, a comida antiga ainda pode ser necessária. A troca espera o balcão ser reposto
        if (isNewCategory || !_spawner.HasOpenOrder || Settings.IsCrowded)
            StockSlot(food.Category);

        OnShopChanged();
    }

    // Recebe os menus desta barraca. Quem cria é o StoreManager
    public void SetMenus(ShopWindow shop, StatsWindow stats)
    {
        Shop = shop;
        StatsMenu = stats;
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

    // Encerra o trabalho antes de ir para outro universo: os clientes vão embora e os braços param
    public void CloseDown()
    {
        SetRush(false);
        _spawner.DismissAll();
        foreach (Attendant attendant in GetChildren().OfType<Attendant>())
            attendant.StopWorking();
    }

    // Para tudo na barraca, para o portal puxar. Só os valores e as faíscas que já estavam no ar terminam de sumir
    public void Freeze()
    {
        ProcessMode = ProcessModeEnum.Disabled;
        foreach (Node effect in GetChildren().Where(child => child is MoneyPopup or PixelBurst or CoinFlight))
            effect.ProcessMode = ProcessModeEnum.Always;
    }

    // Joga para fora da janela uma comida do balcão que ninguém esteja segurando
    public void TossFood()
    {
        List<Food> foods = _foods.Values.Where(food => food.IsResting && !IsOutside(food)).ToList();
        if (foods.Count == 0) return;

        Food tossed = foods[GD.RandRange(0, foods.Count - 1)];
        tossed.Fling(ChooseTossTarget(tossed.HalfSize));
    }

    // Sorteia onde algo que saiu do balcão cai no fim da tela: um lugar sem nenhuma barraca na frente e longe das comidas e dos gerentes caídos.
    // Com o chão cheio, usa o lugar com mais espaço
    public float ChooseTossTarget(Vector2 halfSize)
    {
        const float step = 8f;

        Rect2 screen = Screens.At(VisibleRect);
        List<FoodStore> stores = GetTree().GetNodesInGroup(GroupName).OfType<FoodStore>().ToList();
        List<Rect2> windows = stores.Select(store => store.VisibleRect).ToList();
        List<(float X, float HalfWidth)> fallen = stores
            .SelectMany(store => store.CounterFoods.Where(food => food.IsFree && (food.IsFlying || store.IsOutside(food))))
            .Select(food => (food.LandingX, food.HalfSize.X))
            .Concat(GetTree().GetNodesInGroup(MiniManager.GroupName).OfType<MiniManager>().Where(manager => manager.IsDown).Select(manager => (manager.GroundX, manager.HalfSize.X)))
            .ToList();

        // Em cada lugar, quanto espaço sobra até o que caiu mais perto
        var places = new List<(float X, float Space)>();
        for (float x = screen.Position.X + halfSize.X; x <= screen.End.X - halfSize.X; x += step)
        {
            var landing = new Rect2(x - halfSize.X, screen.End.Y - halfSize.Y * 2f, halfSize * 2f);
            bool isInFront = x > VisibleRect.Position.X && x < VisibleRect.End.X;
            if (isInFront || windows.Any(window => window.Intersects(landing))) continue;

            float space = fallen.Select(other => Mathf.Abs(other.X - x) - other.HalfWidth - halfSize.X).DefaultIfEmpty(screen.Size.X).Min();
            places.Add((x, space));
        }

        if (places.Count == 0) return (float)GD.RandRange(screen.Position.X + halfSize.X, screen.End.X - halfSize.X);

        List<(float X, float Space)> roomy = places.Where(place => place.Space >= halfSize.X).ToList();
        return roomy.Count > 0 ? roomy[GD.RandRange(0, roomy.Count - 1)].X : places.MaxBy(place => place.Space).X;
    }

    // Preço de venda de uma comida, até os centavos, já com o nível dela e os upgrades que valem para toda venda.
    // O multiplier é o que muda de uma entrega para outra. O extraLevels mostra o preço de um nível que ainda não foi comprado
    public double GetSalePrice(FoodData food, double multiplier = 1.0, int extraLevels = 0)
    {
        double value = food.Price * (1.0 + FoodLevels.GetBonus(food) + Settings.FoodLevelBonus * extraLevels);
        double price = value * (1.0 + Upgrades.GetBonus(UpgradeType.SalePrice)) * (1.0 + Upgrades.GetBonus(GetValueUpgrade(food.Category)))
            * (1.0 + GetFoodCourtBonus()) * (1.0 + GetSkinSynergy()) * (1.0 + GetRecipeBonus()) * (1.0 + GetManagerBonus())
            * (1.0 + _prestige.GetBonus(PerkType.Income)) * multiplier;
        return System.Math.Round(price, 2, System.MidpointRounding.AwayFromZero);
    }

    // Combo que as comidas à venda formam, ou nulo. Entre vários, vale o que rende mais
    public ComboData GetCombo()
    {
        return _catalog.Combos.Where(combo => combo.IsMadeBy(_equipped.Values)).MaxBy(combo => combo.Bonus);
    }

    // Bônus da receita à venda, com o que o Chef de cozinha soma. Sem receita, é zero
    public double GetRecipeBonus()
    {
        return GetCombo() is { } combo ? combo.Bonus + Upgrades.GetBonus(UpgradeType.RecipeBonus) : 0.0;
    }

    // Bônus dos mini gerentes que estão no balcão agora
    public double GetManagerBonus()
    {
        return ManagerFloor.GetChildren().OfType<MiniManager>().Sum(manager => manager.SaleBonus);
    }

    // Mostra que um mini gerente chegou, com quanto ele rende. O x é onde ele está no balcão
    public void WelcomeManager(MiniManager manager, float x)
    {
        PixelBurst.Play(ManagerFloor, BurstType.Dust, new Vector2(x, 0f), 0.4f);
        CreatePopup().PlayNotice($"+{Mathf.RoundToInt(manager.SaleBonus * 100f)}%", new Vector2(x, CounterLineY - 10f));
    }

    // Upgrade que aumenta o valor de uma categoria de comida
    private static UpgradeType GetValueUpgrade(FoodCategory category)
    {
        return category switch
        {
            FoodCategory.MainDish => UpgradeType.MainDishValue,
            FoodCategory.Side => UpgradeType.SideValue,
            _ => UpgradeType.DrinkValue
        };
    }

    // Bônus da sinergia: cresce com cada moldura e cada fundo iguais aos desta, nas outras barracas do mesmo grupo
    public double GetSkinSynergy()
    {
        return Settings.SkinSynergyBonus * StoreGroupManager.Find(GetTree()).GetPartners(this).OfType<FoodStore>().Sum(store => Skins.CountMatches(store.Skins));
    }

    // Recebe um aperto do Botão de dinheiro, que vale uma parte da venda média desta barraca
    public void EarnFromButton(float rate)
    {
        double value = System.Math.Max(System.Math.Round(_equipped.Values.Average(food => GetSalePrice(food)) * rate, 2), 0.01);
        Stats.AddExtra(value);
        AddMoney(value);
        _moneyCounter.Bump();
        CreatePopup().Play(value, new Vector2((float)GD.RandRange(-45.0, 45.0), CounterLineY), false, true, 0);
    }

    // Avisa que as comidas à venda formaram um combo
    private void CelebrateCombo(ComboData combo)
    {
        double percent = System.Math.Round(GetRecipeBonus() * 100.0, 1);
        SoundManager.Play(Sfx.Fanfare, 1.3f, -6f);
        PixelBurst.Play(this, BurstType.Confetti, new Vector2(0f, -30f));
        CreatePopup().PlayNotice($"{LanguageManager.Translate(combo.DisplayName)} +{LanguageManager.FormatNumber(percent, percent % 1.0 == 0.0 ? 0 : 1)}%", new Vector2(0f, -30f));
    }

    // Cria um texto que sobe, ainda sem nada escrito
    private MoneyPopup CreatePopup()
    {
        var popup = MoneyPopupScene.Instantiate<MoneyPopup>();
        AddChild(popup);
        return popup;
    }

    // Bônus da praça de alimentação: soma o nível dela para cada outra barraca conectada a esta
    private double GetFoodCourtBonus()
    {
        float bonus = Upgrades.GetBonus(UpgradeType.FoodCourt);
        return bonus > 0f ? bonus * StoreGroupManager.GetConnected(this).Count() : 0.0;
    }

    // Guarda também as compras
    protected override void WriteSave(ConfigFile data)
    {
        base.WriteSave(data);
        data.SetValue(SaveSection, MoneyKey, Money.Total);
        data.SetValue(SaveSection, OwnedKey, _owned.Select(food => food.Id).ToArray());
        data.SetValue(SaveSection, EquippedKey, _equipped.Values.Select(food => food.Id).ToArray());
        FoodLevels.Save(data, SaveSection);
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

    // Lê do save o dinheiro desta barraca. Num save de quando ele era um só para todas, a primeira barraca fica com ele
    private double LoadMoney()
    {
        const string firstStoreId = "store_1";
        double shared = SaveId == firstStoreId ? SaveManager.Data.GetValue("player", MoneyKey, 0.0).AsDouble() : 0.0;
        return SaveManager.Data.GetValue(SaveSection, MoneyKey, shared).AsDouble();
    }

    // Lê do save as comidas compradas, os níveis delas e as que estão à venda. As de preço 0 toda barraca já tem
    private void LoadFoods(IReadOnlyList<FoodData> foods)
    {
        FoodLevels = new StoreFoodLevels(Money, Settings);
        FoodLevels.Load(SaveManager.Data, SaveSection, foods);
        FoodLevels.Changed += OnShopChanged;
        FoodLevels.Changed += ShowImprovement;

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
        Upgrades = new StoreUpgrades(Money);
        Upgrades.Load(SaveManager.Data, SaveSection, catalog.Upgrades);
        Upgrades.Changed += ApplyUpgrades;
        Upgrades.Changed += OnShopChanged;
        Upgrades.Changed += ShowImprovement;
        ApplyUpgrades();

        Skins = new StoreSkins(Money);
        Skins.Load(SaveManager.Data, SaveSection, catalog.Skins);
        Skins.Changed += ApplySkins;
        Skins.Changed += OnShopChanged;
        Skins.Changed += ShowImprovement;
        ApplySkins();
    }

    // Brilha quando ganha um upgrade ou uma skin, ou troca de skin
    private void ShowImprovement()
    {
        Juice.Flash();
        Juice.Punch(0.04f);
        PixelBurst.Play(this, BurstType.Sparkles, new Vector2(0f, -30f), 3f);
    }

    // Aplica o que os upgrades e as vantagens permanentes mudam na chegada e nos pedidos dos clientes, e abaixa o som de quem é atendido sozinho
    private void ApplyUpgrades()
    {
        _spawner.SoundVolume = Upgrades.GetBonus(UpgradeType.Attendant) > 0f ? AutomaticVolume : 0f;
        _spawner.DelayMultiplier = 1f / ((1f + Upgrades.GetBonus(UpgradeType.CustomerSpeed)) * (1f + _prestige.GetBonus(PerkType.CustomerSpeed)));
        _spawner.MaxRepeat = 1 + Mathf.RoundToInt(_prestige.GetBonus(PerkType.RepeatOrder));
        _spawner.VipChance = Upgrades.GetBonus(UpgradeType.VipChance) + _prestige.GetBonus(PerkType.VipChance);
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

    // Tira do balcão a comida entregue. O cliente pode ser de outra barraca, e aí é ela que recebe, e esta só repõe a comida
    private void OnFoodDelivered(Food food, Customer customer)
    {
        _foods.Remove(food.Data.Category);
        customer.Store.ReceiveDelivery(food, customer);
        if (customer.Store != this)
            RestockSoon();
    }

    // Faz a comida que um cliente desta barraca recebeu cair por trás do balcão
    private void ReceiveDelivery(Food food, Customer customer)
    {
        double deliveryBonus = food.IsHandDelivered ? CountHandDelivery() : Upgrades.GetBonus(UpgradeType.AttendantValue);
        int streak = food.IsHandDelivered && Upgrades.GetBonus(UpgradeType.Streak) > 0f ? _streak : 0;
        food.Vanished += () => OnFoodVanished(food, customer, deliveryBonus, streak);
        food.FallBehind(_spawner, CounterLineY);
    }

    // Conta uma entrega feita na mão e devolve o bônus dela: o da mão de ouro mais o da sequência, que começa na segunda entrega
    private double CountHandDelivery()
    {
        _streak++;
        _streakLeft = Settings.StreakTime;
        int steps = Mathf.Min(_streak - 1, Settings.StreakLimit);
        return Upgrades.GetBonus(UpgradeType.HandDelivery) + Upgrades.GetBonus(UpgradeType.Streak) * steps;
    }

    // Quando a comida some atrás do balcão, o pagamento entra e o cliente pode ir embora. O deliveryBonus é o de quem entregou
    private void OnFoodVanished(Food food, Customer customer, double deliveryBonus, int streak)
    {
        double orderBonus = customer.IsFullOrder ? Upgrades.GetBonus(UpgradeType.FullOrder) : 0.0;
        double price = GetSalePrice(food.Data, (1.0 + deliveryBonus) * (1.0 + orderBonus) * (customer.IsVip ? Settings.VipMultiplier : 1f));
        Stats.AddSale(price);
        _achievements.Add(AchievementType.FoodsSold);
        Earn(price, new Vector2(food.Position.X, CounterLineY), customer.SoundVolume, isGolden: customer.IsVip, streak: streak);
        customer.Pay(price);
        if (customer.IsFinishing)
        {
            TryTip(customer);
            if (customer.IsVip)
                _achievements.Add(AchievementType.VipsServed);
        }

        customer.FinishItem();

        // Com vários clientes, outro pode estar esperando pela mesma comida
        if (Settings.IsCrowded)
            RestockSoon();
    }

    // Sorteia se o cliente que recebeu tudo dá gorjeta. Ela sai da cabeça dele, em dourado
    private void TryTip(Customer customer)
    {
        if (GD.Randf() >= Settings.TipChance + Upgrades.GetBonus(UpgradeType.TipChance) + _prestige.GetBonus(PerkType.TipChance)) return;

        double tip = System.Math.Max(System.Math.Round(customer.Paid * (Settings.TipRate + Upgrades.GetBonus(UpgradeType.TipSize))), 1.0);
        Stats.AddExtra(tip);
        PixelBurst.Play(this, BurstType.Confetti, customer.HeadPosition);
        Earn(tip, customer.HeadPosition, customer.SoundVolume, true);
    }

    // Recebe um valor, mostra ele subindo do lugar de onde saiu e joga moedas até o visor
    private void Earn(double value, Vector2 start, float volume, bool isTip = false, bool isGolden = false, int streak = 0)
    {
        AddMoney(value);
        SoundManager.Play(Sfx.Cash, volumeDb: volume);

        Vector2 end = _moneyCounter.Position + new Vector2(8f, _moneyCounter.Size.Y / 2f);
        PixelBurst.Play(this, BurstType.Sparkles, start);
        CoinFlight.Play(this, start, end, value, index =>
        {
            _moneyCounter.Bump();
            SoundManager.Play(Sfx.Coin, 1f + 0.05f * index, volume - 6f);
        });

        CreatePopup().Play(value, start, isTip, isGolden, streak);
    }

    // Conta o cliente e repõe o balcão depois do fim do pedido
    private void OnOrderFinished()
    {
        Stats.AddCustomer();
        _achievements.Add(AchievementType.CustomersServed);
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
