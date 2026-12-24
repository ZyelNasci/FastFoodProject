using Godot;

// Ajustes da compra de barracas novas
[GlobalClass]
public partial class ExpansionSettings : Resource
{
    /// <summary>Preço da segunda barraca.</summary>
    [Export(PropertyHint.Range, "0,100000,1,or_greater")] public int FirstPrice { get; private set; } = 500;

    /// <summary>Quantas vezes mais cara fica cada barraca seguinte.</summary>
    [Export(PropertyHint.Range, "1,10,0.1,or_greater")] public float PriceMultiplier { get; private set; } = 2f;

    /// <summary>Quantas barracas o jogador pode ter, no máximo.</summary>
    [Export(PropertyHint.Range, "1,20,1")] public int MaxStores { get; private set; } = 10;
}
