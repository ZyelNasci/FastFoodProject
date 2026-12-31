using Godot;

// Clima do universo dentro de uma barraca: uma luz colorida que sobe do balcão, partículas e, em alguns, estática de TV, tudo atrás dos clientes.
// Tudo vem do arquivo do universo, em _Data/Universes
public partial class UniverseMood : Node2D
{
    /// <summary>Parte da parede que recebe a luz e as partículas, em pixels da barraca.</summary>
    [Export] public Rect2 Area { get; private set; } = new(-70f, -83f, 139f, 119f);

    /// <summary>Até que parte da parede a luz sobe: 0,6 é 60% da altura. Acima disso, o fundo fica como é.</summary>
    [Export(PropertyHint.Range, "0.1,1,0.05")] public float LightHeight { get; private set; } = 0.6f;

    // Tempo entre um desenho e outro, em segundos. O jogo fica aberto o dia todo, então ele não é refeito a cada quadro
    private const float DrawInterval = 1f / 20f;

    // Faixas da luz, que vai sumindo de uma para a outra
    private const int LightBands = 12;

    // Duração de uma pulsada da luz, do balanço e de uma piscada, em segundos
    private const float PulseDuration = 3f;
    private const float SwayDuration = 4f;
    private const float BlinkDuration = 5f;

    // Espaço que uma partícula passa da beirada antes de voltar pelo outro lado, em pixels
    private const float Margin = 6f;

    // Estática: tamanho da imagem de chiado, altura da faixa que sobe, o tempo que ela leva, e o tempo entre uma falha e outra e a duração da falha, em segundos
    private const int NoiseSize = 256;
    private const float RollHeight = 12f;
    private const float RollDuration = 5f;
    private const float GlitchInterval = 7f;
    private const float GlitchDuration = 0.35f;
    private const int GlitchLines = 4;

    // Imagem de chiado, uma só para todas as barracas
    private static ImageTexture _noise;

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
    private float _staticPhase;

    // Começa com o clima do universo atual
    public override void _Ready()
    {
        TextureFilter = TextureFilterEnum.Nearest;
        _staticPhase = GD.Randf() * GlitchInterval;
        ShowUniverse(GetNode<PrestigeManager>("/root/PrestigeManager").Current);
    }

    // Passa a mostrar o clima de um universo. Se ele não se mexe, não gasta processamento
    public void ShowUniverse(UniverseData universe)
    {
        _universe = universe;
        _motes = new Mote[_universe.MoteColors.Length > 0 ? _universe.MoteCount : 0];
        for (int i = 0; i < _motes.Length; i++)
            _motes[i] = CreateMote();

        SetProcess(_motes.Length > 0 || _universe.LightPulse > 0f || _universe.StaticStrength > 0f);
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

    // Desenha a luz e, na frente dela, a estática e as partículas
    public override void _Draw()
    {
        DrawLight();
        DrawStatic();
        foreach (Mote mote in _motes)
            DrawMote(mote);
    }

    // Luz em faixas, mais forte no balcão, que some antes de chegar no alto da parede
    private void DrawLight()
    {
        Color light = _universe.LightColor;
        if (light.A <= 0f) return;

        float pulse = 1f - _universe.LightPulse * (0.5f + 0.5f * Mathf.Sin(_time / PulseDuration * Mathf.Tau));
        for (int i = 0; i < LightBands; i++)
            DrawRect(GetLightBand(i), new Color(light, light.A * GetBandStrength(i) * pulse));
    }

    // Lugar de uma faixa da luz. A primeira é a mais alta
    private Rect2 GetLightBand(int index)
    {
        float height = Area.Size.Y * LightHeight;
        float top = Mathf.Round(Area.Size.Y - height + height * index / LightBands);
        float bottom = Mathf.Round(Area.Size.Y - height + height * (index + 1) / LightBands);
        return new Rect2(Area.Position + Vector2.Down * top, Area.Size.X, bottom - top);
    }

    // Força de uma faixa da luz, de 0 a 1
    private static float GetBandStrength(int index)
    {
        return Mathf.Pow((index + 1f) / LightBands, 1.5f);
    }

    // Estática de TV: um chiado que some junto com a luz, uma faixa que sobe a parede e, de vez em quando, uma falha rápida na parede toda
    private void DrawStatic()
    {
        float strength = _universe.StaticStrength;
        if (strength <= 0f) return;

        for (int i = 0; i < LightBands; i++)
            DrawNoise(GetLightBand(i), strength * 0.6f * GetBandStrength(i));

        // A faixa vai perdendo a força até o alto
        float climb = Mathf.PosMod((_time + _staticPhase) / RollDuration, 1f);
        float rollTop = Mathf.Round((Area.Size.Y - RollHeight) * (1f - climb));
        DrawNoise(new Rect2(Area.Position + Vector2.Down * rollTop, Area.Size.X, RollHeight), strength * 0.7f * (1f - climb));

        if (Mathf.PosMod(_time + _staticPhase, GlitchInterval) >= GlitchDuration) return;

        DrawNoise(Area, strength * 0.5f);
        for (int i = 0; i < GlitchLines && _universe.MoteColors.Length > 0; i++)
        {
            float width = GD.RandRange(20, (int)Area.Size.X);
            var corner = new Vector2(GD.RandRange(0, (int)(Area.Size.X - width)), GD.RandRange(0, (int)Area.Size.Y - 2));
            Color color = _universe.MoteColors[i % _universe.MoteColors.Length];
            DrawRect(new Rect2(Area.Position + corner, width, GD.RandRange(1, 2)), new Color(color, color.A * strength));
        }
    }

    // Cobre uma parte da parede com um pedaço sorteado do chiado
    private void DrawNoise(Rect2 area, float alpha)
    {
        _noise ??= CreateNoise();
        var corner = new Vector2(GD.RandRange(0, NoiseSize - (int)area.Size.X), GD.RandRange(0, NoiseSize - (int)area.Size.Y));
        DrawTextureRectRegion(_noise, area, new Rect2(corner, area.Size), new Color(1f, 1f, 1f, alpha));
    }

    // Faz a imagem de chiado: pontos claros e escuros, uns mais fortes que os outros
    private static ImageTexture CreateNoise()
    {
        Image image = Image.CreateEmpty(NoiseSize, NoiseSize, false, Image.Format.Rgba8);
        for (int y = 0; y < NoiseSize; y++)
        {
            for (int x = 0; x < NoiseSize; x++)
                image.SetPixel(x, y, new Color(GD.Randf() < 0.5f ? Colors.White : Colors.Black, GD.Randf()));
        }

        return ImageTexture.CreateFromImage(image);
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
