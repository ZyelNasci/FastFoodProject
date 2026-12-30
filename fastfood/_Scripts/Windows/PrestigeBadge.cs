using Godot;
using System.Linq;

// Bolinha do botão de prestígio no menu principal. Fica acesa enquanto dá para mudar de universo ou comprar uma vantagem
public partial class PrestigeBadge : TextureRect
{
    private PrestigeManager _prestige;
    private ContentCatalog _catalog;

    // Começa apagada e passa a acompanhar o prestígio
    public override void _Ready()
    {
        _prestige = GetNode<PrestigeManager>("/root/PrestigeManager");
        _catalog = GetNode<ContentCatalog>("/root/ContentCatalog");
        _prestige.Changed += Refresh;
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
        bool shown = _prestige.CanPrestige || _catalog.Perks.Any(perk => !_prestige.IsMaxed(perk) && _prestige.Stars >= _prestige.GetNextCost(perk));
        if (shown == Visible) return;

        Visible = shown;
        if (shown)
            Juice.Of(this).PopIn();
    }

    // Fica logo depois do texto do botão
    private void FollowText()
    {
        Position = new Vector2(GetParent<Button>().GetMinimumSize().X - 1f, Position.Y);
    }
}
