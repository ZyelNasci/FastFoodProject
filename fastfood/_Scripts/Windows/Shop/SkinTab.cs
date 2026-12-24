using Godot;
using System.Collections.Generic;
using System.Linq;

// Aba do Shop com as skins já compradas de uma categoria, para a barraca escolher qual usa
public partial class SkinTab : StoreTab
{
    /// <summary>Categoria que esta aba mostra.</summary>
    [Export] public SkinCategory Category { get; private set; }

    public override ShopSection Section => ShopSection.Skins;

    // Cria uma oferta por skin comprada da categoria
    public override IEnumerable<ShopOffer> CreateOffers(FoodStore store, ContentCatalog catalog)
    {
        var skins = GetNode<SkinManager>("/root/SkinManager");
        return catalog.Skins.Where(skin => skin.Category == Category && skins.IsOwned(skin)).Select(skin => new SkinOffer(store, skin));
    }
}
