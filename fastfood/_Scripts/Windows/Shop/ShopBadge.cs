using Godot;
using System.Collections.Generic;
using System.Linq;

// Bolinha no botão de uma parte do Shop. Aparece quando o dinheiro dá para uma compra que o jogador ainda não viu,
// e some ao abrir essa parte
public partial class ShopBadge : TextureRect
{
    /// <summary>Parte do Shop que esta bolinha acompanha.</summary>
    [Export] public ShopSection Section { get; private set; }

    // Compras que já davam para fazer com esta parte aberta
    private readonly HashSet<string> _seen = new();
    private FoodStore _store;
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

    // Liga a bolinha à barraca, quando ela já está pronta
    public void Setup(FoodStore store)
    {
        _store = store;
        _store.ShopChanged += Refresh;
        _store.OpenSectionChanged += Refresh;

        // O Shop pode ficar pronto depois da barraca
        Callable.From(Refresh).CallDeferred();
    }

    // Atualiza quando o dinheiro muda
    private void OnMoneyChanged(double total)
    {
        Refresh();
    }

    // Acende se houver uma compra nova. Com esta parte aberta, tudo o que dá para comprar conta como visto
    private void Refresh()
    {
        ShopWindow shop = _store == null ? null : ShopWindow.Find(GetTree());
        if (shop == null) return;

        List<string> purchases = shop.CreateOffers(_store, Section)
            .Where(offer => offer.StatusText == null && offer.CanPress(_money.Total))
            .Select(offer => offer.PurchaseId).ToList();
        if (_store.OpenSection == Section)
            _seen.UnionWith(purchases);

        SetShown(purchases.Any(id => !_seen.Contains(id)));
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
