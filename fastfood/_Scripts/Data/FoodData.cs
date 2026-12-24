using Godot;

// Dados de uma comida. Para criar uma nova, crie um arquivo deste tipo em _Data/Foods
[GlobalClass]
public partial class FoodData : UnlockableData
{
    /// <summary>Categoria. Uma comida só substitui outra da mesma categoria.</summary>
    [Export] public FoodCategory Category { get; private set; }

    /// <summary>Imagem da comida, usada no balcão, no Shop e no balão do pedido. A área de clique e de colisão usa o tamanho dela.</summary>
    [Export] public Texture2D Texture { get; private set; }

    /// <summary>Quanto o cliente paga por ela, sem os upgrades.</summary>
    [Export(PropertyHint.Range, "0,1000,1,or_greater")] public int Price { get; private set; } = 1;
}
