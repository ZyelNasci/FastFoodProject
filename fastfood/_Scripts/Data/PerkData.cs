using Godot;
using System.Linq;

// Dados de uma vantagem permanente, que é uma bolha da árvore do prestígio. Para criar uma nova, crie um arquivo deste tipo em _Data/Perks
[GlobalClass]
public partial class PerkData : Resource
{
    /// <summary>Nome que aparece embaixo da bolha.</summary>
    [Export] public string DisplayName { get; private set; } = "";

    /// <summary>Explicação que aparece no balão com o mouse em cima.</summary>
    [Export(PropertyHint.MultilineText)] public string Details { get; private set; } = "";

    /// <summary>Imagem que aparece na bolha.</summary>
    [Export] public Texture2D Icon { get; private set; }

    /// <summary>O que ela faz.</summary>
    [Export] public PerkType Type { get; private set; }

    /// <summary>Quanto ela soma: 0,25 é 25%. Nas que contam lojas, 1 é uma loja, nas de pedido repetido, uma vez a mais do mesmo produto, e nas de gerente, um gerente.</summary>
    [Export(PropertyHint.Range, "0,1,0.01,or_greater")] public float Bonus { get; private set; } = 1f;

    /// <summary>Preço, em estrelas.</summary>
    [Export(PropertyHint.Range, "1,50,1,or_greater")] public int Cost { get; private set; } = 1;

    /// <summary>Lugar do meio da bolha na tela de prestígio, em pixels dela. O meio da tela é 0, 0.</summary>
    [Export] public Vector2 Position { get; private set; }

    /// <summary>Vantagens ligadas a esta. Comprar qualquer uma delas abre esta. Vazio, ela fica ligada ao começo e já vem aberta.</summary>
    [Export] public PerkData[] Parents { get; private set; } = System.Array.Empty<PerkData>();

    // Nome usado no save, que é o nome do arquivo
    public string Id => ResourcePath.GetFile().GetBaseName();

    // Diz se está ligada direto a outra vantagem
    public bool IsChildOf(PerkData other)
    {
        return Parents.Contains(other);
    }
}
