using System;
using System.Collections.Generic;
using System.Linq;

// Base das ofertas do menu principal, que compram a mesma coisa para todas as lojas, ou para quantas o dinheiro der
public abstract class BulkOffer : ShopOffer
{
    private readonly Func<IEnumerable<FoodStore>> _getStores;
    private readonly MoneyManager _money;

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

    // Guarda como achar as lojas e o dinheiro
    protected BulkOffer(Func<IEnumerable<FoodStore>> getStores, MoneyManager money)
    {
        _getStores = getStores;
        _money = money;
    }

    // Só não pode sem dinheiro para nenhuma loja, ou sem loja para comprar
    public override bool CanPress(double money)
    {
        return HasPending && money >= Price;
    }

    // Compra para cada loja que o dinheiro alcança
    public override void Press()
    {
        foreach (FoodStore store in GetPurchase())
            Buy(store);
    }

    // Diz se a loja ainda pode comprar
    protected abstract bool CanBuy(FoodStore store);

    // Quanto a loja paga
    protected abstract double GetPrice(FoodStore store);

    // Faz a compra numa loja
    protected abstract void Buy(FoodStore store);

    // Explicação curta, conforme as lojas em que a compra entra
    protected abstract string GetEffect(IReadOnlyCollection<FoodStore> targets);

    // Prioridade da loja. As de número menor compram primeiro
    protected virtual int GetOrder(FoodStore store)
    {
        return 0;
    }

    // Lojas que o dinheiro alcança. Se não der para nenhuma, fica só a mais barata, para mostrar quanto falta juntar
    private List<FoodStore> GetPurchase()
    {
        List<FoodStore> pending = Stores.Where(CanBuy).OrderBy(GetOrder).ToList();
        var purchase = new List<FoodStore>();
        double left = _money.Total;
        foreach (FoodStore store in pending)
        {
            double price = GetPrice(store);
            if (price > left) continue;

            left -= price;
            purchase.Add(store);
        }

        return purchase.Count > 0 ? purchase : pending.OrderBy(GetPrice).Take(1).ToList();
    }
}
