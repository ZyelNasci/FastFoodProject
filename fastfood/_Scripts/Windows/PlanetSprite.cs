using Godot;

// Um planeta que gira devagar. A imagem é uma folha com a volta inteira, em Hframes por Vframes
public partial class PlanetSprite : Sprite2D
{
    /// <summary>Velocidade do giro, em quadros por segundo.</summary>
    [Export] public float FramesPerSecond { get; private set; } = 7f;

    private double _time;

    // Passa os quadros do giro
    public override void _Process(double delta)
    {
        _time += delta * FramesPerSecond;
        Frame = (int)(_time % (Hframes * Vframes));
    }
}
