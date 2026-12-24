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
        ShowTabs(Tabs.Where(tab => ((StoreTab)tab).Section == section).ToList());
        AttachTo(store);
    }

    // Fecha e deixa de acompanhar a barraca
    public override void Close()
    {
        base.Close();
        if (_store != null)
            _store.ShopChanged -= OnStoreChanged;

        _store = null;
    }

    // Mostra as ofertas da aba para a barraca
    protected override IEnumerable<ShopOffer> GetOffers(ShopTab tab)
    {
        return ((StoreTab)tab).CreateOffers(_store, Catalog);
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
