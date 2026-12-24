using Godot;
using System;
using System.Collections.Generic;
using System.Linq;

// Aba com as comidas de uma categoria para todas as lojas
public partial class BulkFoodTab : BulkTab
{
    /// <summary>Categoria que esta aba mostra.</summary>
    [Export] public FoodCategory Category { get; private set; }

    public override ShopSection Section => ShopSection.Foods;

    // Cria uma oferta por comida da categoria
    public override IEnumerable<ShopOffer> CreateOffers(Func<IEnumerable<FoodStore>> getStores, MoneyManager money, ContentCatalog catalog)
    {
        return catalog.Foods.Where(food => food.Category == Category).Select(food => new BulkFoodOffer(getStores, money, food));
    }
}
