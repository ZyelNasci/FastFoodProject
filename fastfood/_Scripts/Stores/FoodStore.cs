using Godot;
using System.Collections.Generic;
using System.Linq;

// Uma barraca. Guarda as comidas compradas, abastece o balcão, recebe os clientes e soma o próprio faturamento
public partial class FoodStore : FloatingWindow
{
    private const string EarningsKey = "earnings";
    private const string OwnedKey = "owned_foods";
    private const string EquippedKey = "equipped_foods";

    // Avisa que algo foi comprado ou trocado nesta barraca
    [Signal] public delegate void ShopChangedEventHandler();

    /// <summary>Cena usada para criar cada comida.</summary>
    [Export] public PackedScene FoodScene { get; private set; }

    /// <summary>Cena do valor que sobe a cada entrega.</summary>
    [Export] public PackedScene MoneyPopupScene { get; private set; }

    /// <summary>Ajustes de tempo e de pedido desta barraca.</summary>
    [Export] public StoreSettings Settings { get; private set; }

    // Quanto esta barraca já faturou
    public double Earnings { get; private set; }

    // Onde ficam as comidas que estão na barraca, atrás da barra de cima
    public Node2D FoodContainer { get; private set; }

    // Upgrades e skins desta barraca
    public StoreUpgrades Upgrades { get; private set; }
    public StoreSkins Skins { get; private set; }

    // Cliente que está fazendo um pedido, ou nulo
    public Customer CurrentCustomer => _spawner.CurrentCustomer;

    // Comidas desta barraca que ainda não foram entregues
    public IReadOnlyCollection<Food> CounterFoods => _foods.Values;

    private readonly HashSet<FoodData> _owned = new();
    private readonly Dictionary<FoodCategory, FoodData> _equipped = new();
    private readonly Dictionary<FoodCategory, Food> _foods = new();
    private MoneyManager _money;
    private CustomerSpawner _spawner;
    private Label _earningsLabel;

    // Altura, dentro da barraca, em que o balcão esconde o que cai
    private float CounterLineY => GetNode<Node2D>("CounterLine").Position.Y;

    // Prepara a barraca, coloca as comidas e começa a receber clientes
    public override void _Ready()
    {
        base._Ready();
        _money = GetNode<MoneyManager>("/root/MoneyManager");
        _earningsLabel = GetNode<Label>("EarningsLabel");
        _spawner = GetNode<CustomerSpawner>("CustomerSpawner");
        FoodContainer = GetNode<Node2D>("Foods");
        Earnings = SaveManager.Data.GetValue(SaveSection, EarningsKey, 0.0).AsDouble();
        UpdateEarningsLabel();

        var catalog = GetNode<ContentCatalog>("/root/ContentCatalog");
        LoadFoods(catalog.Foods);
        LoadUpgradesAndSkins(catalog);
        RefillCounter();

        _spawner.OrderFinished += OnOrderFinished;
        _spawner.Open(_equipped.Values, Settings);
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

    // Guarda também o faturamento e as compras
    protected override void WriteSave(ConfigFile data)
    {
        base.WriteSave(data);
        data.SetValue(SaveSection, EarningsKey, Earnings);
        data.SetValue(SaveSection, OwnedKey, _owned.Select(food => food.Id).ToArray());
        data.SetValue(SaveSection, EquippedKey, _equipped.Values.Select(food => food.Id).ToArray());
        Upgrades.Save(data, SaveSection);
        Skins.Save(data, SaveSection);
    }

    // Ajusta as comidas soltas desta barraca ao novo tamanho
    protected override void OnResized()
    {
        foreach (Food food in _foods.Values)
            food.MatchWindowScale(Scale);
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
        ApplyUpgrades();

        Skins = new StoreSkins(_money);
        Skins.Load(SaveManager.Data, SaveSection, catalog.Skins);
        Skins.Changed += ApplySkin;
        Skins.Changed += OnShopChanged;
        ApplySkin();
    }

    // Aplica a velocidade em que os clientes chegam
    private void ApplyUpgrades()
    {
        _spawner.DelayMultiplier = Mathf.Max(1f - Upgrades.GetBonus(UpgradeType.CustomerSpeed), 0f);
    }

    // Troca a imagem da janela pela da skin em uso
    private void ApplySkin()
    {
        if (Skins.Equipped != null)
            Sprite.Texture = Skins.Equipped.Texture;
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
        foreach (FoodCategory category in _equipped.Keys)
            StockSlot(category);
    }

    // Põe no balcão a comida à venda na categoria, tirando a antiga se for outra
    private void StockSlot(FoodCategory category)
    {
        FoodData data = _equipped[category];
        if (_foods.TryGetValue(category, out Food current))
        {
            if (current.Data == data) return;
            current.QueueFree();
        }

        var food = FoodScene.Instantiate<Food>();
        food.Data = data;
        food.Store = this;
        food.Delivered += customer => OnFoodDelivered(food, customer);
        _foods[category] = food;
        FoodContainer.AddChild(food);
        food.GlobalPosition = GetNode<Node2D>($"FoodSlots/{category}").GlobalPosition;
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
        Earn(GetSalePrice(food.Data), food.Position.X);
        customer.FinishItem();
    }

    // Soma um valor no faturamento da barraca e no dinheiro do jogador, e mostra ele subindo do balcão
    private void Earn(double value, float x)
    {
        Earnings += value;
        _money.Add(value);
        UpdateEarningsLabel();

        var popup = MoneyPopupScene.Instantiate<MoneyPopup>();
        AddChild(popup);
        popup.Play(value, new Vector2(x, CounterLineY));
    }

    // Repõe o balcão depois do fim do pedido
    private void OnOrderFinished()
    {
        Tween tween = CreateTween();
        tween.TweenInterval(Settings.RestockDelay);
        tween.TweenCallback(Callable.From(RefillCounter));
    }

    // Mostra o faturamento da barraca
    private void UpdateEarningsLabel()
    {
        _earningsLabel.Text = MoneyManager.Format(Earnings);
    }
}
