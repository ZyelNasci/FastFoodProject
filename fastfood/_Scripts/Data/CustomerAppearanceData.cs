using Godot;

// Peças e cores usadas para sortear a aparência dos clientes.
// As imagens têm 4 quadros lado a lado, de 60 x 94 pixels cada. As que são em tons de cinza recebem a cor sorteada
[GlobalClass]
public partial class CustomerAppearanceData : Resource
{
    /// <summary>Cabeça e pescoço, em tons de cinza. Recebe a cor de pele. Com mais de uma, uma é sorteada, como os bichos do universo deles.</summary>
    [Export] public Texture2D[] Bodies { get; private set; } = System.Array.Empty<Texture2D>();

    /// <summary>Rostos: olhos e boca, na cor final.</summary>
    [Export] public Texture2D[] Faces { get; private set; } = System.Array.Empty<Texture2D>();

    /// <summary>Cores de pele.</summary>
    [Export] public Color[] SkinTones { get; private set; } = System.Array.Empty<Color>();

    /// <summary>Cores de cabelo. A barba usa a mesma cor sorteada para o cabelo.</summary>
    [Export] public Color[] HairColors { get; private set; } = System.Array.Empty<Color>();

    /// <summary>Cores da roupa e das estampas.</summary>
    [Export] public Color[] ClothesColors { get; private set; } = System.Array.Empty<Color>();

    /// <summary>Roupas.</summary>
    [Export] public Texture2D[] Clothes { get; private set; } = System.Array.Empty<Texture2D>();

    /// <summary>Estampas e detalhes por cima da roupa.</summary>
    [Export] public Texture2D[] ClothesDetails { get; private set; } = System.Array.Empty<Texture2D>();

    /// <summary>Cabelos.</summary>
    [Export] public Texture2D[] Hairs { get; private set; } = System.Array.Empty<Texture2D>();

    /// <summary>Barbas e bigodes.</summary>
    [Export] public Texture2D[] Beards { get; private set; } = System.Array.Empty<Texture2D>();

    /// <summary>Óculos e outros enfeites do rosto, na cor final.</summary>
    [Export] public Texture2D[] Glasses { get; private set; } = System.Array.Empty<Texture2D>();

    /// <summary>Chapéus, antenas e o que mais vai em cima da cabeça.</summary>
    [Export] public Texture2D[] Hats { get; private set; } = System.Array.Empty<Texture2D>();

    /// <summary>Cores dos chapéus.</summary>
    [Export] public Color[] HatColors { get; private set; } = System.Array.Empty<Color>();

    /// <summary>Chance de a roupa ter estampa (0 = nunca, 1 = sempre).</summary>
    [Export(PropertyHint.Range, "0,1,0.05")] public float ClothesDetailChance { get; private set; } = 0.8f;

    /// <summary>Chance de ter cabelo (0 = nunca, 1 = sempre).</summary>
    [Export(PropertyHint.Range, "0,1,0.05")] public float HairChance { get; private set; } = 0.9f;

    /// <summary>Chance de ter barba (0 = nunca, 1 = sempre).</summary>
    [Export(PropertyHint.Range, "0,1,0.05")] public float BeardChance { get; private set; } = 0.2f;

    /// <summary>Chance de usar óculos (0 = nunca, 1 = sempre).</summary>
    [Export(PropertyHint.Range, "0,1,0.05")] public float GlassesChance { get; private set; } = 0.25f;

    /// <summary>Chance de usar chapéu (0 = nunca, 1 = sempre).</summary>
    [Export(PropertyHint.Range, "0,1,0.05")] public float HatChance { get; private set; }
}
