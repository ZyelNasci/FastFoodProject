using System.Collections.Generic;
using System.Linq;

// Aba com os upgrades
public partial class UpgradeTab : ShopTab
{
    // Cria uma oferta por upgrade
    public override IEnumerable<ShopOffer> CreateOffers(FoodStore store, ContentCatalog catalog)
    {
        return catalog.Upgrades.Select(upgrade => new UpgradeOffer(store, upgrade));
    }
}
