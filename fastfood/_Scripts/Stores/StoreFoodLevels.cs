using Godot;
using System;
using System.Collections.Generic;
using System.Linq;

// Níveis das comidas de uma barraca. Cada nível aumenta o valor da comida, e cada comida tem o seu
public class StoreFoodLevels
{
    private const string SaveKey = "food_levels";

    // Avisa que uma comida subiu de nível
    public event Action Changed;

    // Nível da comida mais alta desta barraca
    public int HighestLevel => _levels.Values.DefaultIfEmpty().Max();

    private readonly Dictionary<FoodData, int> _levels = new();
    private readonly Wallet _money;
    private readonly StoreSettings _settings;

    // Guarda de onde sai o dinheiro e os ajustes de preço e de bônus
    public StoreFoodLevels(Wallet money, StoreSettings settings)
    {
        _money = money;
        _settings = settings;
    }

    // Nível atual de uma comida
    public int GetLevel(FoodData food)
    {
        return _levels.GetValueOrDefault(food);
    }

    // Diz se a comida já está no nível máximo
    public bool IsMaxed(FoodData food)
    {
        return GetLevel(food) >= _settings.MaxFoodLevel;
    }

    // Preço do próximo nível
    public double GetNextPrice(FoodData food)
    {
        return Math.Round(food.Price * _settings.FoodLevelPriceRate * Math.Pow(_settings.FoodLevelPriceMultiplier, GetLevel(food)));
    }

    // Quanto o nível aumenta o valor da comida: 0,1 é 10%
    public double GetBonus(FoodData food)
    {
        return _settings.FoodLevelBonus * GetLevel(food);
    }

    // Compra o próximo nível. Não faz nada sem dinheiro ou no nível máximo
    public void TryBuy(FoodData food)
    {
        if (IsMaxed(food) || !_money.TrySpend(GetNextPrice(food))) return;

        _levels[food] = GetLevel(food) + 1;
        Changed?.Invoke();
    }

    // Lê os níveis do save
    public void Load(ConfigFile data, string section, IEnumerable<FoodData> foods)
    {
        var saved = data.GetValue(section, SaveKey, new Godot.Collections.Dictionary()).AsGodotDictionary();
        foreach (FoodData food in foods)
        {
            if (saved.TryGetValue(food.Id, out Variant level))
                _levels[food] = Mathf.Clamp(level.AsInt32(), 0, _settings.MaxFoodLevel);
        }
    }

    // Escreve os níveis no save
    public void Save(ConfigFile data, string section)
    {
        var levels = new Godot.Collections.Dictionary();
        foreach (var (food, level) in _levels)
            levels[food.Id] = level;

        data.SetValue(section, SaveKey, levels);
    }
}
