using Godot;
using System.Collections.Generic;
using System.Linq;

// Aba do Shop com as skins de uma categoria, para a barraca comprar ou escolher qual usa
public partial class SkinTab : StoreTab
{
    /// <summary>Categoria que esta aba mostra.</summary>
    [Export] public SkinCategory Category { get; private set; }

    public override ShopSection Section => ShopSection.Skins;

    // Cria uma oferta por skin da categoria
    public override IEnumerable<ShopOffer> CreateOffers(FoodStore store, ContentCatalog catalog)
    {
        return catalog.Skins.Where(skin => skin.Category == Category).Select(skin => new SkinOffer(store, skin));
    }
}
