using Godot;
using System.Collections.Generic;
using System.Linq;

// Aba da janela de skins, com todas as skins de uma categoria
public partial class SkinPurchaseTab : ShopTab
{
    /// <summary>Categoria que esta aba mostra.</summary>
    [Export] public SkinCategory Category { get; private set; }

    // Cria uma oferta por skin da categoria
    public IEnumerable<ShopOffer> CreateOffers(SkinManager skins, ContentCatalog catalog)
    {
        return catalog.Skins.Where(skin => skin.Category == Category).Select(skin => new SkinPurchaseOffer(skins, skin));
    }
}
