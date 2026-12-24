using Godot;
using System.Collections.Generic;
using System.Linq;

// Base das bolinhas dos botões de compra. Aparece quando o dinheiro dá para uma compra que o jogador ainda não viu,
// e some ao abrir a janela dela
public abstract partial class OfferBadge : TextureRect
{
    /// <summary>Parte das compras que esta bolinha acompanha.</summary>
    [Export] public ShopSection Section { get; private set; }

    // Diz se a parte que ela acompanha está aberta
    protected abstract bool IsSectionOpen { get; }

    // Compras que já davam para fazer com esta parte aberta
    private readonly HashSet<string> _seen = new();
    private MoneyManager _money;

    // Começa apagada
    public override void _Ready()
    {
        Hide();
    }

    // Passa a acompanhar o dinheiro
    public override void _EnterTree()
    {
        _money = GetNode<MoneyManager>("/root/MoneyManager");
        _money.TotalChanged += OnMoneyChanged;
    }

    // Deixa de acompanhar o dinheiro
    public override void _ExitTree()
    {
        _money.TotalChanged -= OnMoneyChanged;
    }

    // Ofertas da parte que ela acompanha, ou nulo se as janelas ainda não estão prontas
    protected abstract IEnumerable<ShopOffer> GetOffers();

    // Acende se houver uma compra nova. Com a parte aberta, tudo o que dá para comprar conta como visto
    protected void Refresh()
    {
        IEnumerable<ShopOffer> offers = GetOffers();
        if (offers == null) return;

        List<string> purchases = offers.Where(offer => offer.StatusText == null && offer.CanPress(_money.Total))
            .Select(offer => offer.PurchaseId).ToList();
        if (IsSectionOpen)
            _seen.UnionWith(purchases);

        SetShown(purchases.Any(id => !_seen.Contains(id)));
    }

    // Atualiza quando o dinheiro muda
    private void OnMoneyChanged(double total)
    {
        Refresh();
    }

    // Mostra com um pulinho, ou esconde
    private void SetShown(bool shown)
    {
        if (shown == Visible) return;

        Visible = shown;
        if (shown)
            Juice.Of(this).PopIn();
    }
}
