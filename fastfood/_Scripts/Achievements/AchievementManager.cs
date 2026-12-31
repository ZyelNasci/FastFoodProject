using Godot;
using System;
using System.Collections.Generic;
using System.Linq;

// Autoload. Conta o que as conquistas pedem, desbloqueia elas e guarda tudo. Nada disso zera num prestígio
public partial class AchievementManager : Node
{
    // Seção do save que continua depois de um prestígio
    public const string Section = "achievements";

    private const string UnlockedKey = "unlocked";
    private const string BestStoreKey = "best_store";
    private const string BestLevelKey = "best_level";
    private const string BestFoodLevelKey = "best_food_level";
    private const string KnownFoodsKey = "known_foods";
    private const string KnownSkinsKey = "known_skins";
    private const string BannerPath = "res://_Prefabs/EventBanner.tscn";

    // Tempo entre uma conferida e outra, em segundos
    private const double CheckInterval = 0.5;

    // Avisa que uma ou mais conquistas foram desbloqueadas
    public event Action Unlocked;

    // Nome no save de cada coisa que se conta uma por uma
    private static readonly Dictionary<AchievementType, string> CountKeys = new()
    {
        [AchievementType.CustomersServed] = "customers",
        [AchievementType.FoodsSold] = "foods",
        [AchievementType.StoresBought] = "stores",
        [AchievementType.EventsSeen] = "events",
        [AchievementType.VipsServed] = "vips"
    };

    // As contas de todas as barracas e todos os universos, o maior faturamento de uma barraca só, o upgrade e a comida de nível mais alto,
    // e as comidas e as skins que o jogador já teve
    private readonly Dictionary<AchievementType, long> _counts = new();
    private double _bestStore;
    private int _bestLevel;
    private int _bestFoodLevel;
    private readonly HashSet<string> _knownFoods = new();
    private readonly HashSet<string> _knownSkins = new();

    // Quantas barracas o jogador tem agora
    private int _storeCount;

    private readonly HashSet<string> _unlocked = new();
    private SaveManager _save;
    private PrestigeManager _prestige;
    private RecipeManager _recipes;
    private ContentCatalog _catalog;
    private ExpansionSettings _expansion;
    private double _wait = CheckInterval;

    // Lê o save e passa a participar dele
    public override void _Ready()
    {
        _save = GetNode<SaveManager>("/root/SaveManager");
        _prestige = GetNode<PrestigeManager>("/root/PrestigeManager");
        _recipes = GetNode<RecipeManager>("/root/RecipeManager");
        _catalog = GetNode<ContentCatalog>("/root/ContentCatalog");
        _expansion = GD.Load<ExpansionSettings>("res://_Data/Settings/ExpansionSettings.tres");
        Load(_save.Data);
        _save.Saving += WriteSave;
        _save.ProgressReset += Clear;
    }

    // Confere as conquistas de tempos em tempos
    public override void _Process(double delta)
    {
        _wait -= delta;
        if (_wait > 0) return;

        _wait = CheckInterval;
        Check();
    }

    // Soma um em uma das contas, como a de clientes atendidos
    public void Add(AchievementType type)
    {
        _counts[type] = _counts.GetValueOrDefault(type) + 1;
    }

    // Diz se a conquista já foi desbloqueada
    public bool IsUnlocked(AchievementData achievement)
    {
        return _unlocked.Contains(achievement.Id);
    }

    // Quanto o jogador já fez do que a conquista pede
    public double GetProgress(AchievementData achievement)
    {
        return achievement.Type switch
        {
            AchievementType.StoreEarnings => _bestStore,
            AchievementType.Prestiges => _prestige.Count,
            AchievementType.MainDishesUnlocked => CountFoods(FoodCategory.MainDish),
            AchievementType.SidesUnlocked => CountFoods(FoodCategory.Side),
            AchievementType.DrinksUnlocked => CountFoods(FoodCategory.Drink),
            AchievementType.UpgradeLevel => _bestLevel,
            AchievementType.FramesBought => CountSkins(SkinCategory.Frame),
            AchievementType.BackgroundsBought => CountSkins(SkinCategory.Background),
            AchievementType.MaxStores => _storeCount,
            AchievementType.FoodLevel => _bestFoodLevel,
            AchievementType.PerksBought => _prestige.PerkCount,
            AchievementType.CombosMade => _recipes.Count,
            AchievementType.LShape or AchievementType.SquareShape => IsUnlocked(achievement) ? achievement.Goal : 0.0,
            _ => _counts.GetValueOrDefault(achievement.Type)
        };
    }

    // Quanto a conquista pede. A do máximo de barracas segue o limite do jogo
    public double GetGoal(AchievementData achievement)
    {
        return achievement.Type == AchievementType.MaxStores ? _expansion.MaxStores : achievement.Goal;
    }

    // Quantas skins pagas diferentes de uma categoria o jogador já comprou
    private int CountSkins(SkinCategory category)
    {
        return _catalog.Skins.Count(skin => skin.Category == category && skin.UnlockPrice > 0 && _knownSkins.Contains(skin.Id));
    }

    // Quantas comidas diferentes de uma categoria o jogador já teve
    private int CountFoods(FoodCategory category)
    {
        return _catalog.Foods.Count(food => food.Category == category && _knownFoods.Contains(food.Id));
    }

