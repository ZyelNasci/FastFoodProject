using Godot;

// Cria as barracas que o jogador tem e vende as novas. Fica na cena principal, ao lado das janelas
public partial class StoreManager : Node
{
    private const string Section = "player";
    private const string CountKey = "stores";

    // Avisa que a quantidade de barracas mudou
    [Signal] public delegate void CountChangedEventHandler();

    /// <summary>Cena usada para criar cada barraca.</summary>
    [Export] public PackedScene StoreScene { get; private set; }

    /// <summary>Preços e limite de barracas.</summary>
    [Export] public ExpansionSettings Settings { get; private set; }

    /// <summary>Onde a primeira barraca aparece.</summary>
    [Export] public Vector2 FirstPosition { get; private set; } = new(823, 359);

    /// <summary>Distância entre uma barraca nova e a anterior.</summary>
    [Export] public Vector2 Spacing { get; private set; } = new(156, 0);

    // Quantas barracas o jogador tem
    public int Count { get; private set; }

    // Diz se ainda cabe mais uma barraca
    public bool CanAddStore => Count < Settings.MaxStores;

    // Preço da próxima barraca. A primeira é de graça
    public double NextPrice => Settings.FirstPrice * Mathf.Pow(Settings.PriceMultiplier, Count - 1);

    private SaveManager _save;
    private MoneyManager _money;

    // Lê quantas barracas o jogador tem e cria todas
    public override void _Ready()
    {
        _money = GetNode<MoneyManager>("/root/MoneyManager");
        Count = Mathf.Clamp(_save.Data.GetValue(Section, CountKey, 1).AsInt32(), 1, Settings.MaxStores);

        // A cena ainda está sendo montada, então as barracas entram logo depois
        for (int i = 0; i < Count; i++)
            CallDeferred(MethodName.CreateStore, i);
    }

    // Passa a participar do save
    public override void _EnterTree()
    {
        _save = GetNode<SaveManager>("/root/SaveManager");
        _save.Saving += WriteSave;
    }

    // Deixa de participar do save
    public override void _ExitTree()
    {
        _save.Saving -= WriteSave;
    }

    // Compra mais uma barraca, se houver dinheiro e espaço
    public void TryBuyStore()
    {
        if (!CanAddStore || !_money.TrySpend(NextPrice)) return;

        CreateStore(Count);
        Count++;
        EmitSignal(SignalName.CountChanged);
    }

    // Cria a barraca de número index, começando em 0
    private void CreateStore(int index)
    {
        var store = StoreScene.Instantiate<FoodStore>();
        store.SaveId = $"store_{index + 1}";
        store.Name = $"Store{index + 1}";
        store.Position = FirstPosition + Spacing * index;
        GetParent().AddChild(store);
    }

    // Guarda quantas barracas o jogador tem
    private void WriteSave(ConfigFile data)
    {
        data.SetValue(Section, CountKey, Count);
    }
}
