using Godot;
using System.Collections.Generic;
using System.Linq;

// Janela de compras colada em uma barraca. Mostra uma parte por vez: comidas, upgrades ou skins
public partial class ShopWindow : OfferWindow
{
    private const string GroupName = "ShopWindow";

    private FoodStore _store;
    private Texture2D _defaultFrame;

    // Procura o Shop na cena
    public static ShopWindow Find(SceneTree tree)
    {
        return tree.GetFirstNodeInGroup(GroupName) as ShopWindow;
    }

    // Entra no grupo, para as barracas acharem
    public override void _Ready()
    {
        base._Ready();
        AddToGroup(GroupName);
        _defaultFrame = Sprite.Texture;
    }

    // Abre uma parte do Shop na barraca, ou fecha se ela já está aberta
    public void Toggle(FoodStore store, ShopSection section)
    {
        if (store.OpenSection == section)
            Close();
        else
            OpenFor(store, section);
    }

    // Abre uma parte do Shop colada na barraca. Há um Shop só, então ele sai da barraca em que estava
    public void OpenFor(FoodStore store, ShopSection section)
    {
        // Só uma barraca fica com janela aberta por vez
        StatsWindow.Find(GetTree())?.Close();
        if (_store != store)
        {
            Close();
            _store = store;
            _store.ShopChanged += OnStoreChanged;
        }

        GetNode<Label>("Title").Text = section.ToString();
        MatchFrame();
        ShowTabs(GetTabs(section).ToList());
        AttachTo(store);
        store.SetOpenSection(section);
    }

    // Fecha e deixa de acompanhar a barraca
    public override void Close()
    {
        base.Close();
        if (_store != null)
        {
            _store.ShopChanged -= OnStoreChanged;
            _store.SetOpenSection(null);
        }

        _store = null;
    }

    // Cria todas as ofertas de uma parte do Shop para uma barraca, mesmo com a janela fechada
    public IEnumerable<ShopOffer> CreateOffers(FoodStore store, ShopSection section)
    {
        return GetTabs(section).SelectMany(tab => tab.CreateOffers(store, Catalog));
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

    // Atualiza a lista e a moldura depois de uma compra ou troca
    private void OnStoreChanged()
    {
        RefreshItems();
        MatchFrame();
    }

    // Usa a versão para menus da moldura que a barraca está usando
    private void MatchFrame()
    {
        Sprite.Texture = _store.MenuFrame ?? _defaultFrame;
    }
}
