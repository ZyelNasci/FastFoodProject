using Godot;

// Ajustes de um tipo de explosão de partículas. Os arquivos ficam em _Data/Effects
[GlobalClass]
public partial class BurstData : Resource
{
    /// <summary>Desenho de cada partícula.</summary>
    [Export] public PixelShape Shape { get; private set; }

    /// <summary>Quantas partículas saem.</summary>
    [Export(PropertyHint.Range, "1,100,1")] public int Count { get; private set; } = 8;

    /// <summary>Cores sorteadas. Algumas explosões usam as cores da comida no lugar destas.</summary>
    [Export] public Color[] Colors { get; private set; } = { Godot.Colors.White };

    /// <summary>Velocidade mínima e máxima, em pixels por segundo.</summary>
    [Export] public Vector2 Speed { get; private set; } = new(30f, 70f);

    /// <summary>Direção do centro do leque, em graus. -90 é para cima.</summary>
    [Export(PropertyHint.Range, "-180,180,1")] public float Direction { get; private set; } = -90f;

    /// <summary>Abertura do leque, em graus. 360 vai para todos os lados.</summary>
    [Export(PropertyHint.Range, "0,360,1")] public float Spread { get; private set; } = 360f;

    /// <summary>Peso, em pixels por segundo ao quadrado. Com valor negativo, elas sobem.</summary>
    [Export] public float Gravity { get; private set; } = 160f;

    /// <summary>Quanto o ar segura as partículas. Com 0, não segura.</summary>
    [Export(PropertyHint.Range, "0,10,0.1")] public float Drag { get; private set; } = 1f;

    /// <summary>Duração mínima e máxima de cada partícula, em segundos.</summary>
    [Export] public Vector2 Lifetime { get; private set; } = new(0.3f, 0.6f);
}
