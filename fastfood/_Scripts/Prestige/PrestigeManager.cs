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
    private const string OldStarsKey = "stars";
    private const string PerksKey = "unlocked_perks";
    private const string OldPerksKey = "perks";
    private const string EarnedKey = "run_royalties";

    // Avisa que as estrelas ou o que falta para a meta mudaram
    public event Action Changed;

    // Vantagens de quando elas tinham níveis, e a bolha que cada nível virou
    private static readonly Dictionary<string, string[]> OldPerks = new()
    {
        ["BetterBusiness"] = new[] { "Sales1", "Sales2", "Sales3", "Sales4" },
        ["TrainedStaff"] = new[] { "Staff" },
        ["BranchStore"] = new[] { "Branch1", "Branch2" },
        ["PartyPlanner"] = new[] { "Events1", "Events2" }
    };

    // Avisa que uma vantagem foi comprada
    public event Action<PerkData> PerkBought;

    // Quantas vezes o jogador já fez prestígio
    public int Count { get; private set; }

    // Estrelas para gastar: as de todos os prestígios já feitos, menos o preço das vantagens compradas. Nunca é guardado no save, para a conta
    // fechar no último prestígio mesmo se os preços mudarem
    public int Stars => Mathf.Max(GetStarsUpTo(Count) - Perks.Where(IsOwned).Sum(perk => perk.Cost), 0);

    // Royalties ganhos neste universo, até os que já foram gastos
    public double Earned { get; private set; }

    // Quantas vantagens permanentes o jogador tem
    public int PerkCount => _perks.Count;

    // Universo de agora e o próximo, que é nulo no último
    public UniverseData Current => _settings.Universes[Mathf.Min(Count, _settings.Universes.Length - 1)];
    public UniverseData Next => Count + 1 < _settings.Universes.Length ? _settings.Universes[Count + 1] : null;

    // Diz se a animação do portal está acontecendo. Enquanto isso, o jogador não mexe em nada
    public bool IsTraveling { get; set; }

    // Quantos Royalties é preciso ganhar neste universo para o próximo prestígio
    public double Goal => _settings.Goals[Mathf.Min(Count, _settings.Goals.Length - 1)];

    // Diz se já dá para ir para o próximo universo
    public bool CanPrestige => Next != null && Earned >= Goal;

    // Quanto os prestígios já feitos somam na parte dos Royalties, e quanto o próximo soma
    public double RoyaltyBonus => _settings.RoyaltyRatePerPrestige * Count;
    public double NextRoyaltyBonus => _settings.RoyaltyRatePerPrestige;

    // Estrelas que o próximo prestígio dá
    public int StarReward => Next == null ? 0 : GetStarsUpTo(Count + 1) - GetStarsUpTo(Count);

    // Todas as vantagens da árvore
    private IReadOnlyList<PerkData> Perks => GetNode<ContentCatalog>("/root/ContentCatalog").Perks;

    private readonly HashSet<string> _perks = new();

    // Bônus já somados de cada tipo, porque são lidos a cada quadro. Fica vazio quando uma vantagem muda
    private readonly Dictionary<PerkType, float> _bonuses = new();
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

    // Soma das estrelas dos primeiros prestígios. A de todos é exatamente o preço da árvore inteira, e cada um dá um pouco mais que o anterior
    private int GetStarsUpTo(int prestiges)
    {
        int last = _settings.Universes.Length - 1;
        double share = GetStarWeight(Mathf.Min(prestiges, last)) / GetStarWeight(last);
        return (int)Math.Round(Perks.Sum(perk => perk.Cost) * share, MidpointRounding.AwayFromZero);
    }

    // Peso dos primeiros prestígios na divisão das estrelas
    private double GetStarWeight(int prestiges)
    {
        return prestiges + _settings.StarGrowth * prestiges * (prestiges - 1) / 2.0;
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

    // Diz se a vantagem já foi comprada
    public bool IsOwned(PerkData perk)
    {
        return _perks.Contains(perk.Id);
    }

    // Diz se a vantagem está aberta: ligada ao começo ou a uma que já foi comprada
    public bool IsOpen(PerkData perk)
    {
        return perk.Parents.Length == 0 || perk.Parents.Any(IsOwned);
    }

    // Diz se dá para comprar a vantagem agora
    public bool CanBuy(PerkData perk)
    {
        return !IsOwned(perk) && IsOpen(perk) && Stars >= perk.Cost;
    }

    // Soma o bônus de todas as vantagens compradas de um tipo
    public float GetBonus(PerkType type)
    {
        if (!_bonuses.TryGetValue(type, out float bonus))
            _bonuses[type] = bonus = Perks.Where(perk => perk.Type == type && IsOwned(perk)).Sum(perk => perk.Bonus);

        return bonus;
    }

    // Compra uma vantagem, o que abre as ligadas a ela. Não faz nada se ela está fechada ou sem estrelas
    public void TryBuy(PerkData perk)
    {
        if (!CanBuy(perk)) return;

        _perks.Add(perk.Id);
        _bonuses.Clear();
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
        _perks.UnionWith(data.GetValue(Section, PerksKey, System.Array.Empty<string>()).AsStringArray());
        LoadOldPerks(data);

        // As estrelas já foram guardadas no save. Agora são calculadas
        if (data.HasSectionKey(Section, OldStarsKey))
            data.EraseSectionKey(Section, OldStarsKey);

        Earned = data.HasSectionKey(Section, EarnedKey)
            ? data.GetValue(Section, EarnedKey).AsDouble()
            : StoreStats.SumEarned(data) * GD.Load<ExpansionSettings>("res://_Data/Settings/ExpansionSettings.tres").RoyaltyRate;
    }

    // Num save de quando as vantagens tinham níveis, troca cada nível pela bolha dele
    private void LoadOldPerks(ConfigFile data)
    {
        if (!data.HasSectionKey(Section, OldPerksKey)) return;

        foreach (var (id, level) in data.GetValue(Section, OldPerksKey).AsGodotDictionary())
        {
            if (OldPerks.TryGetValue(id.AsString(), out string[] bubbles))
                _perks.UnionWith(bubbles.Take(level.AsInt32()));
        }

        data.EraseSectionKey(Section, OldPerksKey);
    }

    // Escreve tudo no save
    private void WriteSave(ConfigFile data)
    {
        data.SetValue(Section, CountKey, Count);
        data.SetValue(Section, PerksKey, _perks.ToArray());
        data.SetValue(Section, EarnedKey, Earned);
    }

    // Volta ao primeiro universo, sem nada, quando o jogador apaga o progresso
    private void Clear()
    {
        Count = 0;
        Earned = 0;
        _perks.Clear();
        _bonuses.Clear();
    }
}
