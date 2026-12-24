using Godot;
using System.Collections.Generic;
using System.Linq;

// Janela do Shop. Cada aba mostra uma lista de ofertas para a barraca que a abriu
public partial class ShopWindow : PopupWindow
{
    private const string GroupName = "ShopWindow";
    private const float StoreGap = 4f;

    /// <summary>Cena de uma linha da lista.</summary>
    [Export] public PackedScene ItemScene { get; private set; }

    private readonly List<ShopItem> _items = new();
    private ContentCatalog _catalog;
    private MoneyManager _money;
    private FoodStore _store;
    private ShopTab _tab;
    private Control _list;

    // Procura o Shop na cena
    public static ShopWindow Find(SceneTree tree)
    {
        return tree.GetFirstNodeInGroup(GroupName) as ShopWindow;
    }

    // Liga as abas e escolhe a primeira
    public override void _Ready()
    {
        base._Ready();
        AddToGroup(GroupName);
        _catalog = GetNode<ContentCatalog>("/root/ContentCatalog");
        _money = GetNode<MoneyManager>("/root/MoneyManager");
        _money.TotalChanged += OnMoneyChanged;
        _list = GetNode<Control>("Scroll/List");

        List<ShopTab> tabs = GetNode("Tabs").GetChildren().OfType<ShopTab>().ToList();
        foreach (ShopTab tab in tabs)
            tab.Pressed += () => ShowTab(tab);

        _tab = tabs[0];
    }

    // Deixa de acompanhar o dinheiro ao sair da cena
    public override void _ExitTree()
    {
        base._ExitTree();
        _money.TotalChanged -= OnMoneyChanged;
    }

    // Abre ao lado da barraca, do mesmo tamanho e com as compras dela
    public void OpenFor(FoodStore store)
    {
        if (_store != null)
            _store.ShopChanged -= RefreshItems;

        _store = store;
        _store.ShopChanged += RefreshItems;
        ShowTab(_tab);
        Open();
        MatchSize(store);
        PlaceBeside(store);
    }

    // Mostra as ofertas de uma aba
    private void ShowTab(ShopTab tab)
    {
        _tab = tab;
        tab.SetPressedNoSignal(true);
        GetNode<Label>("CategoryTitle").Text = tab.Title;
        GetNode<ScrollContainer>("Scroll").ScrollVertical = 0;

        foreach (ShopItem item in _items)
        {
            _list.RemoveChild(item);
            item.QueueFree();
        }

        _items.Clear();
        foreach (ShopOffer offer in tab.CreateOffers(_store, _catalog))
        {
            var item = ItemScene.Instantiate<ShopItem>();
            _list.AddChild(item);
            item.Setup(offer);
            _items.Add(item);
        }

        RefreshItems();
    }

    // Atualiza as linhas quando o dinheiro muda
    private void OnMoneyChanged(double total)
    {
        RefreshItems();
    }

    // Atualiza o estado de todas as linhas
    private void RefreshItems()
    {
        foreach (ShopItem item in _items)
            item.Refresh(_money.Total);
    }

    // Põe a janela à direita da barraca, ou à esquerda se não couber
    private void PlaceBeside(FoodStore store)
    {
        float distance = store.HalfSize.X + HalfSize.X + StoreGap;
        float right = store.GlobalPosition.X + distance;
        bool fits = right + HalfSize.X <= GetViewportRect().Size.X;
        DragTo(new Vector2(fits ? right : store.GlobalPosition.X - distance, store.GlobalPosition.Y));
    }
}
