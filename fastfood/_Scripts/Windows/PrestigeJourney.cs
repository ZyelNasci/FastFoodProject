using Godot;

// Quadro da viagem, na tela de prestígio: o planeta de agora em cima, o caminho que acende conforme a meta, e o próximo planeta
// embaixo, com o botão de prestígio. O próximo fica apagado até a meta ser batida
public partial class PrestigeJourney : Control
{
    // Distância entre os pontos do caminho, em pixels, e a rapidez da luz que anda por ele, em pontos por segundo
    private const float DotStep = 6f;
    private const float DotSpeed = 5f;

    // Raio do brilho em volta do próximo planeta, em pixels
    private const float GlowRadius = 31f;

    private static readonly Color LitColor = new("8cebff");
    private static readonly Color UnlitColor = new("4b3a78");
    private static readonly Color GlowColor = new("ffd23f");
    private static readonly Color FarColor = new(0.5f, 0.48f, 0.62f);

    /// <summary>Planeta que aparece quando não há próximo universo.</summary>
    [Export] public Texture2D UnknownPlanet { get; private set; }

    /// <summary>Altura em que começa e em que termina cada pedaço do caminho, de cima para baixo.</summary>
    [Export] public Vector2[] PathPieces { get; private set; } = System.Array.Empty<Vector2>();

    public Button TravelButton => GetNode<Button>("TravelButton");

    private PlanetSprite _next;
    private PrestigeManager _prestige;
    private float _time;

    // Pega o próximo planeta
    public override void _Ready()
    {
        _prestige = GetNode<PrestigeManager>("/root/PrestigeManager");
        _next = GetNode<PlanetSprite>("Next");
    }

    // Anda com as luzes
    public override void _Process(double delta)
    {
        _time += (float)delta;
        QueueRedraw();
    }

    // Mostra os planetas, a meta e o botão de agora
    public void Refresh()
    {
        UniverseData next = _prestige.Next;
        GetNode<PlanetSprite>("Current").Texture = _prestige.Current.Planet;
        GetNode<Label>("CurrentName").Text = LanguageManager.Translate(_prestige.Current.DisplayName);
        _next.Texture = next?.Planet ?? UnknownPlanet;
        _next.SelfModulate = next == null || _prestige.CanPrestige ? Colors.White : FarColor;
        GetNode<Label>("NextName").Text = LanguageManager.Translate(next?.DisplayName ?? "Last one, for now");

        var goal = GetNode<Label>("Goal");
        var progress = GetNode<ProgressBar>("Progress");
        goal.Visible = progress.Visible = next != null;
        goal.Text = $"{MoneyManager.FormatShortRoyalties(_prestige.Earned)} / {MoneyManager.FormatShortRoyalties(_prestige.Goal)}";
        progress.Value = _prestige.Earned / _prestige.Goal;

        bool wasDisabled = TravelButton.Disabled;
        TravelButton.Disabled = !_prestige.CanPrestige;
        TravelButton.Text = LanguageManager.Translate("Prestige {0}", "+" + PrestigeManager.FormatStars(_prestige.StarReward));

        // Chama a atenção quando a meta é batida com a tela aberta
        if (wasDisabled && !TravelButton.Disabled && IsVisibleInTree())
        {
            Juice.Of(_next).Punch(0.25f);
            Juice.Of(TravelButton).Punch(0.12f);
        }
    }

    // Mostra o botão, ou esconde enquanto a pergunta está na tela
    public void ShowButton(bool visible)
    {
        TravelButton.Visible = visible && _prestige.Next != null;
    }

    // Desenha o caminho e, com a meta batida, um brilho que pulsa em volta do próximo planeta
    public override void _Draw()
    {
        if (_prestige.Next == null) return;

        if (_prestige.CanPrestige)
        {
            float pulse = 0.5f + 0.5f * Mathf.Sin(_time * 4f);
            DrawCircle(_next.Position, GlowRadius + pulse * 3f, new Color(GlowColor, 0.18f));
            DrawCircle(_next.Position, GlowRadius, new Color(GlowColor, 0.25f + pulse * 0.2f));
        }

        DrawPath();
    }

    // Desenha os pontos do caminho, acesos até onde a meta já foi, com uma luz que anda pelos acesos
    private void DrawPath()
    {
        int total = 0;
        foreach (Vector2 piece in PathPieces)
            total += CountDots(piece);

        int lit = Mathf.FloorToInt(total * (float)Mathf.Min(_prestige.Earned / _prestige.Goal, 1.0));
        int index = 0;
        foreach (Vector2 piece in PathPieces)
        {
            for (int i = 0; i < CountDots(piece); i++, index++)
            {
                bool isLit = index < lit;
                bool isBright = isLit && Mathf.PosMod(index - _time * DotSpeed, 6f) < 1f;
                float size = isLit ? 3f : 2f;
                var place = new Vector2(_next.Position.X - 1f, piece.X + i * DotStep);
                DrawRect(new Rect2(place, Vector2.One * size), isBright ? Colors.White : isLit ? LitColor : UnlitColor);
            }
        }
    }

    // Quantos pontos cabem num pedaço do caminho
    private static int CountDots(Vector2 piece)
    {
        return Mathf.FloorToInt((piece.Y - piece.X) / DotStep) + 1;
    }
}
