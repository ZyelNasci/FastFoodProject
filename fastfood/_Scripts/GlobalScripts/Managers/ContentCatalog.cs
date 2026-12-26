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

    // Carrega tudo
    public override void _Ready()
    {
        Foods = Load<FoodData>("res://_Data/Foods/").OrderBy(food => food.UnlockPrice).ToList();
        Skins = Load<SkinData>("res://_Data/Skins/").OrderBy(skin => skin.UnlockPrice).ToList();
        Upgrades = Load<UpgradeData>("res://_Data/Upgrades/").OrderBy(upgrade => upgrade.Order).ThenBy(upgrade => upgrade.BasePrice).ToList();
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
