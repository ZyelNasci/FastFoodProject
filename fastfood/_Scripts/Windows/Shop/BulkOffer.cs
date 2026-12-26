using System;
using System.Collections.Generic;
using System.Linq;

// Base das ofertas do menu principal, que compram a mesma coisa para todas as lojas que têm dinheiro. Cada uma paga a sua parte
public abstract class BulkOffer : ShopOffer
{
    private readonly Func<IEnumerable<FoodStore>> _getStores;

    // Todas as lojas do jogador
    protected IEnumerable<FoodStore> Stores => _getStores();

    // Diz se alguma loja ainda pode comprar
    protected bool HasPending => Stores.Any(CanBuy);

    public override double Price => GetPurchase().Sum(GetPrice);

    // O que a compra faz e em quantas lojas ela entra
    public override string Description
    {
        get
        {
            List<FoodStore> targets = GetPurchase();
            string effect = GetEffect(targets);
            if (targets.Count == 0) return effect;

            string stores = LanguageManager.Translate(targets.Count == 1 ? "For {0} store" : "For {0} stores", targets.Count);
            return $"{LanguageManager.Translate(effect)}\n{stores}";
        }
    }

    // Quantas lojas entram na compra, entre as que ainda podem comprar
    public override string Info => HasPending ? $"{GetPurchase().Count}/{Stores.Count(CanBuy)}" : "";

    // Guarda como achar as lojas
    protected BulkOffer(Func<IEnumerable<FoodStore>> getStores)
    {
        _getStores = getStores;
    }

    // Só não pode se nenhuma loja tem dinheiro, ou sem loja para comprar
    public override bool CanPress()
    {
        return Stores.Any(WillBuy);
    }

    // Compra em cada loja que tem dinheiro
    public override void Press()
    {
        foreach (FoodStore store in GetPurchase())
            Buy(store);
    }

    // Diz se a loja recebe a compra se o botão for apertado agora
    protected bool WillBuy(FoodStore store)
    {
        return CanBuy(store) && GetPrice(store) <= store.Money.Total;
    }

    // Diz se a loja ainda pode comprar
    protected abstract bool CanBuy(FoodStore store);

    // Quanto a loja paga
    protected abstract double GetPrice(FoodStore store);

    // Faz a compra numa loja
    protected abstract void Buy(FoodStore store);

    // Explicação curta, conforme as lojas em que a compra entra
    protected abstract string GetEffect(IReadOnlyCollection<FoodStore> targets);

    // Lojas que têm dinheiro para a compra. Se nenhuma tiver, fica só a que está mais perto, para mostrar o preço dela
    private List<FoodStore> GetPurchase()
    {
        List<FoodStore> purchase = Stores.Where(WillBuy).ToList();
        return purchase.Count > 0 ? purchase : Stores.Where(CanBuy).OrderBy(store => GetPrice(store) - store.Money.Total).Take(1).ToList();
    }
}
