using Godot;
using System;
using System.Collections.Generic;
using System.Linq;

// Oferta de uma comida para todas as lojas: quem não tem compra, e quem já tem sobe um nível
public class BulkFoodOffer : BulkOffer
{
    private readonly FoodData _food;

    public override string Title => _food.DisplayName;
    public override Texture2D Icon => _food.Texture;
    public override string StatusText => HasPending ? null : "Max";

    // Só vira uma compra nova quando todas as lojas passam do nível atual, para a bolinha não acender a cada loja
    public override string PurchaseId => $"{_food.Id} {Stores.Select(store => store.IsOwned(_food) ? store.FoodLevels.GetLevel(_food) : -1).DefaultIfEmpty().Min()}";

    // Como na loja, os níveis de uma comida guardada não chamam a atenção
    public override bool IsNews => Stores.Any(store => WillBuy(store) && (!store.IsOwned(_food) || store.IsEquipped(_food)));

    // Explica a compra e mostra em cada loja o nível que ela tem
    public override InfoText Details => new(
        LanguageManager.Translate(Title),
        $"{FoodOffer.GetCategoryRule(_food.Category)}\n{LanguageManager.Translate("Stores without it buy it and start selling it right away. The others go up one level.")}{(Stores.FirstOrDefault() is { } store ? FoodOffer.GetRecipeLines(store, _food) : "")}",
        LanguageManager.Translate("Earns {0} per sale", MoneyManager.Format(_food.Price)),
        GetLevel, GetReceiver);

    // Guarda a comida
    public BulkFoodOffer(Func<IEnumerable<FoodStore>> getStores, FoodData food) : base(getStores)
    {
        _food = food;
    }

    // Nível da comida na loja, ou a marca de que ela não tem
    private StoreNote GetLevel(FoodStore store)
    {
        return store.IsOwned(_food)
            ? new StoreNote(Icon, $"{store.FoodLevels.GetLevel(_food)}/{store.Settings.MaxFoodLevel}", IconScale: 0.5f)
            : new StoreNote(Icon, HasItem: false, IconScale: 0.5f);
    }

    // O que a loja vai receber: um "+" se é a comida, ou os níveis, como "3 > 4"
    private StoreNote GetReceiver(FoodStore store)
    {
        if (!WillBuy(store)) return GetLevel(store) with { WillBuy = false };

        int level = store.FoodLevels.GetLevel(_food);
        return new StoreNote(Icon, store.IsOwned(_food) ? $"{level} > {level + 1}" : "+", IconScale: 0.5f, WillBuy: true);
    }

    // Só não entram as lojas com ela no nível máximo
    protected override bool CanBuy(FoodStore store)
    {
        return !store.IsOwned(_food) || !store.FoodLevels.IsMaxed(_food);
    }

    // Preço da comida, ou do próximo nível dela
    protected override double GetPrice(FoodStore store)
    {
        return store.IsOwned(_food) ? store.FoodLevels.GetNextPrice(_food) : store.GetUnlockPrice(_food);
    }

    // Compra e já começa a vender, ou sobe um nível
    protected override void Buy(FoodStore store)
    {
        if (store.IsOwned(_food))
            store.TryLevelUp(_food);
        else
            store.TryBuy(_food);
    }

    // Quanto a comida rende, sem os bônus, se alguma loja for comprar ela. Senão, quanto o nível aumenta
    protected override string GetEffect(IReadOnlyCollection<FoodStore> targets)
    {
        FoodStore owner = targets.FirstOrDefault(store => store.IsOwned(_food));
        return owner == null || targets.Any(store => !store.IsOwned(_food))
            ? LanguageManager.Translate("Earns {0}", MoneyManager.Format(_food.Price))
            : LanguageManager.Translate("+{0}% value", FoodOffer.GetLevelPercent(owner.Settings));
    }
}
