using Godot;
using System.Collections.Generic;
using System.Linq;

// Cria as barracas que o jogador tem e vende as novas. Fica na cena principal, ao lado das janelas
public partial class StoreManager : Node
{
    private const string Section = "player";
    private const string CountKey = "stores";

    // Avisa que a quantidade de barracas mudou
    [Signal] public delegate void CountChangedEventHandler();

    /// <summary>Cena usada para criar cada barraca.</summary>
    [Export] public PackedScene StoreScene { get; private set; }

    /// <summary>Cena do menu de compras que cada barraca tem.</summary>
    [Export] public PackedScene ShopScene { get; private set; }

    /// <summary>Cena do menu de estatísticas que cada barraca tem.</summary>
    [Export] public PackedScene StatsScene { get; private set; }

    /// <summary>Preços e limite de barracas.</summary>
    [Export] public ExpansionSettings Settings { get; private set; }

    /// <summary>Onde a primeira barraca aparece. As novas procuram um espaço livre ao lado das outras.</summary>
    [Export] public Vector2 FirstPosition { get; private set; } = new(823, 359);

    // Quantas barracas o jogador tem
    public int Count { get; private set; }

    // Diz se ainda cabe mais uma barraca
    public bool CanAddStore => Count < Settings.MaxStores;

    // Preço da próxima barraca. A primeira é de graça
    public double NextPrice => Settings.FirstPrice * System.Math.Pow(Settings.PriceMultiplier, Count - 1);

    private SaveManager _save;
    private MoneyManager _money;
    private bool _isNewGame;

    // Lê quantas barracas o jogador tem e cria todas
    public override void _Ready()
    {
        _money = GetNode<MoneyManager>("/root/MoneyManager");
        _isNewGame = !_save.Data.HasSectionKey(Section, CountKey);
        Count = Mathf.Clamp(_save.Data.GetValue(Section, CountKey, 1).AsInt32(), 1, Settings.MaxStores);

        // A cena ainda está sendo montada, então as barracas entram logo depois
        for (int i = 0; i < Count; i++)
            CallDeferred(MethodName.LoadStore, i);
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

    // Compra mais uma barraca, com os Royalties, se houver o bastante e espaço
    public void TryBuyStore()
    {
        if (!CanAddStore || !_money.Royalties.TrySpend(NextPrice)) return;

        FoodStore store = CreateStore(Count);
        store.DragTo(FindFreePosition(store));
        Count++;
        EmitSignal(SignalName.CountChanged);
        store.Celebrate();
    }

    // Cria uma barraca que o jogador já tinha. Elas aparecem uma depois da outra
    private void LoadStore(int index)
    {
        const float interval = 0.08f;
        Juice.Of(CreateStore(index, _isNewGame)).PopIn(index * interval);
    }

    // Cria a barraca de número index, começando em 0
    private FoodStore CreateStore(int index, bool isNewGame = false)
    {
        var store = StoreScene.Instantiate<FoodStore>();
        store.SaveId = $"store_{index + 1}";
        store.Name = $"Store{index + 1}";
        store.Position = FirstPosition;
        store.IsNewGame = isNewGame;
        GetParent().AddChild(store);
        AddMenus(store);
        return store;
    }

    // Cria os menus de uma barraca, fechados. Cada uma tem os seus, para vários ficarem abertos ao mesmo tempo
    private void AddMenus(FoodStore store)
    {
        var shop = ShopScene.Instantiate<ShopWindow>();
        shop.Name = store.Name + "Shop";
        shop.Setup(store);
        GetParent().AddChild(shop);

        var stats = StatsScene.Instantiate<StatsWindow>();
        stats.Name = store.Name + "Stats";
        stats.Setup(store);
        GetParent().AddChild(stats);

        store.SetMenus(shop, stats);
    }

    // Procura um espaço livre encostado em uma barraca solta ou por fora de um grupo: à direita, à esquerda, embaixo e em cima.
    // Se não houver, ela fica na posição inicial
    private Vector2 FindFreePosition(FoodStore newStore)
    {
        Rect2 window = newStore.SnapRect;
        var screen = new Rect2(Vector2.Zero, newStore.GetViewportRect().Size);
        List<Rect2> others = StoreGroupManager.Find(GetTree()).GetSnapTargets(newStore);

        // O menu principal solto não serve de vizinho, mas a barraca desvia dele se der
        var menu = MainMenuWindow.Find(GetTree());
        List<Rect2> anchors = others.Where(rect => rect != menu.SnapRect).ToList();
        Vector2? place = FindFreeCorner(window, anchors, others, screen) ?? FindFreeCorner(window, anchors, anchors, screen);
        return newStore.GlobalPosition + (place - window.Position ?? Vector2.Zero);
    }

    // Procura o canto livre encostado em uma das áreas, sem cobrir nenhum obstáculo. Nulo se não houver
    private static Vector2? FindFreeCorner(Rect2 window, List<Rect2> anchors, List<Rect2> obstacles, Rect2 screen)
    {
        foreach (Rect2 other in anchors)
        {
            Vector2[] corners =
            {
                new(other.End.X, other.Position.Y),
                new(other.Position.X - window.Size.X, other.Position.Y),
                new(other.Position.X, other.End.Y),
                new(other.Position.X, other.Position.Y - window.Size.Y)
            };

            foreach (Vector2 corner in corners)
            {
                var area = new Rect2(corner, window.Size);
                if (screen.Encloses(area) && !obstacles.Any(rect => rect.Intersects(area))) return corner;
            }
        }

        return null;
    }

    // Guarda quantas barracas o jogador tem
    private void WriteSave(ConfigFile data)
    {
        data.SetValue(Section, CountKey, Count);
    }
}
