using Godot;

// Dados de um upgrade. Para criar um novo, crie um arquivo deste tipo em _Data/Upgrades
[GlobalClass]
public partial class UpgradeData : Resource
{
    /// <summary>Nome que aparece no Shop.</summary>
    [Export] public string DisplayName { get; private set; } = "";

    /// <summary>Explicação curta que aparece embaixo do nome.</summary>
    [Export] public string Description { get; private set; } = "";

    /// <summary>Imagem que aparece no Shop.</summary>
    [Export] public Texture2D Icon { get; private set; }

    /// <summary>O que ele melhora.</summary>
    [Export] public UpgradeType Type { get; private set; }

    /// <summary>Quanto cada nível soma: 0,1 é 10%. No Atendente, qualquer valor acima de 0 liga ele.</summary>
    [Export(PropertyHint.Range, "0,1,0.01,or_greater")] public float BonusPerLevel { get; private set; } = 0.1f;

    /// <summary>Nível máximo.</summary>
    [Export(PropertyHint.Range, "1,100,1,or_greater")] public int MaxLevel { get; private set; } = 1;

    /// <summary>Preço do primeiro nível.</summary>
    [Export(PropertyHint.Range, "0,100000,1,or_greater")] public int BasePrice { get; private set; } = 100;

    /// <summary>Quantas vezes mais caro fica cada nível seguinte.</summary>
    [Export(PropertyHint.Range, "1,10,0.1,or_greater")] public float PriceMultiplier { get; private set; } = 2f;

    // Nome usado no save, que é o nome do arquivo
    public string Id => ResourcePath.GetFile().GetBaseName();
}
