using Godot;

// Base do que aparece numa linha do Shop: o que mostrar e o que o botão faz
public abstract class ShopOffer
{
    public abstract string Title { get; }
    public abstract Texture2D Icon { get; }

    // Explicação embaixo do nome. Vazia, não aparece
    public virtual string Description => "";

    // Textos do balão que aparece com o mouse em cima. Nulo não mostra balão
    public virtual InfoText Details => null;

    // Texto verde ao lado do botão
    public virtual string Info => "";

    // Texto do botão quando não é um preço, ou nulo para mostrar o preço
    public abstract string StatusText { get; }

    // Quanto custa agora
    public abstract double Price { get; }

    // Como o preço aparece no botão
    public virtual string PriceText => MoneyManager.FormatPrice(Price);

    // O que a compra melhora, como "+5%", mostrado no botão antes do preço. Vazio quando não é uma melhoria
    public virtual string Gain => "";

    // Identifica esta compra, para saber se o jogador já viu ela
    public virtual string PurchaseId => Title;

    // Diz se poder fazer esta compra acende a bolinha
    public virtual bool IsNews => true;

    // Texto do segundo botão, que escolhe o que já foi comprado, ou nulo se não há um
    public virtual string SelectText => null;

    // Texto verde ao lado do segundo botão
    public virtual string SelectInfo => "";

    // Diz se o segundo botão pode ser apertado agora
    public virtual bool CanSelect => false;

    // Diz se o botão pode ser apertado agora
    public abstract bool CanPress();

    // Compra ou usa
    public abstract void Press();

    // O que o segundo botão faz
    public virtual void Select()
    {
    }
}
