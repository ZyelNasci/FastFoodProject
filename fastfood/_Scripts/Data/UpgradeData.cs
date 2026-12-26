using Godot;

// Dados de um upgrade. Para criar um novo, crie um arquivo deste tipo em _Data/Upgrades
[GlobalClass]
public partial class UpgradeData : Resource
{
    /// <summary>Nome que aparece no Shop.</summary>
    [Export] public string DisplayName { get; private set; } = "";

    /// <summary>Explicação curta que aparece embaixo do nome.</summary>
    [Export] public string Description { get; private set; } = "";

    /// <summary>Explicação que aparece depois do primeiro nível, quando os próximos fazem outra coisa. Vazio usa sempre a mesma.</summary>
    [Export] public string LevelDescription { get; private set; } = "";

    /// <summary>Explicação completa, que aparece no balão com o mouse em cima.</summary>
    [Export(PropertyHint.MultilineText)] public string Details { get; private set; } = "";

    /// <summary>Imagem que aparece no Shop.</summary>
    [Export] public Texture2D Icon { get; private set; }

    /// <summary>O que ele melhora.</summary>
    [Export] public UpgradeType Type { get; private set; }

    /// <summary>Quanto cada nível soma: 0,1 é 10%. No Atendente, o primeiro nível liga ele, e os outros somam velocidade.</summary>
    [Export(PropertyHint.Range, "0,1,0.001,or_greater")] public float BonusPerLevel { get; private set; } = 0.1f;

    /// <summary>Lugar na lista: os menores aparecem primeiro, e os iguais ficam do mais barato para o mais caro.</summary>
    [Export] public int Order { get; private set; }

    /// <summary>Nível máximo.</summary>
    [Export(PropertyHint.Range, "1,100,1,or_greater")] public int MaxLevel { get; private set; } = 1;

    /// <summary>Preço do primeiro nível.</summary>
    [Export(PropertyHint.Range, "0,100000,1,or_greater")] public int BasePrice { get; private set; } = 100;

    /// <summary>Preço do segundo nível, quando ele é bem diferente do primeiro. Os próximos sobem a partir dele. Com 0, todos seguem o preço do primeiro.</summary>
    [Export(PropertyHint.Range, "0,100000,1,or_greater")] public int SecondLevelPrice { get; private set; }

    /// <summary>Quantas vezes mais caro fica cada nível seguinte.</summary>
    [Export(PropertyHint.Range, "1,10,0.01,or_greater")] public float PriceMultiplier { get; private set; } = 2f;

    // Nome usado no save, que é o nome do arquivo
    public string Id => ResourcePath.GetFile().GetBaseName();
}
