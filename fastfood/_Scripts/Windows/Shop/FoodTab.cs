using Godot;
using System.Collections.Generic;
using System.Linq;

// Aba com as comidas de uma categoria
public partial class FoodTab : StoreTab
{
    /// <summary>Categoria que esta aba mostra.</summary>
    [Export] public FoodCategory Category { get; private set; }

    public override ShopSection Section => ShopSection.Foods;

    // Cria uma oferta por comida da categoria
    public override IEnumerable<ShopOffer> CreateOffers(FoodStore store, ContentCatalog catalog)
    {
        return catalog.Foods.Where(food => food.Category == Category).Select(food => new FoodOffer(store, food));
    }
}
