using Godot;
using System.Collections.Generic;
using System.Linq;

// Cria as barracas que o jogador tem e vende as novas. Fica na cena principal, ao lado das janelas
public partial class StoreManager : Node
{
    private const string Section = "player";
    private const string CountKey = "stores";
    private const int FreeStores = 1;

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


    // Quantas barracas o jogador tem
    public int Count { get; private set; }

    // Diz se ainda cabe mais uma barraca
    public bool CanAddStore => Count < Settings.MaxStores;

    // Preço da próxima barraca. A primeira é de graça
    public double NextPrice => Settings.FirstPrice * System.Math.Pow(Settings.PriceMultiplier, Count - 1);

    private SaveManager _save;
    private MoneyManager _money;
    private PrestigeManager _prestige;
    private bool _isNewGame;

    // Lê quantas barracas o jogador tem e cria todas. Um jogo novo começa com uma, mais as que as vantagens permanentes dão
    public override void _Ready()
    {
        _money = GetNode<MoneyManager>("/root/MoneyManager");
        _isNewGame = !_save.Data.HasSectionKey(Section, CountKey);
        _prestige = GetNode<PrestigeManager>("/root/PrestigeManager");
        _prestige.PerkBought += OnPerkBought;
        int firstCount = FreeStores + Mathf.RoundToInt(_prestige.GetBonus(PerkType.ExtraStore));
        Count = Mathf.Clamp(_save.Data.GetValue(Section, CountKey, firstCount).AsInt32(), 1, Settings.MaxStores);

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
        _prestige.PerkBought -= OnPerkBought;
    }

    // A vantagem de começar com mais uma barraca também dá uma na hora, atrás da tela de prestígio
    private void OnPerkBought(PerkData perk)
    {
        if (perk.Type != PerkType.ExtraStore || !CanAddStore) return;

        AddStore();
        PrestigeWindow.Find(GetTree()).MoveToFront();
    }

    // Compra mais uma barraca, com os Royalties, se houver o bastante e espaço
    public void TryBuyStore()
    {
        if (!CanAddStore || !_money.Royalties.TrySpend(NextPrice)) return;

        GetNode<AchievementManager>("/root/AchievementManager").Add(AchievementType.StoresBought);
        AddStore();
    }

    // Quantas barracas o jogador do save comprou: todas, menos a primeira e as que as vantagens permanentes deram
    public static long CountBought(ConfigFile data, float extraStores)
    {
        return Mathf.Max(data.GetValue(Section, CountKey, FreeStores).AsInt32() - FreeStores - Mathf.RoundToInt(extraStores), 0);
    }

    // Põe mais uma barraca na tela, em um espaço livre
    private void AddStore()
    {
        FoodStore store = CreateStore(Count);
        store.DragTo(FindFreePosition(store));
        Count++;
        EmitSignal(SignalName.CountChanged);
        store.Celebrate();
    }

    // Cria uma barraca que o jogador já tinha. Elas aparecem uma depois da outra.
    // Num jogo novo, a primeira fica no meio da tela, e as que vêm a mais procuram um espaço livre ao lado dela
    private void LoadStore(int index)
    {
        const float interval = 0.08f;
        FoodStore store = CreateStore(index, _isNewGame);
        if (_isNewGame)
            store.DragTo(index == 0 ? FindCenter(store) : FindFreePosition(store));

        Juice.Of(store).PopIn(index * interval);
    }

    // Cria a barraca de número index, começando em 0
    private FoodStore CreateStore(int index, bool isNewGame = false)
    {
        var store = StoreScene.Instantiate<FoodStore>();
        store.SaveId = $"store_{index + 1}";
        store.Name = $"Store{index + 1}";
        store.Position = GetViewport().GetVisibleRect().GetCenter();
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

    // Posição que deixa a parte visível da barraca bem no meio da tela
    private static Vector2 FindCenter(FoodStore store)
    {
        return store.GlobalPosition + store.GetViewportRect().GetCenter() - store.VisibleRect.GetCenter();
    }

    // Procura um espaço livre encostado em uma barraca solta ou por fora de um grupo: à direita, à esquerda, embaixo e em cima.
    // Se não houver, ela fica no meio da tela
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
