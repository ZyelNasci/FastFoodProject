using Godot;
using System;
using System.Collections.Generic;
using System.Linq;

// Níveis dos upgrades de uma barraca
public class StoreUpgrades
{
    private const string SaveKey = "upgrades";

    // Avisa que um upgrade subiu de nível
    public event Action Changed;

    // Nível do upgrade mais alto desta barraca
    public int HighestLevel => _levels.Values.DefaultIfEmpty().Max();

    private readonly Dictionary<UpgradeData, int> _levels = new();
    private readonly Wallet _money;

    // Guarda de onde sai o dinheiro
    public StoreUpgrades(Wallet money)
    {
        _money = money;
    }

    // Nível atual de um upgrade
    public int GetLevel(UpgradeData upgrade)
    {
        return _levels.GetValueOrDefault(upgrade);
    }

    // Diz se o upgrade já está no nível máximo
    public bool IsMaxed(UpgradeData upgrade)
    {
        return GetLevel(upgrade) >= upgrade.MaxLevel;
    }

    // Preço do próximo nível
    public double GetNextPrice(UpgradeData upgrade)
    {
        int level = GetLevel(upgrade);
        if (upgrade.SecondLevelPrice > 0 && level > 0)
            return Math.Round(upgrade.SecondLevelPrice * Math.Pow(upgrade.PriceMultiplier, level - 1));

        return Math.Round(upgrade.BasePrice * Math.Pow(upgrade.PriceMultiplier, level));
    }

    // Soma o bônus de todos os upgrades de um tipo
    public float GetBonus(UpgradeType type)
    {
        return _levels.Where(pair => pair.Key.Type == type).Sum(pair => pair.Key.BonusPerLevel * pair.Value);
    }

    // Soma o bônus sem contar o primeiro nível de cada upgrade, para os que ligam algo no primeiro e melhoram nos outros
    public float GetBonusAfterFirst(UpgradeType type)
    {
        return _levels.Where(pair => pair.Key.Type == type && pair.Value > 0).Sum(pair => pair.Key.BonusPerLevel * (pair.Value - 1));
    }

    // Compra o próximo nível. Não faz nada sem dinheiro ou no nível máximo
    public void TryBuy(UpgradeData upgrade)
    {
        if (IsMaxed(upgrade) || !_money.TrySpend(GetNextPrice(upgrade))) return;

        _levels[upgrade] = GetLevel(upgrade) + 1;
        Changed?.Invoke();
    }

    // Dá de graça o primeiro nível dos upgrades de um tipo, se a barraca ainda não tem
    public void Grant(IEnumerable<UpgradeData> upgrades, UpgradeType type)
    {
        List<UpgradeData> missing = upgrades.Where(upgrade => upgrade.Type == type && GetLevel(upgrade) == 0).ToList();
        if (missing.Count == 0) return;

        foreach (UpgradeData upgrade in missing)
            _levels[upgrade] = 1;

        Changed?.Invoke();
    }

    // Lê os níveis do save
    public void Load(ConfigFile data, string section, IEnumerable<UpgradeData> upgrades)
    {
        var saved = data.GetValue(section, SaveKey, new Godot.Collections.Dictionary()).AsGodotDictionary();
        foreach (UpgradeData upgrade in upgrades)
        {
            if (saved.TryGetValue(upgrade.Id, out Variant level))
                _levels[upgrade] = Mathf.Clamp(level.AsInt32(), 0, upgrade.MaxLevel);
        }
    }

    // Escreve os níveis no save
    public void Save(ConfigFile data, string section)
    {
        var levels = new Godot.Collections.Dictionary();
        foreach (var (upgrade, level) in _levels)
            levels[upgrade.Id] = level;

        data.SetValue(section, SaveKey, levels);
    }
}
