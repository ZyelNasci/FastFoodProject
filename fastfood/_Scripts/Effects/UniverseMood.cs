using Godot;

// Clima do universo dentro de uma barraca: tinge a parede, põe uma luz colorida e solta partículas atrás dos clientes.
// Tudo vem do arquivo do universo, em _Data/Universes
public partial class UniverseMood : Node2D
{
    /// <summary>Parte da parede que recebe a luz e as partículas, em pixels da barraca.</summary>
    [Export] public Rect2 Area { get; private set; } = new(-70f, -83f, 139f, 119f);

    // Tempo entre um desenho e outro, em segundos. O jogo fica aberto o dia todo, então ele não é refeito a cada quadro
    private const float DrawInterval = 1f / 20f;

    // Faixas da luz, que vai sumindo de uma para a outra
    private const int LightBands = 8;

    // Duração de uma pulsada da luz, do balanço e de uma piscada, em segundos
    private const float PulseDuration = 3f;
    private const float SwayDuration = 4f;
    private const float BlinkDuration = 5f;

    // Espaço que uma partícula passa da beirada antes de voltar pelo outro lado, em pixels
    private const float Margin = 6f;

    // Uma partícula: onde começou, a parte da velocidade que ela tem e o momento dela no balanço e na piscada, de 0 a 1
    private struct Mote
    {
        public Vector2 Start;
        public float Pace;
        public float Phase;
        public Color Color;
        public int Size;
    }

    private UniverseData _universe;
    private Mote[] _motes = System.Array.Empty<Mote>();
    private float _time;
    private float _drawTime;

    // Começa com o clima do universo atual
    public override void _Ready()
    {
        ShowUniverse(GetNode<PrestigeManager>("/root/PrestigeManager").Current);
    }

    // Passa a mostrar o clima de um universo. Se ele não se mexe, não gasta processamento
    public void ShowUniverse(UniverseData universe)
    {
        _universe = universe;
        GetNode<CanvasItem>("../Background").SelfModulate = _universe.WallTint;
        _motes = new Mote[_universe.MoteColors.Length > 0 ? _universe.MoteCount : 0];
        for (int i = 0; i < _motes.Length; i++)
            _motes[i] = CreateMote();

        SetProcess(_motes.Length > 0 || _universe.LightPulse > 0f);
        QueueRedraw();
    }

    // Conta o tempo e refaz o desenho de vez em quando
    public override void _Process(double delta)
    {
        _time += (float)delta;
        _drawTime -= (float)delta;
        if (_drawTime > 0f) return;

        _drawTime = DrawInterval;
        QueueRedraw();
    }

    // Desenha a luz e, na frente dela, as partículas
    public override void _Draw()
    {
        DrawLight();
        foreach (Mote mote in _motes)
            DrawMote(mote);
    }

    // Luz em faixas, mais forte do lado de onde ela vem
    private void DrawLight()
    {
        Color light = _universe.LightColor;
        if (light.A <= 0f) return;

        float pulse = 1f - _universe.LightPulse * (0.5f + 0.5f * Mathf.Sin(_time / PulseDuration * Mathf.Tau));
        for (int i = 0; i < LightBands; i++)
        {
            float top = Mathf.Round(Area.Size.Y * i / LightBands);
            float bottom = Mathf.Round(Area.Size.Y * (i + 1) / LightBands);
            float strength = (_universe.IsLightFromBelow ? i + 1f : LightBands - i) / LightBands;
            DrawRect(new Rect2(Area.Position + Vector2.Down * top, Area.Size.X, bottom - top), new Color(light, light.A * strength * pulse));
        }
    }

    // Desenha uma partícula onde ela está agora. Ao sair por um lado, ela volta pelo outro
    private void DrawMote(Mote mote)
    {
        Vector2 position = mote.Start + _universe.MoteSpeed * mote.Pace * _time;
        position.X += Mathf.Sin((_time / SwayDuration + mote.Phase) * Mathf.Tau) * _universe.MoteSway;
        Vector2 room = Area.Size + Vector2.One * Margin * 2f;
        position = new Vector2(Mathf.PosMod(position.X, room.X), Mathf.PosMod(position.Y, room.Y)) - Vector2.One * Margin;

        // Some perto das beiradas, para não passar por cima da moldura nem do balcão
        float edge = Mathf.Min(Mathf.Min(position.X, Area.Size.X - position.X), Mathf.Min(position.Y, Area.Size.Y - position.Y));
        float alpha = Mathf.Clamp((edge - 3f) / Margin, 0f, 1f);
        if (_universe.IsMoteBlinking)
            alpha *= Mathf.Clamp(Mathf.Sin((_time / BlinkDuration + mote.Phase) * Mathf.Tau) * 2f, 0f, 1f);

        if (alpha > 0f)
            PixelShapes.Draw(this, _universe.MoteShape, Area.Position + position, new Color(mote.Color, mote.Color.A * alpha), _time + mote.Phase, mote.Size);
    }

    // Sorteia uma partícula em qualquer lugar da parede
    private Mote CreateMote()
    {
        return new Mote
        {
            Start = new Vector2(GD.Randf(), GD.Randf()) * (Area.Size + Vector2.One * Margin * 2f),
            Pace = (float)GD.RandRange(0.6, 1.4),
            Phase = GD.Randf(),
            Color = _universe.MoteColors[GD.RandRange(0, _universe.MoteColors.Length - 1)],
            Size = GD.RandRange(1, 2)
        };
    }
}
