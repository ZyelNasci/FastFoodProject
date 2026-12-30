using Godot;
using System;
using System.Collections.Generic;
using System.Linq;

// Autoload. Guarda em qual universo o jogador está, as estrelas e as vantagens permanentes, que são o que o prestígio não zera
public partial class PrestigeManager : Node
{
    // Seção do save que continua depois de um prestígio
    public const string Section = "prestige";

    private const string CountKey = "count";
    private const string StarsKey = "stars";
    private const string PerksKey = "perks";
    private const string EarnedKey = "run_royalties";

    // Avisa que as estrelas ou o que falta para a meta mudaram
    public event Action Changed;

    // Avisa que uma vantagem subiu de nível
    public event Action<PerkData> PerkBought;

    // Quantas vezes o jogador já fez prestígio
    public int Count { get; private set; }

    // Estrelas para gastar
    public int Stars { get; private set; }

    // Royalties ganhos neste universo, até os que já foram gastos
    public double Earned { get; private set; }

    // Universo de agora e o próximo, que é nulo no último
    public UniverseData Current => _settings.Universes[Mathf.Min(Count, _settings.Universes.Length - 1)];
    public UniverseData Next => Count + 1 < _settings.Universes.Length ? _settings.Universes[Count + 1] : null;

    // Quantos Royalties é preciso ganhar neste universo para o próximo prestígio
    public double Goal => _settings.FirstGoal * Math.Pow(_settings.GoalMultiplier, Count);

    // Diz se já dá para ir para o próximo universo
    public bool CanPrestige => Next != null && Earned >= Goal;

    // Quanto os prestígios já feitos somam na parte dos Royalties, e quanto o próximo soma
    public double RoyaltyBonus => _settings.RoyaltyRatePerPrestige * Count;
    public double NextRoyaltyBonus => _settings.RoyaltyRatePerPrestige;

    // Estrelas que o prestígio dá agora. Passar da meta dá mais, só que cada vez menos
    public int StarReward => Mathf.FloorToInt((_settings.FirstStars + _settings.ExtraStarsPerPrestige * Count) * Math.Sqrt(Math.Max(Earned / Goal, 1.0)));

    private readonly Dictionary<string, int> _perks = new();
    private PrestigeSettings _settings;
    private SaveManager _save;
    private bool _hasArrived;

    // Lê o save e passa a participar dele
    public override void _Ready()
    {
        _settings = GD.Load<PrestigeSettings>("res://_Data/Settings/PrestigeSettings.tres");
        _save = GetNode<SaveManager>("/root/SaveManager");
        Load(_save.Data);
        _save.Saving += WriteSave;
        _save.ProgressReset += Clear;
    }

    // Conta os Royalties que entraram, para a meta
    public void AddEarned(double royalties)
    {
        Earned += royalties;
        Changed?.Invoke();
    }

    // Vai para o próximo universo: ganha as estrelas e recomeça tudo, menos as vantagens permanentes. Não faz nada antes da meta
    public void TryPrestige()
    {
        if (!CanPrestige) return;

        Stars += StarReward;
        Count++;
        Earned = 0;
        _hasArrived = true;
        _save.StartNewRun();
    }

    // Diz, uma vez só, se o jogador acabou de chegar neste universo
    public bool ConsumeArrival()
    {
        bool hasArrived = _hasArrived;
        _hasArrived = false;
        return hasArrived;
    }

    // Nível atual de uma vantagem
    public int GetLevel(PerkData perk)
    {
        return Mathf.Min(_perks.GetValueOrDefault(perk.Id), perk.Costs.Length);
    }

    // Diz se a vantagem já está no nível máximo
    public bool IsMaxed(PerkData perk)
    {
        return GetLevel(perk) >= perk.Costs.Length;
    }

    // Preço do próximo nível, em estrelas. No nível máximo é 0
    public int GetNextCost(PerkData perk)
    {
        return IsMaxed(perk) ? 0 : perk.Costs[GetLevel(perk)];
    }

    // Soma o bônus de todas as vantagens de um tipo
    public float GetBonus(PerkType type)
    {
        return GetNode<ContentCatalog>("/root/ContentCatalog").Perks.Where(perk => perk.Type == type).Sum(perk => perk.BonusPerLevel * GetLevel(perk));
    }

    // Compra o próximo nível. Não faz nada sem estrelas ou no nível máximo
    public void TryBuy(PerkData perk)
    {
        int cost = GetNextCost(perk);
        if (IsMaxed(perk) || Stars < cost) return;

        Stars -= cost;
        _perks[perk.Id] = GetLevel(perk) + 1;
        _save.RequestSave();
        PerkBought?.Invoke(perk);
        Changed?.Invoke();
    }

    // Escreve uma quantia de estrelas, com o símbolo delas
    public static string FormatStars(int stars)
    {
        return "★ " + LanguageManager.FormatNumber(stars);
    }

    // Lê tudo. Num save de antes do prestígio, a meta começa com a parte dos Royalties no que as barracas já faturaram
    private void Load(ConfigFile data)
    {
        Count = Mathf.Max(data.GetValue(Section, CountKey, 0).AsInt32(), 0);
        Stars = Mathf.Max(data.GetValue(Section, StarsKey, 0).AsInt32(), 0);
        foreach (var (id, level) in data.GetValue(Section, PerksKey, new Godot.Collections.Dictionary()).AsGodotDictionary())
            _perks[id.AsString()] = Mathf.Max(level.AsInt32(), 0);

        Earned = data.HasSectionKey(Section, EarnedKey)
            ? data.GetValue(Section, EarnedKey).AsDouble()
            : StoreStats.SumEarned(data) * GD.Load<ExpansionSettings>("res://_Data/Settings/ExpansionSettings.tres").RoyaltyRate;
    }

    // Escreve tudo no save
    private void WriteSave(ConfigFile data)
    {
        var perks = new Godot.Collections.Dictionary();
        foreach (var (id, level) in _perks)
            perks[id] = level;

        data.SetValue(Section, CountKey, Count);
        data.SetValue(Section, StarsKey, Stars);
        data.SetValue(Section, PerksKey, perks);
        data.SetValue(Section, EarnedKey, Earned);
    }

    // Volta ao primeiro universo, sem nada, quando o jogador apaga o progresso
    private void Clear()
    {
        Count = 0;
        Stars = 0;
        Earned = 0;
        _perks.Clear();
    }
}
