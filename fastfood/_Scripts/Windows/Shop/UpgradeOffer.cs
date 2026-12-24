using Godot;

// Oferta do próximo nível de um upgrade
public class UpgradeOffer : ShopOffer
{
    private readonly FoodStore _store;
    private readonly UpgradeData _upgrade;

    public override string Title => _upgrade.DisplayName;
    public override Texture2D Icon => _upgrade.Icon;
    public override string Description => _store.Upgrades.GetLevel(_upgrade) > 0 && _upgrade.LevelDescription != "" ? _upgrade.LevelDescription : _upgrade.Description;
    public override string Info => $"{_store.Upgrades.GetLevel(_upgrade)}/{_upgrade.MaxLevel}";
    public override string StatusText => _store.Upgrades.IsMaxed(_upgrade) ? "Max" : null;
    public override double Price => _store.Upgrades.GetNextPrice(_upgrade);
    public override string PurchaseId => $"{_upgrade.Id} {_store.Upgrades.GetLevel(_upgrade)}";

    // Guarda a barraca e o upgrade
    public UpgradeOffer(FoodStore store, UpgradeData upgrade)
    {
        _store = store;
        _upgrade = upgrade;
    }

    // Só não pode no nível máximo ou sem dinheiro
    public override bool CanPress(double money)
    {
        return !_store.Upgrades.IsMaxed(_upgrade) && money >= Price;
    }

    // Compra o próximo nível
    public override void Press()
    {
        _store.Upgrades.TryBuy(_upgrade);
    }
}
