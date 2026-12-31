using Godot;

// Dados de um universo. O que muda de um para outro são os clientes, o planeta e o clima dentro das barracas.
// Para criar um novo, crie um arquivo deste tipo em _Data/Universes e ponha na lista do PrestigeSettings, que dá a ordem
[GlobalClass]
public partial class UniverseData : Resource
{
    /// <summary>Nome que aparece no jogo.</summary>
    [Export] public string DisplayName { get; private set; } = "";

    /// <summary>Planeta que aparece na tela de prestígio: uma folha com a volta inteira dele, em 8 colunas e 6 linhas de 60 x 60 pixels.</summary>
    [Export] public Texture2D Planet { get; private set; }

    /// <summary>Peças e cores dos clientes deste universo.</summary>
    [Export] public CustomerAppearanceData Appearance { get; private set; }

    [ExportGroup("Mood")]

    /// <summary>Cor que tinge a parede. Branco não muda nada.</summary>
    [Export] public Color WallTint { get; private set; } = Colors.White;

    /// <summary>Luz colorida na parede, atrás dos clientes. A transparência da cor é a força dela.</summary>
    [Export] public Color LightColor { get; private set; } = Colors.Transparent;

    /// <summary>Ligado, a luz vem do balcão, como fogo. Desligado, vem do teto.</summary>
    [Export] public bool IsLightFromBelow { get; private set; }

    /// <summary>Quanto a luz pulsa, de 0 a 1.</summary>
    [Export(PropertyHint.Range, "0,1,0.05")] public float LightPulse { get; private set; }

    /// <summary>Quantas partículas flutuam em cada barraca. Em 0, nenhuma.</summary>
    [Export(PropertyHint.Range, "0,40,1")] public int MoteCount { get; private set; }

    /// <summary>Desenho das partículas.</summary>
    [Export] public PixelShape MoteShape { get; private set; }

    /// <summary>Cores sorteadas para as partículas.</summary>
    [Export] public Color[] MoteColors { get; private set; } = { Colors.White };

    /// <summary>Para onde elas vão, em pixels da barraca por segundo. Com y negativo, elas sobem.</summary>
    [Export] public Vector2 MoteSpeed { get; private set; } = new(0f, 10f);

    /// <summary>Quanto elas balançam para os lados, em pixels.</summary>
    [Export] public float MoteSway { get; private set; }

    /// <summary>Ligado, elas aparecem e somem aos poucos enquanto andam.</summary>
    [Export] public bool IsMoteBlinking { get; private set; }
}
