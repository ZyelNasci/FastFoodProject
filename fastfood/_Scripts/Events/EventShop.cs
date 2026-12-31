using Godot;
using System;
using System.Collections.Generic;

// Loja de eventos: o preço de cada um, quantas vezes foi comprado e quanto falta para poder comprar de novo
public class EventShop
{
    private const string Section = "event_shop";
    private const string CountsKey = "counts";
    private const string CooldownsKey = "cooldowns";

    private readonly Dictionary<string, int> _counts = new();
    private readonly Dictionary<string, double> _cooldowns = new();
    private readonly Wallet _royalties;
    private readonly PrestigeManager _prestige;

    // Guarda de onde sai o dinheiro e de onde vem o desconto
    public EventShop(Wallet royalties, PrestigeManager prestige)
    {
        _royalties = royalties;
        _prestige = prestige;
    }

    // Preço da próxima compra, em Royalties, já com o desconto da vantagem permanente
    public double GetPrice(GameEventData gameEvent)
    {
        double price = gameEvent.BasePrice * Math.Pow(gameEvent.PriceMultiplier, _counts.GetValueOrDefault(gameEvent.Id));
        return Math.Round(price * (1.0 - _prestige.GetBonus(PerkType.EventDiscount)));
    }

    // Espera entre uma compra e outra, em segundos, já com a vantagem permanente
    public double GetFullCooldown(GameEventData gameEvent)
    {
        return gameEvent.Cooldown * (1.0 - _prestige.GetBonus(PerkType.EventCooldown));
    }

    // Quanto falta para poder comprar de novo, em segundos
    public double GetCooldown(GameEventData gameEvent)
    {
        return _cooldowns.GetValueOrDefault(gameEvent.Id);
    }

    // Diz se dá para comprar agora
    public bool CanBuy(GameEventData gameEvent)
    {
        return GetCooldown(gameEvent) <= 0.0 && _royalties.Total >= GetPrice(gameEvent);
    }

    // Paga e começa a espera. Devolve falso se ainda está na espera ou se o dinheiro não dá
    public bool TryBuy(GameEventData gameEvent)
    {
        if (GetCooldown(gameEvent) > 0.0 || !_royalties.TrySpend(GetPrice(gameEvent))) return false;

        _counts[gameEvent.Id] = _counts.GetValueOrDefault(gameEvent.Id) + 1;
        _cooldowns[gameEvent.Id] = GetFullCooldown(gameEvent);
        return true;
    }

    // Conta o tempo das esperas
    public void Advance(double delta)
    {
        foreach (string id in _cooldowns.Keys)
            _cooldowns[id] = Math.Max(_cooldowns[id] - delta, 0.0);
    }

    // Lê as compras e as esperas do save, para fechar o jogo não acabar com elas
    public void Load(ConfigFile data)
    {
        foreach (var (id, count) in data.GetValue(Section, CountsKey, new Godot.Collections.Dictionary()).AsGodotDictionary())
            _counts[id.AsString()] = Mathf.Max(count.AsInt32(), 0);

        foreach (var (id, cooldown) in data.GetValue(Section, CooldownsKey, new Godot.Collections.Dictionary()).AsGodotDictionary())
            _cooldowns[id.AsString()] = cooldown.AsDouble();
    }

    // Escreve as compras e as esperas no save
    public void Save(ConfigFile data)
    {
        var counts = new Godot.Collections.Dictionary();
        foreach (var (id, count) in _counts)
            counts[id] = count;

        var cooldowns = new Godot.Collections.Dictionary();
        foreach (var (id, cooldown) in _cooldowns)
            cooldowns[id] = cooldown;

        data.SetValue(Section, CountsKey, counts);
        data.SetValue(Section, CooldownsKey, cooldowns);
    }
}
