using Godot;

// Uma linha do Shop: imagem, nome, explicação, informação e o botão de comprar ou usar. Algumas têm um segundo botão, só de usar
public partial class ShopItem : VBoxContainer
{
    private ShopOffer _offer;
    private Node2D _window;
    private TextureRect _icon;
    private Button _button;
    private Button _selectButton;
    private bool _isReady;

    // Preenche a linha com uma oferta. A janela é onde os efeitos da compra aparecem
    public void Setup(ShopOffer offer, Node2D window)
    {
        _offer = offer;
        _window = window;
        _icon = GetNode<TextureRect>("Top/Icon");
        _icon.Texture = offer.Icon;
        var name = GetNode<Label>("Top/Info/Name");
        name.Text = offer.Title;

        _button = GetNode<Button>("Bottom/Button");
        _button.Pressed += OnPressed;
        _selectButton = GetNode<Button>("Top/Info/Select/Button");
        _selectButton.Pressed += OnSelected;
        InfoBalloon.Attach(this, () => _offer.Details, _icon, name);
        InfoBalloon.SetBuyButton(this, _button);
    }

    // Atualiza a explicação, a informação e o botão
    public void Refresh()
    {
        var description = GetNode<Label>("Top/Info/Description");
        description.Text = _offer.Description;
        description.Visible = _offer.Description != "";
        GetNode<Label>("Bottom/Price").Text = _offer.Info;

        bool wasDisabled = _button.Disabled;
        // A compra tem um botão que chama a atenção. Os outros estados são mais discretos
        _button.ThemeTypeVariation = _offer.StatusText == null ? "BuyButton" : "UseButton";
        string gain = _offer.Gain == "" ? "" : _offer.Gain + "  ";
        _button.Text = _offer.StatusText ?? gain + MoneyManager.FormatPrice(_offer.Price);
        _button.Disabled = !_offer.CanPress();

        GetNode<Control>("Top/Info/Select").Visible = _offer.SelectText != null;
        GetNode<Label>("Top/Info/Select/Info").Text = _offer.SelectInfo;
        _selectButton.Text = _offer.SelectText ?? "";
        _selectButton.Disabled = !_offer.CanSelect;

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
        Celebrate(_offer.Press, isPurchase);
    }

    // Passa a usar, e comemora
    private void OnSelected()
    {
        Celebrate(_offer.Select, false);
    }

    // Faz a ação, com som e brilho. A compra brilha mais
    private void Celebrate(System.Action action, bool isPurchase)
    {
        Vector2 center = _window.ToLocal(_icon.GetGlobalRect().GetCenter());
        action();

        SoundManager.Play(isPurchase ? Sfx.Buy : Sfx.Equip);
        PixelBurst.Play(_window, BurstType.Sparkles, center, isPurchase ? 2f : 1f);
        if (!IsInsideTree()) return;

        Juice.Of(_icon).Punch(0.4f);
        Juice.Of(_icon).Twist(0.3f);
    }
}
