using Godot;

// Dados de uma vantagem permanente, comprada com as estrelas do prestígio. Para criar uma nova, crie um arquivo deste tipo em _Data/Perks
[GlobalClass]
public partial class PerkData : Resource
{
    /// <summary>Nome que aparece na lista.</summary>
    [Export] public string DisplayName { get; private set; } = "";

    /// <summary>Explicação curta que aparece embaixo do nome.</summary>
    [Export] public string Description { get; private set; } = "";

    /// <summary>Explicação completa, que aparece no balão com o mouse em cima.</summary>
    [Export(PropertyHint.MultilineText)] public string Details { get; private set; } = "";

    /// <summary>Imagem que aparece na lista.</summary>
    [Export] public Texture2D Icon { get; private set; }

    /// <summary>O que ela faz.</summary>
    [Export] public PerkType Type { get; private set; }

    /// <summary>Quanto cada nível soma: 0,25 é 25%. Nas que contam lojas, 1 é uma loja.</summary>
    [Export(PropertyHint.Range, "0,1,0.01,or_greater")] public float BonusPerLevel { get; private set; } = 1f;

    /// <summary>Preço de cada nível, em estrelas. A quantidade de preços é o nível máximo.</summary>
    [Export] public int[] Costs { get; private set; } = System.Array.Empty<int>();

    /// <summary>Lugar na lista: os menores aparecem primeiro.</summary>
    [Export] public int Order { get; private set; }

    // Nome usado no save, que é o nome do arquivo
    public string Id => ResourcePath.GetFile().GetBaseName();
}
