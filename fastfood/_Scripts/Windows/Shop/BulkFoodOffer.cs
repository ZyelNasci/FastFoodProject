using Godot;
using System;
using System.Collections.Generic;

// Oferta de uma comida para todas as lojas que ainda não têm
public class BulkFoodOffer : BulkOffer
{
    private readonly FoodData _food;

    public override string Title => _food.DisplayName;
    public override Texture2D Icon => _food.Texture;
    public override string StatusText => HasPending ? null : "Owned";
    public override string PurchaseId => _food.Id;

    // Explica que a comida entra no lugar da que está à venda, e mostra em cada loja se ela já tem
    public override InfoText Details => new(
        LanguageManager.Translate(Title),
        $"{FoodOffer.GetCategoryRule(_food.Category)}\n{LanguageManager.Translate("The stores that buy it start selling it right away.")}",
        LanguageManager.Translate("Earns {0} per sale", MoneyManager.Format(_food.Price)),
        store => new StoreNote(Icon, HasItem: store.IsOwned(_food), IconScale: 0.5f));

    // Guarda a comida
    public BulkFoodOffer(Func<IEnumerable<FoodStore>> getStores, MoneyManager money, FoodData food) : base(getStores, money)
    {
        _food = food;
    }

    // Só as lojas que ainda não têm a comida
    protected override bool CanBuy(FoodStore store)
    {
        return !store.IsOwned(_food);
    }

    // O preço é o mesmo em todas as lojas
    protected override double GetPrice(FoodStore store)
    {
        return _food.UnlockPrice;
    }

    // Compra e já começa a vender
    protected override void Buy(FoodStore store)
    {
        store.TryBuy(_food);
    }

    // Quanto a comida rende, sem os upgrades, que mudam de loja para loja
    protected override string GetEffect(IReadOnlyCollection<FoodStore> targets)
    {
        return LanguageManager.Translate("Earns {0}", MoneyManager.Format(_food.Price));
    }
}
