using Godot;

// Uma linha do Shop: imagem, nome, explicação, informação e o botão de comprar ou usar
public partial class ShopItem : HBoxContainer
{
    private ShopOffer _offer;

    // Preenche a linha com uma oferta
    public void Setup(ShopOffer offer)
    {
        _offer = offer;
        GetNode<TextureRect>("Icon").Texture = offer.Icon;
        GetNode<Label>("Info/Name").Text = offer.Title;

        var description = GetNode<Label>("Info/Description");
        description.Text = offer.Description;
        description.Visible = offer.Description != "";

        GetNode<Button>("Info/Bottom/Button").Pressed += offer.Press;
    }

    // Atualiza a informação e o botão
    public void Refresh(double money)
    {
        GetNode<Label>("Info/Bottom/Price").Text = _offer.Info;

        var button = GetNode<Button>("Info/Bottom/Button");
        button.Text = _offer.StatusText ?? MoneyManager.Format(_offer.Price);
        button.Disabled = !_offer.CanPress(money);
    }
}
