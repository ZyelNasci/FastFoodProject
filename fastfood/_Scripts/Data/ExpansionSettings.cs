using Godot;

// Ajustes dos Royalties e da compra de barracas novas
[GlobalClass]
public partial class ExpansionSettings : Resource
{
    /// <summary>Parte de tudo que as barracas ganham que vira Royalties, sem descontar delas: 0,5 é 50%.</summary>
    [Export(PropertyHint.Range, "0,1,0.01,or_greater")] public float RoyaltyRate { get; private set; } = 0.5f;

    /// <summary>Preço da segunda barraca, em Royalties.</summary>
    [Export(PropertyHint.Range, "0,100000,1,or_greater")] public int FirstPrice { get; private set; } = 1000;

    /// <summary>Quantas vezes mais cara fica cada barraca seguinte.</summary>
    [Export(PropertyHint.Range, "1,10,0.1,or_greater")] public float PriceMultiplier { get; private set; } = 5f;

    /// <summary>Quantas barracas o jogador pode ter, no máximo.</summary>
    [Export(PropertyHint.Range, "1,20,1")] public int MaxStores { get; private set; } = 10;
}
