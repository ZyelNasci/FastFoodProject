using Godot;
using System.Collections.Generic;

// Bolinha dos botões do menu principal, com as compras para todas as lojas
public partial class BulkBadge : OfferBadge
{
    protected override bool IsSectionOpen => _window.OpenSection == Section;

    private BulkShopWindow _window;

    // Espera a janela de compras ficar pronta
    public override void _Ready()
    {
        base._Ready();
        Callable.From(Connect).CallDeferred();
    }

    // Volta para o lado do texto ao trocar o idioma
    public override void _Notification(int what)
    {
        if (what == NotificationTranslationChanged && IsNodeReady())
            Callable.From(FollowText).CallDeferred();
    }

    // Fica logo depois do texto do botão
    private void FollowText()
    {
        Position = new Vector2(GetParent<Button>().GetMinimumSize().X - 1f, Position.Y);
    }

    // Ofertas desta parte para todas as lojas
    protected override IEnumerable<ShopOffer> GetOffers()
    {
        return _window?.CreateOffers(Section);
    }

    // Passa a acompanhar a janela de compras
    private void Connect()
    {
        FollowText();
        _window = BulkShopWindow.Find(GetTree());
        _window.Changed += Refresh;
        Refresh();
    }
}
