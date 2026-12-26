using Godot;
using System.Collections.Generic;

// Bolinha dos botões de uma barraca, com as compras só dela
public partial class ShopBadge : OfferBadge
{
    protected override bool IsSectionOpen => _store.OpenSection == Section;

    private FoodStore _store;

    // Liga a bolinha à barraca, quando ela já está pronta
    public void Setup(FoodStore store)
    {
        _store = store;
        _store.ShopChanged += Refresh;
        _store.Money.Changed += _ => Refresh();
        _store.OpenSectionChanged += Refresh;

        // O Shop da barraca fica pronto depois dela
        Callable.From(Refresh).CallDeferred();
    }

    // Ofertas desta parte do Shop para a barraca
    protected override IEnumerable<ShopOffer> GetOffers()
    {
        return _store?.Shop?.CreateOffers(Section);
    }
}
