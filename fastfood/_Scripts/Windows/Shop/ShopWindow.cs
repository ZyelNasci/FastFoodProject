using Godot;
using System.Collections.Generic;
using System.Linq;

// Menu de compras de uma barraca, que abre ao lado dela, ou por cima sem espaço. Cada barraca tem o seu. Mostra uma parte por vez: comidas, upgrades ou skins
public partial class ShopWindow : OfferWindow
{
    // No painel sem abas, o título fica no lugar delas
    protected override float TopWithoutTabs => IsOver ? _title.OffsetBottom + 2f : base.TopWithoutTabs;

    // A moldura combina com a da barraca
    protected override Texture2D SideTexture => _store.MenuFrame ?? base.SideTexture;

    private FoodStore _store;
    private Label _title;
    private bool _hasTabs;

    // Diz de qual barraca é este menu. Chamado antes de entrar na cena
    public void Setup(FoodStore store)
    {
        _store = store;
    }

    // Guarda o título
    public override void _Ready()
    {
        base._Ready();
        _title = GetNode<Label>("Title");
    }

    // Abre uma parte do Shop, ou fecha se ela já está aberta
    public void Toggle(ShopSection section)
    {
        if (_store.OpenSection == section)
            Close();
        else
            OpenSection(section);
    }

    // Abre uma parte do Shop
    public void OpenSection(ShopSection section)
    {
        if (_store.OpenSection == null)
        {
            _store.ShopChanged += OnShopChanged;
            _store.Money.Changed += OnMoneyChanged;
        }

        var tabs = GetTabs(section).ToList();
        _title.Text = section.ToString();
        _hasTabs = tabs.Count > 1;
        ShowTabs(tabs);
        AttachTo(_store);
        _store.SetOpenSection(section);
    }

    // Fecha e deixa de acompanhar a barraca
    public override void Close()
    {
        base.Close();
        if (_store.OpenSection == null) return;

        _store.ShopChanged -= OnShopChanged;
        _store.Money.Changed -= OnMoneyChanged;
        _store.SetOpenSection(null);
    }

    // Cria todas as ofertas de uma parte do Shop, mesmo com a janela fechada
    public IEnumerable<ShopOffer> CreateOffers(ShopSection section)
    {
        return GetTabs(section).SelectMany(GetOffers);
    }

    // Mostra as ofertas da aba para a barraca
    protected override IEnumerable<ShopOffer> GetOffers(ShopTab tab)
    {
        return ((StoreTab)tab).CreateOffers(_store, Catalog);
    }

    // Abas de uma parte do Shop
    private IEnumerable<StoreTab> GetTabs(ShopSection section)
    {
        return Tabs.Cast<StoreTab>().Where(tab => tab.Section == section);
    }

    // No painel, as abas ocupam o lugar do título. Ao lado, ele fica na barra
    protected override void OnPlaceChanged()
    {
        base.OnPlaceChanged();
        _title.Visible = !IsOver || !_hasTabs;
    }

    // Atualiza a lista e a moldura depois de uma compra ou troca
    private void OnShopChanged()
    {
        RefreshItems();
        RefreshTexture();
    }

    // Atualiza a lista quando o dinheiro da barraca muda
    private void OnMoneyChanged(double total)
    {
        RefreshItems();
    }
}
