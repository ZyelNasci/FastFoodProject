using System.Collections.Generic;

// Base das abas do Shop, que mostram ofertas para uma barraca
public abstract partial class StoreTab : ShopTab
{
    // Parte do Shop em que esta aba aparece
    public abstract ShopSection Section { get; }

    // Cria as ofertas desta aba para uma barraca
    public abstract IEnumerable<ShopOffer> CreateOffers(FoodStore store, ContentCatalog catalog);
}
