using System;
using System.Collections.Generic;

// Base das abas da janela de compras para todas as lojas
public abstract partial class BulkTab : ShopTab
{
    // Parte da janela em que esta aba aparece
    public abstract ShopSection Section { get; }

    // Cria as ofertas desta aba
    public abstract IEnumerable<ShopOffer> CreateOffers(Func<IEnumerable<FoodStore>> getStores, MoneyManager money, ContentCatalog catalog);
}
