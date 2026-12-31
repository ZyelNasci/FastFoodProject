using Godot;

// Dados de uma conquista. Para criar uma nova, crie um arquivo deste tipo em _Data/Achievements
[GlobalClass]
public partial class AchievementData : Resource
{
    /// <summary>Nome que aparece no balão e no aviso.</summary>
    [Export] public string DisplayName { get; private set; } = "";

    /// <summary>O que é preciso fazer. O {0} vira a meta.</summary>
    [Export(PropertyHint.MultilineText)] public string Details { get; private set; } = "";

    /// <summary>Imagem que aparece no quadrado dela.</summary>
    [Export] public Texture2D Icon { get; private set; }

    /// <summary>O que ela conta.</summary>
    [Export] public AchievementType Type { get; private set; }

    /// <summary>Lugar na tela: os menores aparecem primeiro, 10 por fileira.</summary>
    [Export] public int Order { get; private set; }

    /// <summary>Quanto é preciso alcançar. Nas de encaixar as lojas num desenho, deixe 1. Na do máximo de lojas não é usado, porque vale o limite do ExpansionSettings.</summary>
    [Export(PropertyHint.Range, "1,1000000,1,or_greater")] public double Goal { get; private set; } = 1;

    /// <summary>Comida que fica mais barata para sempre com esta conquista. Vazio, ela não dá prêmio.</summary>
    [Export] public FoodData DiscountFood { get; private set; }

    /// <summary>Desconto no preço para comprar essa comida: 0,5 é 50%.</summary>
    [Export(PropertyHint.Range, "0,1,0.01")] public float Discount { get; private set; }

    // Nome usado no save, que é o nome do arquivo
    public string Id => ResourcePath.GetFile().GetBaseName();
}
