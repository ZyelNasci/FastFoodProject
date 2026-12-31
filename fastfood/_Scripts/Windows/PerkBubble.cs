using Godot;

// Uma bolha da árvore do prestígio: a imagem da vantagem, o nome e o preço. O desenho muda se ela está fechada, aberta ou comprada
public partial class PerkBubble : PixelButton
{
    private static readonly Color LockedColor = new(0.62f, 0.57f, 0.82f);
    private static readonly Color PoorColor = new(1f, 0.55f, 0.5f);
    private static readonly Color PriceColor = new(1f, 0.85f, 0.2f);

    /// <summary>Bolha de uma vantagem fechada.</summary>
    [Export] public Texture2D LockedTexture { get; private set; }

    /// <summary>Bolha de uma vantagem aberta, que dá para comprar.</summary>
    [Export] public Texture2D OpenTexture { get; private set; }

    /// <summary>Bolha de uma vantagem comprada.</summary>
    [Export] public Texture2D OwnedTexture { get; private set; }

    // Desligada, a bolha não some: o desenho dela já mostra se está fechada ou comprada
    protected override Color DisabledColor => Colors.White;

    // Vantagem que ela mostra
    public PerkData Perk { get; private set; }

    private PrestigeManager _prestige;
    private TextureRect _icon;
    private Label _name;
    private Label _price;

    // Recebe a vantagem e vai para o lugar dela na árvore. O view é a área que arrasta a árvore
    public void Setup(PrestigeManager prestige, PerkData perk, PanView view)
    {
        _prestige = prestige;
        Perk = perk;
        _icon = GetNode<TextureRect>("Icon");
        _name = GetNode<Label>("Name");
        _price = GetNode<Label>("Price");
        _icon.Texture = perk.Icon;
        _name.Text = perk.DisplayName;
        Position = perk.Position - (Size / 2f).Floor();
        Pressed += () =>
        {
            // Quem arrasta a árvore pegando na bolha não está comprando
            if (!view.WasDragged)
                _prestige.TryBuy(Perk);
        };
        InfoBalloon.Attach(this, GetInfo);
        Refresh();
    }

    // Só a parte redonda recebe o mouse
    public override bool _HasPoint(Vector2 point)
    {
        return point.DistanceTo(Size / 2f) <= Size.X / 2f && base._HasPoint(point);
    }

    // Diz se um ponto da árvore cai em cima do nome ou do preço, para as linhas não riscarem os textos
    public bool IsOverText(Vector2 point)
    {
        return IsOverLabel(_name, point) || (_price.Visible && IsOverLabel(_price, point));
    }

    // Diz se um ponto da árvore cai em cima das letras de um texto, que ficam no meio dele
    private bool IsOverLabel(Label label, Vector2 point)
    {
        float width = label.GetMinimumSize().X;
        var area = new Rect2(Position + label.Position + new Vector2((label.Size.X - width) / 2f, 0f), new Vector2(width, label.Size.Y));
        return area.Grow(1f).HasPoint(point);
    }

    // Mostra o estado atual
    public void Refresh()
    {
        bool isOwned = _prestige.IsOwned(Perk);
        bool isOpen = _prestige.IsOpen(Perk);
        TextureNormal = isOwned ? OwnedTexture : isOpen ? OpenTexture : LockedTexture;
        _icon.SelfModulate = isOwned || isOpen ? Colors.White : LockedColor;
        _name.SelfModulate = isOwned || isOpen ? Colors.White : LockedColor;
        _price.Visible = !isOwned && isOpen;
        _price.Text = PrestigeManager.FormatStars(Perk.Cost);
        _price.SelfModulate = _prestige.CanBuy(Perk) ? PriceColor : PoorColor;

        // Desligada, treme com o clique. A comprada só não faz nada
        SetEnabled(_prestige.CanBuy(Perk));
    }

    // Mostra que ela acabou de ser comprada
    public void Celebrate()
    {
        SoundManager.Play(Sfx.Buy);
        SoundManager.Play(Sfx.Fanfare, 1.4f, -8f);
        Juice.Of(this).Punch(0.35f);
        Juice.Of(this).Flash();
        PixelBurst.Play(GetParent(), BurstType.Confetti, Perk.Position);
        PixelBurst.Play(GetParent(), BurstType.Sparkles, Perk.Position, 2f);
    }

    // Explica a vantagem, com o preço ou o que falta para abrir ela
    private InfoText GetInfo()
    {
        string price = PrestigeManager.FormatStars(Perk.Cost);
        string state = _prestige.IsOwned(Perk) ? LanguageManager.Translate("Kept in every universe")
            : _prestige.IsOpen(Perk) ? price
            : price + "\n" + LanguageManager.Translate("Buy {0} first", LanguageManager.Translate(Perk.Parents[0].DisplayName));
        return new InfoText(LanguageManager.Translate(Perk.DisplayName), LanguageManager.Translate(Perk.Details), state);
    }
}
