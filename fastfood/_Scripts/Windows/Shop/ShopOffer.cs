using Godot;

// Base do que aparece numa linha do Shop: o que mostrar e o que o botão faz
public abstract class ShopOffer
{
    public abstract string Title { get; }
    public abstract Texture2D Icon { get; }

    // Explicação embaixo do nome. Vazia, não aparece
    public virtual string Description => "";

    // Texto verde ao lado do botão
    public virtual string Info => "";

    // Texto do botão quando não é um preço, ou nulo para mostrar o preço
    public abstract string StatusText { get; }

    // Quanto custa agora
    public abstract double Price { get; }

    protected FoodStore Store { get; }

    // Guarda a barraca que vai receber a compra
    protected ShopOffer(FoodStore store)
    {
        Store = store;
    }

    // Diz se o botão pode ser apertado com este dinheiro
    public abstract bool CanPress(double money);

    // Compra ou usa
    public abstract void Press();
}
