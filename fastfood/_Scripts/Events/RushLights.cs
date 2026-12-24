using Godot;

// Festa da Rush hour: lâmpadas correndo em volta da janela, um brilho dourado que pulsa, faíscas e a loja pulando no ritmo
public partial class RushLights : Node2D
{
    /// <summary>Contorno da janela por onde as lâmpadas passam, em pixels da barraca.</summary>
    [Export] public Rect2 Area { get; private set; } = new(-73f, -104f, 146f, 208f);

    /// <summary>Cores das lâmpadas, em ordem.</summary>
    [Export] public Color[] BulbColors { get; private set; } = { new("ffd23f"), new("ff5a5f"), new("7be0ff") };

    // Distância aproximada entre as lâmpadas, em pixels
    private const float Spacing = 10f;

    // Tempo de cada passo da corrida das lâmpadas e de cada batida, em segundos
    private const float StepDuration = 0.12f;
    private const float BeatDuration = 0.48f;

    // Tempo para as lâmpadas aparecerem ou sumirem, em segundos
    private const float FadeDuration = 0.5f;

    private static readonly Color OffColor = new("6b3a1e");
    private static readonly Color RimColor = new("2a1420");
    private static readonly Color GlowColor = new("ffc93c");

    private FoodStore _store;
    private bool _isOn;
    private float _power;
    private float _time;
    private float _beatTime;

    // Começa apagado
    public override void _Ready()
    {
        _store = GetParent<FoodStore>();
        Hide();
    }

    // Liga com uma explosão de confete, ou desliga aos poucos
    public void SetOn(bool isOn)
    {
        if (_isOn == isOn) return;

        _isOn = isOn;
        if (!isOn) return;

        Show();
        _beatTime = BeatDuration;
        Juice.Of(_store).Flash(1.8f, 0.4f);
        Juice.Of(_store).Punch(0.08f);
        PixelBurst.Play(_store, BurstType.Confetti, new Vector2(0f, Area.Position.Y));
    }

    // Avança as luzes e marca as batidas
    public override void _Process(double delta)
    {
        if (!Visible) return;

        _time += (float)delta;
        _power = Mathf.MoveToward(_power, _isOn ? 1f : 0f, (float)delta / FadeDuration);
        if (_power <= 0f)
        {
            Hide();
            return;
        }

        _beatTime -= (float)delta;
        if (_isOn && _beatTime <= 0f)
            Beat();

        QueueRedraw();
    }

    // Uma batida: a loja dá um pulinho e solta faíscas de dois pontos da borda
    private void Beat()
    {
        _beatTime += BeatDuration;
        Juice.Of(_store).Squash(0.015f);
        for (int i = 0; i < 2; i++)
            PixelBurst.Play(_store, BurstType.Sparkles, GetPoint(GD.Randf()), 0.5f);
    }

    // Desenha o brilho em volta e as lâmpadas por cima da moldura
    public override void _Draw()
    {
        float pulse = 0.65f + 0.35f * Mathf.Sin(_time / BeatDuration * Mathf.Tau);
        for (int i = 0; i < 4; i++)
            DrawRect(Area.Grow(2f + i * 2f), new Color(GlowColor, 0.4f * pulse * _power * (1f - i * 0.22f)), false, 2f);

        int count = Mathf.RoundToInt(2f * (Area.Size.X + Area.Size.Y) / Spacing);
        int step = Mathf.FloorToInt(_time / StepDuration);
        int visibleCount = Mathf.CeilToInt(count * _power);
        for (int i = 0; i < visibleCount; i++)
            DrawBulb(GetPoint((float)i / count).Round(), BulbColors[i % BulbColors.Length], (i + step) % 3 != 0);
    }

    // Desenha uma lâmpada, acesa ou apagada
    private void DrawBulb(Vector2 center, Color color, bool isLit)
    {
        if (isLit)
            DrawRect(new Rect2(center - Vector2.One * 4f, Vector2.One * 8f), new Color(color, 0.3f));

        DrawRect(new Rect2(center - new Vector2(3f, 2f), new Vector2(6f, 4f)), RimColor);
        DrawRect(new Rect2(center - new Vector2(2f, 3f), new Vector2(4f, 6f)), RimColor);
        DrawRect(new Rect2(center - Vector2.One * 2f, Vector2.One * 4f), isLit ? color : OffColor);
        if (isLit)
            DrawRect(new Rect2(center - Vector2.One, Vector2.One * 2f), Colors.White);
    }

    // Ponto do contorno, de 0 a 1, começando no canto de cima e andando no sentido do relógio
    private Vector2 GetPoint(float progress)
    {
        Vector2 size = Area.Size;
        float distance = progress * 2f * (size.X + size.Y);
        if (distance < size.X) return Area.Position + new Vector2(distance, 0f);
        distance -= size.X;
        if (distance < size.Y) return Area.Position + new Vector2(size.X, distance);
        distance -= size.Y;
        if (distance < size.X) return Area.End - new Vector2(distance, 0f);
        return Area.End - new Vector2(size.X, distance - size.X);
    }
}
