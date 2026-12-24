using System;
using System.Collections.Generic;
using System.Linq;

// Aba com os upgrades para todas as lojas
public partial class BulkUpgradeTab : BulkTab
{
    public override ShopSection Section => ShopSection.Upgrades;

    // Cria uma oferta por upgrade
    public override IEnumerable<ShopOffer> CreateOffers(Func<IEnumerable<FoodStore>> getStores, MoneyManager money, ContentCatalog catalog)
    {
        return catalog.Upgrades.Select(upgrade => new BulkUpgradeOffer(getStores, money, upgrade));
    }
}
