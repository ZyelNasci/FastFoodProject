using Godot;
using System.Collections.Generic;
using System.Linq;

// Menu de compras de uma barraca, que cai da barra dela como um dropdown. Cada barraca tem o seu. Mostra uma parte por vez: comidas, upgrades ou skins
public partial class ShopWindow : OfferWindow
{
    // Sem abas, o título fica no lugar delas
    protected override float TopWithoutTabs => _title.OffsetBottom + 2f;

    private FoodStore _store;
    private Label _title;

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
            OpenOver(section);
    }

    // Abre uma parte do Shop
    public void OpenOver(ShopSection section)
    {
        if (_store.OpenSection == null)
        {
            _store.ShopChanged += RefreshItems;
            _store.Money.Changed += OnMoneyChanged;
        }

        var tabs = GetTabs(section).ToList();
        _title.Text = section.ToString();
        _title.Visible = tabs.Count == 1;
        ShowTabs(tabs);
        AttachTo(_store);
        _store.SetOpenSection(section);
    }

    // Fecha e deixa de acompanhar a barraca
    public override void Close()
    {
        base.Close();
        if (_store.OpenSection == null) return;

        _store.ShopChanged -= RefreshItems;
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

    // Atualiza a lista quando o dinheiro da barraca muda
    private void OnMoneyChanged(double total)
    {
        RefreshItems();
    }
}
