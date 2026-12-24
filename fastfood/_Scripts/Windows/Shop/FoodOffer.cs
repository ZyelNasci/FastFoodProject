using Godot;

// Oferta de uma comida: compra, ou troca pela que está à venda
public class FoodOffer : ShopOffer
{
    private readonly FoodData _food;

    public override string Title => _food.DisplayName;
    public override Texture2D Icon => _food.Texture;
    public override string Info => "+" + Store.GetSalePrice(_food);
    public override string StatusText => Store.IsEquipped(_food) ? "In use" : Store.IsOwned(_food) ? "Use" : null;
    public override double Price => _food.UnlockPrice;

    // Guarda a comida
    public FoodOffer(FoodStore store, FoodData food) : base(store)
    {
        _food = food;
    }

    // Só não pode com a que já está à venda, ou sem dinheiro para comprar
    public override bool CanPress(double money)
    {
        return Store.IsOwned(_food) ? !Store.IsEquipped(_food) : money >= Price;
    }

    // Compra, ou passa a vender se já foi comprada
    public override void Press()
    {
        if (Store.IsOwned(_food))
            Store.Equip(_food);
        else
            Store.TryBuy(_food);
    }
}