    // Desconto que as conquistas desbloqueadas dão no preço de uma comida: 0,5 é 50%
    public float GetDiscount(FoodData food)
    {
        return Mathf.Min(_catalog.Achievements.Where(achievement => achievement.DiscountFood == food && IsUnlocked(achievement)).Sum(achievement => achievement.Discount), 1f);
    }

    // Desbloqueia o que o jogador já alcançou. Espera as barracas estarem na cena e o portal do prestígio acabar
    private void Check()
    {
        List<FoodStore> stores = GetTree().GetNodesInGroup(FoodStore.GroupName).OfType<FoodStore>().ToList();
        if (stores.Count == 0 || _prestige.IsTraveling) return;

        _bestStore = Math.Max(_bestStore, stores.Max(store => store.Stats.TotalEarned));
        _bestLevel = Math.Max(_bestLevel, stores.Max(store => store.Upgrades.HighestLevel));
        _bestFoodLevel = Math.Max(_bestFoodLevel, stores.Max(store => store.FoodLevels.HighestLevel));
        _storeCount = stores.Count;
        _knownSkins.UnionWith(stores.SelectMany(store => store.Skins.Bought).Select(skin => skin.Id));
        _knownFoods.UnionWith(stores.SelectMany(store => store.OwnedFoods).Select(food => food.Id));
        List<AchievementData> reached = _catalog.Achievements.Where(achievement => !IsUnlocked(achievement) && IsReached(achievement, stores)).ToList();
        if (reached.Count == 0) return;

        _unlocked.UnionWith(reached.Select(achievement => achievement.Id));
        _save.RequestSave();
        Celebrate(reached);
        Unlocked?.Invoke();
    }

    // Diz se a conquista foi alcançada agora
    private bool IsReached(AchievementData achievement, List<FoodStore> stores)
    {
        return achievement.Type switch
        {
            AchievementType.LShape => StoreShape.HasL(stores),
            AchievementType.SquareShape => StoreShape.HasSquare(stores),
            _ => GetProgress(achievement) >= GetGoal(achievement)
        };
    }

    // Mostra o aviso no alto da tela. Várias de uma vez, como num save antigo, viram um aviso só, com os nomes embaixo
    private void Celebrate(List<AchievementData> reached)
    {
        SoundManager.Play(Sfx.Fanfare, 1.2f);
        var banner = GD.Load<PackedScene>(BannerPath).Instantiate<EventBanner>();
        GetTree().CurrentScene.AddChild(banner);
        string[] names = reached.Select(achievement => LanguageManager.Translate(achievement.DisplayName)).ToArray();
        if (names.Length == 1)
            banner.Play(LanguageManager.Translate("Achievement: {0}", names[0]));
        else
            banner.Play(LanguageManager.Translate("{0} achievements unlocked!", names.Length), names);
    }

    // Lê tudo. Uma conta que o save ainda não tem começa com o que as barracas dele já fizeram
    private void Load(ConfigFile data)
    {
        _unlocked.UnionWith(data.GetValue(Section, UnlockedKey, System.Array.Empty<string>()).AsStringArray());
        _knownFoods.UnionWith(data.GetValue(Section, KnownFoodsKey, System.Array.Empty<string>()).AsStringArray());
        _knownSkins.UnionWith(data.GetValue(Section, KnownSkinsKey, System.Array.Empty<string>()).AsStringArray());
        _bestStore = data.GetValue(Section, BestStoreKey, 0.0).AsDouble();
        _bestLevel = data.GetValue(Section, BestLevelKey, 0).AsInt32();
        _bestFoodLevel = data.GetValue(Section, BestFoodLevelKey, 0).AsInt32();
        foreach (var (type, key) in CountKeys)
            _counts[type] = data.HasSectionKey(Section, key) ? data.GetValue(Section, key).AsInt64() : CountFromStores(type, data);
    }

    // Conta o que as barracas do save já fizeram. Eventos e clientes VIP não ficavam guardados, então começam do zero
    private long CountFromStores(AchievementType type, ConfigFile data)
    {
        return type switch
        {
            AchievementType.CustomersServed => StoreStats.SumCustomers(data),
            AchievementType.FoodsSold => StoreStats.SumFoods(data),
            AchievementType.StoresBought => StoreManager.CountBought(data, _prestige.GetBonus(PerkType.ExtraStore)),
            _ => 0
        };
    }

    // Escreve tudo no save
    private void WriteSave(ConfigFile data)
    {
        data.SetValue(Section, UnlockedKey, _unlocked.ToArray());
        data.SetValue(Section, KnownFoodsKey, _knownFoods.ToArray());
        data.SetValue(Section, KnownSkinsKey, _knownSkins.ToArray());
        data.SetValue(Section, BestStoreKey, _bestStore);
        data.SetValue(Section, BestLevelKey, _bestLevel);
        data.SetValue(Section, BestFoodLevelKey, _bestFoodLevel);
        foreach (var (type, key) in CountKeys)
            data.SetValue(Section, key, _counts.GetValueOrDefault(type));
    }

    // Tranca tudo de novo quando o jogador apaga o progresso
    private void Clear()
    {
        _unlocked.Clear();
        _knownFoods.Clear();
        _knownSkins.Clear();
        _bestLevel = 0;
        _bestFoodLevel = 0;
        _counts.Clear();
        _bestStore = 0;
    }
}
