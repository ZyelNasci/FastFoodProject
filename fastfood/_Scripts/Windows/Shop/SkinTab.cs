using System.Collections.Generic;
using System.Linq;

// Aba com as skins
public partial class SkinTab : ShopTab
{
    // Cria uma oferta por skin
    public override IEnumerable<ShopOffer> CreateOffers(FoodStore store, ContentCatalog catalog)
    {
        return catalog.Skins.Select(skin => new SkinOffer(store, skin));
    }
}
