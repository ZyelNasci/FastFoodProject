using Godot;
using System.Collections.Generic;

// Janela que vende as skins. Abre pelo menu principal, e a compra vale para todas as barracas
public partial class SkinShopWindow : OfferWindow
{
    private const string GroupName = "SkinShopWindow";

    // Procura a janela de skins na cena
    public static SkinShopWindow Find(SceneTree tree)
    {
        return tree.GetFirstNodeInGroup(GroupName) as SkinShopWindow;
    }

    // Entra no grupo, para o menu principal achar
    public override void _Ready()
    {
        base._Ready();
        AddToGroup(GroupName);
    }

    // Abre colada no menu principal
    public void OpenFor(MainMenuWindow menu)
    {
        ShowTabs(Tabs);
        AttachTo(menu);
    }

    // Mostra as skins da categoria da aba
    protected override IEnumerable<ShopOffer> GetOffers(ShopTab tab)
    {
        return ((SkinPurchaseTab)tab).CreateOffers(Skins, Catalog);
    }
}
