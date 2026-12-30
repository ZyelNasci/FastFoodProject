using Godot;

// Oferta do próximo nível de uma vantagem permanente, paga com estrelas
public class PerkOffer : ShopOffer
{
    private readonly PrestigeManager _prestige;
    private readonly PerkData _perk;

    public override string Title => _perk.DisplayName;
    public override Texture2D Icon => _perk.Icon;
    public override string Description => _perk.Description;
    public override string Info => $"{_prestige.GetLevel(_perk)}/{_perk.Costs.Length}";
    public override string StatusText => _prestige.IsMaxed(_perk) ? "Max" : null;
    public override double Price => _prestige.GetNextCost(_perk);
    public override string PriceText => PrestigeManager.FormatStars(_prestige.GetNextCost(_perk));
    public override string PurchaseId => $"{_perk.Id} {_prestige.GetLevel(_perk)}";

    // Explica a vantagem e lembra que ela não zera
    public override InfoText Details => new(LanguageManager.TranslateInline(Title), LanguageManager.Translate(_perk.Details),
        LanguageManager.Translate("Kept in every universe"));

    // Guarda a vantagem
    public PerkOffer(PrestigeManager prestige, PerkData perk)
    {
        _prestige = prestige;
        _perk = perk;
    }

    // Só não pode no nível máximo ou sem estrelas
    public override bool CanPress()
    {
        return !_prestige.IsMaxed(_perk) && _prestige.Stars >= _prestige.GetNextCost(_perk);
    }

    // Compra o próximo nível
    public override void Press()
    {
        _prestige.TryBuy(_perk);
    }
}
