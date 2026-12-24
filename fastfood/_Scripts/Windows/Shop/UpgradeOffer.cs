using Godot;

// Oferta do próximo nível de um upgrade
public class UpgradeOffer : ShopOffer
{
    private readonly UpgradeData _upgrade;

    public override string Title => _upgrade.DisplayName;
    public override Texture2D Icon => _upgrade.Icon;
    public override string Description => _upgrade.Description;
    public override string Info => $"{Store.Upgrades.GetLevel(_upgrade)}/{_upgrade.MaxLevel}";
    public override string StatusText => Store.Upgrades.IsMaxed(_upgrade) ? "Max" : null;
    public override double Price => Store.Upgrades.GetNextPrice(_upgrade);

    // Guarda o upgrade
    public UpgradeOffer(FoodStore store, UpgradeData upgrade) : base(store)
    {
        _upgrade = upgrade;
    }

    // Só não pode no nível máximo ou sem dinheiro
    public override bool CanPress(double money)
    {
        return !Store.Upgrades.IsMaxed(_upgrade) && money >= Price;
    }

    // Compra o próximo nível
    public override void Press()
    {
        Store.Upgrades.TryBuy(_upgrade);
    }
}
