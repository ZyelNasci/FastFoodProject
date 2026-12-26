using Godot;
using System.Collections.Generic;
using System.Linq;

// Base das janelas com abas e uma lista de ofertas. Cada janela diz o que entra na lista
public abstract partial class OfferWindow : AttachedWindow
{
    /// <summary>Cena de uma linha da lista.</summary>
    [Export] public PackedScene ItemScene { get; private set; }

    protected ContentCatalog Catalog { get; private set; }
    protected IReadOnlyList<ShopTab> Tabs { get; private set; }

    // Barrinha entre um item e outro
    private static readonly Color DividerColor = new(1f, 0.9f, 0.75f, 0.22f);

    // Onde a lista começa quando não há abas para escolher
    protected virtual float TopWithoutTabs => _tabBar.OffsetTop;

    private readonly List<ShopItem> _items = new();
    private readonly List<Control> _dividers = new();
    private ShopTab _tab;
    private Control _tabBar;
    private Label _tabTitle;
    private ScrollContainer _scroll;
    private Control _list;
    private float _listTop;
    private bool _hasChoice;

    // Liga as abas
    public override void _Ready()
    {
        base._Ready();
        Catalog = GetNode<ContentCatalog>("/root/ContentCatalog");
        _tabBar = GetNode<Control>("Tabs");
        _tabTitle = GetNode<Label>("CategoryTitle");
        _scroll = GetNode<ScrollContainer>("Scroll");
        _list = GetNode<Control>("Scroll/List");
        _listTop = _scroll.OffsetTop;

        Tabs = _tabBar.GetChildren().OfType<ShopTab>().ToList();
        foreach (ShopTab tab in Tabs)
            tab.Pressed += () => ShowTab(tab);
    }

    // Refaz as linhas ao trocar o idioma, porque algumas são montadas no código
    public override void _Notification(int what)
    {
        base._Notification(what);
        if (what == NotificationTranslationChanged && IsNodeReady())
            RefreshItems();
    }

    // Diz quais ofertas aparecem numa aba
    protected abstract IEnumerable<ShopOffer> GetOffers(ShopTab tab);

    // Mostra só estas abas, na última usada entre elas. Com uma só, a lista sobe para o lugar das abas
    protected void ShowTabs(IReadOnlyList<ShopTab> tabs)
    {
        foreach (ShopTab tab in Tabs)
            tab.Visible = tabs.Contains(tab);

        _hasChoice = tabs.Count > 1;
        _tabBar.Visible = _hasChoice;
        _tabTitle.Visible = _hasChoice;
        PlaceList();
        ShowTab(tabs.Contains(_tab) ? _tab : tabs[0]);
    }

    // O lugar novo muda onde a lista começa
    protected override void OnPlaceChanged()
    {
        _listTop = _scroll.OffsetTop;
        PlaceList();
    }

    // Põe o começo da lista embaixo das abas, ou no lugar delas quando só há uma
    private void PlaceList()
    {
        _scroll.OffsetTop = _hasChoice ? _listTop : TopWithoutTabs;
    }

    // Atualiza o estado de todas as linhas
    protected void RefreshItems()
    {
        foreach (ShopItem item in _items)
            item.Refresh();
    }

    // Mostra as ofertas de uma aba, a partir do começo da lista
    private void ShowTab(ShopTab tab)
    {
        _tab = tab;
        tab.ButtonPressed = true;
        _tabTitle.Text = tab.Title;
        _scroll.ScrollVertical = 0;
        FillList();

        // As linhas aparecem uma depois da outra, sem balançar para fora da janela
        const float interval = 0.04f;
        for (int i = 0; i < _items.Count; i++)
        {
            Juice row = Juice.Of(_items[i]);
            row.IsCalm = true;
            row.PopIn(i * interval);
        }
    }

    // Refaz as linhas da lista
    private void FillList()
    {
        foreach (ShopItem item in _items)
        {
            _list.RemoveChild(item);
            item.QueueFree();
        }

        foreach (Control divider in _dividers)
        {
            _list.RemoveChild(divider);
            divider.QueueFree();
        }

        _items.Clear();
        _dividers.Clear();
        foreach (ShopOffer offer in GetOffers(_tab))
        {
            if (_items.Count > 0)
                AddDivider();

            var item = ItemScene.Instantiate<ShopItem>();
            _list.AddChild(item);
            item.Setup(offer, this);
            _items.Add(item);
        }

        RefreshItems();
    }

    // Põe uma barrinha fina no fim da lista, para separar o próximo item
    private void AddDivider()
    {
        var divider = new ColorRect { Color = DividerColor, CustomMinimumSize = new Vector2(0f, 1f), MouseFilter = Control.MouseFilterEnum.Ignore };
        _list.AddChild(divider);
        _dividers.Add(divider);
    }
}
