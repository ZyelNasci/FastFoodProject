using Godot;
using System.Collections.Generic;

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

    // Explica o upgrade e mostra o efeito do nível atual e do próximo
    public override InfoText Details
    {
        get
        {
            int level = _store.Upgrades.GetLevel(_upgrade);
            var values = new List<string>();
            string current = GetEffect(level);
            if (current != "")
                values.Add(LanguageManager.Translate("Now: {0}", current));
            if (level < _upgrade.MaxLevel)
                values.Add(LanguageManager.Translate("Next level: {0}", GetEffect(level + 1)));

            return new InfoText(LanguageManager.TranslateInline(Title), LanguageManager.Translate(_upgrade.Details), string.Join("\n", values));
        }
    }

    // Guarda a barraca e o upgrade
    public UpgradeOffer(FoodStore store, UpgradeData upgrade)
    {
        _store = store;
        _upgrade = upgrade;
    }

    // Só não pode no nível máximo ou sem dinheiro
    public override bool CanPress()
    {
        return !_store.Upgrades.IsMaxed(_upgrade) && _store.Money.Total >= Price;
    }

    // Efeito total de um nível. Quando o primeiro nível liga algo, os outros contam a partir dele
    private string GetEffect(int level)
    {
        bool isSwitch = _upgrade.LevelDescription != "";
        if (isSwitch && level == 0) return "";
        if (isSwitch && level == 1) return LanguageManager.Translate(_upgrade.Description);

        // A gorjeta já tem uma chance e um tamanho sem o upgrade, então mostra o valor final
        float bonus = _upgrade.BonusPerLevel * (isSwitch ? level - 1 : level);
        float? start = _upgrade.Type switch
        {
            UpgradeType.TipChance => _store.Settings.TipChance,
            UpgradeType.TipSize => _store.Settings.TipRate,
            _ => null
        };
        double percent = System.Math.Round(((start ?? 0f) + bonus) * 100.0, 1);
        int decimals = percent % 1.0 == 0.0 ? 0 : 1;
        return $"{(start == null ? "+" : "")}{LanguageManager.FormatNumber(percent, decimals)}%";
    }

    // Compra o próximo nível
    public override void Press()
    {
        _store.Upgrades.TryBuy(_upgrade);
    }
}
