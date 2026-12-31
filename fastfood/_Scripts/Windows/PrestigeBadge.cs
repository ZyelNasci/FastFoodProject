using Godot;
using System.Linq;

// Bolinha que avisa do prestígio, no botão dele no menu principal e na casinha das barracas. Fica acesa enquanto dá para mudar de universo
public partial class PrestigeBadge : TextureRect
{
    /// <summary>Ligado, também acende quando dá para comprar uma vantagem permanente.</summary>
    [Export] public bool ShowsPerks { get; private set; } = true;

    private PrestigeManager _prestige;
    private ContentCatalog _catalog;

    // Passa a acompanhar o prestígio
    public override void _EnterTree()
    {
        _prestige = GetNode<PrestigeManager>("/root/PrestigeManager");
        _catalog = GetNode<ContentCatalog>("/root/ContentCatalog");
        _prestige.Changed += Refresh;
    }

    // Começa apagada, e acende se já for hora
    public override void _Ready()
    {
        Hide();
        Refresh();
        Callable.From(FollowText).CallDeferred();
    }

    // Deixa de acompanhar o prestígio ao sair da cena
    public override void _ExitTree()
    {
        _prestige.Changed -= Refresh;
    }

    // Volta para o lado do texto ao trocar o idioma
    public override void _Notification(int what)
    {
        if (what == NotificationTranslationChanged && IsNodeReady())
            Callable.From(FollowText).CallDeferred();
    }

    // Acende ou apaga, com um pulinho ao acender
    private void Refresh()
    {
        bool shown = _prestige.CanPrestige || ShowsPerks && _catalog.Perks.Any(_prestige.CanBuy);
        if (shown == Visible) return;

        Visible = shown;
        if (shown)
            Juice.Of(this).PopIn();
    }

    // Fica logo depois do texto do botão. Num botão só com imagem, não sai do lugar
    private void FollowText()
    {
        if (GetParent() is Button button)
            Position = new Vector2(button.GetMinimumSize().X - 1f, Position.Y);
    }
}
