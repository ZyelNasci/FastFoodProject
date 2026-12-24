using Godot;

// Ajustes de funcionamento de uma barraca
[GlobalClass]
public partial class StoreSettings : Resource
{
    /// <summary>Tempo mínimo, em segundos, até o próximo cliente aparecer.</summary>
    [Export(PropertyHint.Range, "0,60,0.1,or_greater")] public float MinCustomerDelay { get; private set; } = 2f;

    /// <summary>Tempo máximo, em segundos, até o próximo cliente aparecer.</summary>
    [Export(PropertyHint.Range, "0,60,0.1,or_greater")] public float MaxCustomerDelay { get; private set; } = 6f;

    /// <summary>Quantos produtos diferentes um pedido pode ter, no máximo.</summary>
    [Export(PropertyHint.Range, "1,5,1,or_greater")] public int MaxOrderSize { get; private set; } = 3;

    /// <summary>Tempo, em segundos, para repor o balcão depois que o pedido acaba.</summary>
    [Export(PropertyHint.Range, "0,10,0.1,or_greater")] public float RestockDelay { get; private set; } = 0.3f;
}
