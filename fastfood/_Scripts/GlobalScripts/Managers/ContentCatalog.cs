using Godot;
using System.Collections.Generic;
using System.Linq;

// Autoload. Lista o conteúdo do jogo, lendo os arquivos das pastas em _Data
public partial class ContentCatalog : Node
{
    // Listas da mais barata para a mais cara. Os upgrades seguem antes o Order de cada um
    public IReadOnlyList<FoodData> Foods { get; private set; }
    public IReadOnlyList<SkinData> Skins { get; private set; }
    public IReadOnlyList<UpgradeData> Upgrades { get; private set; }

    // Eventos, do mais barato para o mais caro
    public IReadOnlyList<GameEventData> Events { get; private set; }

    // Vantagens permanentes, na ordem do Order de cada uma, e os combos de comidas, do mais barato para o mais caro
    public IReadOnlyList<PerkData> Perks { get; private set; }
    public IReadOnlyList<ComboData> Combos { get; private set; }

    // Conquistas, na ordem do Order de cada uma
    public IReadOnlyList<AchievementData> Achievements { get; private set; }

    // Carrega tudo
    public override void _Ready()
    {
        Foods = Load<FoodData>("res://_Data/Foods/").OrderBy(food => food.UnlockPrice).ToList();
        Skins = Load<SkinData>("res://_Data/Skins/").OrderBy(skin => skin.UnlockPrice).ToList();
        Upgrades = Load<UpgradeData>("res://_Data/Upgrades/").OrderBy(upgrade => upgrade.Order).ThenBy(upgrade => upgrade.BasePrice).ToList();
        Events = Load<GameEventData>("res://_Data/Events/").OrderBy(gameEvent => gameEvent.BasePrice).ToList();
        Perks = Load<PerkData>("res://_Data/Perks/").OrderBy(perk => perk.Id).ToList();
        Combos = Load<ComboData>("res://_Data/Combos/").OrderBy(combo => combo.UnlockPrice).ToList();
        Achievements = Load<AchievementData>("res://_Data/Achievements/").OrderBy(achievement => achievement.Order).ThenBy(achievement => achievement.Id).ToList();
    }

    // Carrega os arquivos de um tipo que estão numa pasta
    private static IEnumerable<T> Load<T>(string folder) where T : Resource
    {
        return ResourceLoader.ListDirectory(folder)
            .Where(file => file.EndsWith(".tres"))
            .Select(file => GD.Load<Resource>(folder + file))
            .OfType<T>();
    }
}
