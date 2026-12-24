using Godot;

// Oferta de uma comida: compra, ou troca pela que está à venda
public class FoodOffer : ShopOffer
{
    private readonly FoodStore _store;
    private readonly FoodData _food;

    public override string Title => _food.DisplayName;
    public override Texture2D Icon => _food.Texture;
    public override string Info => MoneyManager.Format(_store.GetSalePrice(_food));
    public override string StatusText => _store.IsEquipped(_food) ? "In use" : _store.IsOwned(_food) ? "Use" : null;
    public override double Price => _food.UnlockPrice;
    public override string PurchaseId => _food.Id;

    // Explica que ela troca de lugar com a que está à venda
    public override InfoText Details => new(LanguageManager.Translate(Title), GetCategoryRule(_food.Category), LanguageManager.Translate("Earns {0} per sale", Info));

    // Guarda a barraca e a comida
    public FoodOffer(FoodStore store, FoodData food)
    {
        _store = store;
        _food = food;
    }

    // Explica que só uma comida de cada categoria fica à venda
    public static string GetCategoryRule(FoodCategory category)
    {
        return LanguageManager.Translate(category switch
        {
            FoodCategory.MainDish => "Each store sells one main dish at a time.",
            FoodCategory.Side => "Each store sells one side at a time.",
            _ => "Each store sells one drink at a time."
        });
    }

    // Só não pode com a que já está à venda, ou sem dinheiro para comprar
    public override bool CanPress(double money)
    {
        return _store.IsOwned(_food) ? !_store.IsEquipped(_food) : money >= Price;
    }

    // Compra, ou passa a vender se já foi comprada
    public override void Press()
    {
        if (_store.IsOwned(_food))
            _store.Equip(_food);
        else
            _store.TryBuy(_food);
    }
}
