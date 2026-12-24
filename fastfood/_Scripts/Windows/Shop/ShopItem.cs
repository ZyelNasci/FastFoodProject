using Godot;

// Uma linha do Shop: imagem, nome, explicação, informação e o botão de comprar ou usar
public partial class ShopItem : HBoxContainer
{
    private ShopOffer _offer;
    private Node2D _window;
    private TextureRect _icon;
    private Button _button;
    private bool _isReady;

    // Preenche a linha com uma oferta. A janela é onde os efeitos da compra aparecem
    public void Setup(ShopOffer offer, Node2D window)
    {
        _offer = offer;
        _window = window;
        _icon = GetNode<TextureRect>("Icon");
        _icon.Texture = offer.Icon;
        GetNode<Label>("Info/Name").Text = offer.Title;

        _button = GetNode<Button>("Info/Bottom/Button");
        _button.Pressed += OnPressed;
    }

    // Atualiza a explicação, a informação e o botão
    public void Refresh(double money)
    {
        var description = GetNode<Label>("Info/Description");
        description.Text = _offer.Description;
        description.Visible = _offer.Description != "";
        GetNode<Label>("Info/Bottom/Price").Text = _offer.Info;

        bool wasDisabled = _button.Disabled;
        _button.Text = _offer.StatusText ?? MoneyManager.Format(_offer.Price);
        _button.Disabled = !_offer.CanPress(money);

        // Chama a atenção quando o dinheiro passa a dar. Na primeira vez a linha acabou de aparecer
        if (_isReady && wasDisabled && !_button.Disabled)
            Juice.Of(_button).Punch(0.12f);

        _isReady = true;
    }

    // Compra ou usa, e comemora
    private void OnPressed()
    {
        // A compra pode refazer a lista e tirar esta linha, então tudo é lido antes
        bool isPurchase = _offer.StatusText == null;
        Vector2 center = _window.ToLocal(_icon.GetGlobalRect().GetCenter());
        _offer.Press();

        SoundManager.Play(isPurchase ? Sfx.Buy : Sfx.Equip);
        PixelBurst.Play(_window, BurstType.Sparkles, center, isPurchase ? 2f : 1f);
        if (!IsInsideTree()) return;

        Juice.Of(_icon).Punch(0.4f);
        Juice.Of(_icon).Twist(0.3f);
    }
}
