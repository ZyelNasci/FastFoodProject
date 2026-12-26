using Godot;
using System;
using System.Collections.Generic;
using System.Linq;

// Oferta do próximo nível de um upgrade em todas as lojas
public class BulkUpgradeOffer : BulkOffer
{
    private readonly UpgradeData _upgrade;

    public override string Title => _upgrade.DisplayName;
    public override Texture2D Icon => _upgrade.Icon;
    public override string StatusText => HasPending ? null : "Max";

    // Só vira uma compra nova quando todas as lojas passam do nível atual, para a bolinha não acender a cada loja
    public override string PurchaseId => $"{_upgrade.Id} {Stores.Select(store => store.Upgrades.GetLevel(_upgrade)).DefaultIfEmpty().Min()}";

    // Explica o upgrade no balão e mostra o nível em cada loja
    public override InfoText Details => new(LanguageManager.TranslateInline(Title), LanguageManager.Translate(_upgrade.Details), GetStoreNote: GetLevel);

    // Guarda o upgrade
    public BulkUpgradeOffer(Func<IEnumerable<FoodStore>> getStores, MoneyManager money, UpgradeData upgrade) : base(getStores, money)
    {
        _upgrade = upgrade;
    }

    // Nível de uma loja, como "3/30"
    private StoreNote GetLevel(FoodStore store)
    {
        return new StoreNote(Icon, $"{store.Upgrades.GetLevel(_upgrade)}/{_upgrade.MaxLevel}");
    }

    // Só as lojas que não chegaram no nível máximo
    protected override bool CanBuy(FoodStore store)
    {
        return !store.Upgrades.IsMaxed(_upgrade);
    }

    // Preço do próximo nível da loja
    protected override double GetPrice(FoodStore store)
    {
        return store.Upgrades.GetNextPrice(_upgrade);
    }

    // Compra um nível
    protected override void Buy(FoodStore store)
    {
        store.Upgrades.TryBuy(_upgrade);
    }

    // As de nível menor vêm primeiro, para quem não tem Atendente ganhar um antes
    protected override int GetOrder(FoodStore store)
    {
        return store.Upgrades.GetLevel(_upgrade);
    }

    // Mostra o efeito do primeiro nível se alguma loja for ganhar ele
    protected override string GetEffect(IReadOnlyCollection<FoodStore> targets)
    {
        bool isFirstLevel = targets.Any(store => store.Upgrades.GetLevel(_upgrade) == 0);
        return isFirstLevel || _upgrade.LevelDescription == "" ? _upgrade.Description : _upgrade.LevelDescription;
    }
}
