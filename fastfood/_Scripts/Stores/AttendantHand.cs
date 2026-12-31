using Godot;

// Mão do Atendente. Descansa na borda do balcão, busca a comida e acompanha ela até o destino.
// Quando a comida está fora da janela, o braço se estica até lá e pega por cima. As posições são as da barraca
public partial class AttendantHand : Node2D
{
    // Camada de desenho do braço esticado, na frente das outras barracas
    public const int FrontZIndex = 20;

    /// <summary>Mão aberta, para quando está parada. A ponta dos dedos fica no topo da imagem.</summary>
    [Export] public Texture2D OpenHand { get; private set; }

    /// <summary>Mão fechada, para quando segura a comida. Precisa ter o tamanho da mão aberta.</summary>
    [Export] public Texture2D ClosedHand { get; private set; }

    /// <summary>Ligado, é uma mão esquerda: as imagens têm o dedão na direita, e o punho fica do outro lado.</summary>
    [Export] public bool IsLeftHand { get; private set; }

    /// <summary>Uma linha da manga, com 1 pixel de altura. É repetida do punho até a borda de baixo, e dá as cores do braço esticado.</summary>
    [Export] public Texture2D Sleeve { get; private set; }

    /// <summary>Onde a ponta dos dedos fica quando a mão está parada.</summary>
    [Export] public Vector2 RestPosition { get; private set; } = new(23f, 47f);

    /// <summary>O mesmo, num braço do Três braços, quando a barraca já tem a segunda mão e o lugar dele está ocupado.</summary>
    [Export] public Vector2 CrowdedRestPosition { get; private set; } = new(23f, 47f);

    /// <summary>Bandeja, para quando leva duas comidas de uma vez.</summary>
    [Export] public Texture2D Tray { get; private set; }

    /// <summary>Altura em que o braço some atrás do visor de dinheiro.</summary>
    [Export] public float BaseY { get; private set; } = 79f;

    /// <summary>Tempo mínimo que a mão leva até a comida, em segundos.</summary>
    [Export] public float ReachDuration { get; private set; } = 0.3f;

    /// <summary>Velocidade da mão quando o braço se estica para fora da janela, em pixels da barraca por segundo.</summary>
    [Export] public float StretchSpeed { get; private set; } = 175f;

    /// <summary>Tempo máximo de um caminho para fora da janela, em segundos, por mais longe que a comida esteja.</summary>
    [Export] public float MaxStretchDuration { get; private set; } = 3f;

    /// <summary>Tempo entre um aperto e outro no Botão de dinheiro, em segundos.</summary>
    [Export] public float PressInterval { get; private set; } = 0.5f;

    // Quanto a mão levanta entre um aperto e outro, em pixels, e o tempo máximo para chegar no botão, em segundos
    private const float PressLift = 16f;
    private const float MaxPressReach = 1f;

    // Quanto a mão cobre da comida, em pixels
    private const float GripHeight = 13f;

    // Quanto a base do braço acompanha a mão para os lados: 0 fica parada, 1 deixa o braço reto
    private const float BaseFollow = 0.6f;

    // Rapidez com que ela volta para o descanso
    private const float ReturnSharpness = 9f;

    // Velocidade do sobe e desce de 1 pixel quando está parada, em radianos por segundo
    private const float BobSpeed = 2f;

    // Distância entre os pedaços do braço esticado, em pixels
    private const float ArmStep = 2f;

    // Rapidez com que a mão vai para baixo da bandeja, e distância entre as comidas em que ela aparece, em pixels
    private const float TraySharpness = 16f;
    private const float TrayDistance = 52f;

    // Diz se o lugar de descanso é o de quando há mais uma mão na barraca
    public bool IsCrowded { get; set; }

    // Velocidade dos movimentos: 2 é o dobro
    public float Speed { get; set; } = 1f;

    // Tempo que a mão leva até uma comida do balcão, já com a velocidade
    public float CurrentReachDuration => ReachDuration / Speed;

    // Diz se a mão já chegou na comida que foi buscar
    public bool HasArrived => _food != null && _reachTime >= _reachDuration;

    // Diz se está levando uma comida
    public bool IsCarrying => _isCarrying;

    private FoodStore _store;
    private Control _area;
    private Food _food;
    private Food _second;

    // Quanto ainda falta para a mão chegar debaixo da bandeja
    private Vector2 _trayOffset;
    private MoneyButton _button;
    private float _pressTime;
    private Vector2 _tip;
    private Vector2 _reachStart;
    private float _reachDuration;
    private float _reachTime;
    private float _angle;
    private float _startAngle;
    private float _endAngle;
    private float _time;
    private bool _isCarrying;
    private Color _outline;
    private Color _light;
    private Color _fill;
    private Color _shade;

    // Lado do punho em relação ao meio da imagem: 1 na mão direita, -1 na esquerda
    private float Side => IsLeftHand ? -1f : 1f;

    // Onde ela descansa agora
    private Vector2 HomePosition => IsCrowded ? CrowdedRestPosition : RestPosition;

    // Diz se está com as duas comidas, já perto uma da outra
    private bool HasTray => _isCarrying && _second != null && _second.Position.DistanceTo(_food.Position) < TrayDistance;

    // Começa no descanso, e pega as cores do braço na imagem da manga
    public override void _Ready()
    {
        _store = GetNode<FoodStore>("../..");
        _area = GetParent<Control>();
        _tip = RestPosition;

        Image sleeve = Sleeve.GetImage();
        _outline = sleeve.GetPixel(0, 0);
        _light = sleeve.GetPixel(2, 0);
        _fill = sleeve.GetPixel(sleeve.GetWidth() / 2, 0);
        _shade = sleeve.GetPixel(sleeve.GetWidth() - 3, 0);
    }

    // Vai até a comida, acompanha ela ou volta para o descanso
    public override void _Process(double delta)
    {
        if (!Visible) return;

        _time += (float)delta;
        if (_food != null && (!IsInstanceValid(_food) || _isCarrying && !_food.IsCarried))
            Rest();

        if (_second != null && (!IsInstanceValid(_second) || !_second.IsCarried))
            _second = null;

        if (_button != null && (!IsInstanceValid(_button) || !_button.IsOpen))
            _button = null;

        if (_button != null)
            FollowButton((float)delta);
        else if (_food == null)
        {
            float weight = 1f - Mathf.Exp(-ReturnSharpness * Speed * (float)delta);
            _tip = _tip.Lerp(HomePosition, weight);
            _angle = Mathf.Abs(_angle) < 0.03f ? 0f : Mathf.Lerp(_angle, 0f, weight);
        }
        else if (_isCarrying && _second != null)
        {
            _trayOffset *= Mathf.Exp(-TraySharpness * Speed * (float)delta);
            _tip = GetTrayGrip() + _trayOffset;
        }
        else if (_isCarrying)
            _tip = GetGrip();
        else
        {
            _reachTime += (float)delta;
            float progress = Mathf.SmoothStep(0f, 1f, Mathf.Min(_reachTime / _reachDuration, 1f));
            _tip = _reachStart.Lerp(GetGrip(), progress);
            _angle = Mathf.Lerp(_startAngle, _endAngle, Mathf.Min(progress * 1.5f, 1f));
        }

        // Esticado, o braço sai da janela e passa na frente das outras barracas
        bool isStretched = _angle != 0f;
        _area.ClipContents = !isStretched;
        ZIndex = isStretched ? FrontZIndex : 0;
        QueueRedraw();
    }

    // Começa a ir até uma comida. Se ela estiver fora da janela, a mão vira para baixo no caminho
    public void ReachFor(Food food)
    {
        _food = food;
        _isCarrying = false;
        _reachStart = _tip;
        _reachTime = 0f;
        _startAngle = _angle;
        _endAngle = 0f;
        _reachDuration = CurrentReachDuration;
        if (!_store.IsOutside(food)) return;

        Vector2 target = _store.ToLocal(food.GlobalPosition);
        _endAngle = target.X < _tip.X ? -Mathf.Pi : Mathf.Pi;
        _reachDuration = GetStretchDuration(target, _tip, CurrentReachDuration * 2f);
    }

    // Vai até o Botão de dinheiro e fica apertando, até ele sumir. Não faz nada se já está nele
    public void Press(MoneyButton button)
    {
        if (_button == button) return;

        Rest();
        _button = button;
        Vector2 target = GetPressTarget();
        _reachStart = _tip;
        _reachTime = 0f;
        _pressTime = 0f;
        _startAngle = _angle;
        _endAngle = target.X < _tip.X ? -Mathf.Pi : Mathf.Pi;
        _reachDuration = Mathf.Min(GetStretchDuration(target, _tip, CurrentReachDuration * 2f), MaxPressReach);
    }

    // Leva a mão até em cima do botão e, lá, sobe e desce. Cada batida é um aperto
    private void FollowButton(float delta)
    {
        Vector2 target = GetPressTarget();
        _reachTime += delta;
        if (_reachTime < _reachDuration)
        {
            float progress = Mathf.SmoothStep(0f, 1f, _reachTime / _reachDuration);
            _tip = _reachStart.Lerp(target, progress);
            _angle = Mathf.Lerp(_startAngle, _endAngle, Mathf.Min(progress * 1.5f, 1f));
            return;
        }

        _angle = _endAngle;
        _pressTime += delta * Speed / PressInterval;
        if (_pressTime >= 1f)
        {
            _pressTime %= 1f;
            _button.PressBy(_store);
        }

        _tip = target + Vector2.Up * Mathf.Sin(_pressTime * Mathf.Pi) * PressLift;
    }

    // Lugar do botão em que esta mão bate, na posição dentro da barraca
    private Vector2 GetPressTarget()
    {
        return _store.ToLocal(_button.GetPressPoint(_store.GetIndex() + _area.GetIndex()));
    }

    // Segura a comida e acompanha ela até o destino. A second vai junto, numa bandeja, e pode ser nula
    public void Carry(Food second)
    {
        _isCarrying = true;
        _second = second;
        if (second != null)
            _trayOffset = _tip - GetTrayGrip();
    }

    // Larga o que estiver fazendo e volta para o descanso
    public void Rest()
    {
        _food = null;
        _second = null;
        _isCarrying = false;
    }

    // Tempo de um caminho entre dois pontos, conforme a distância, sem ficar abaixo do mínimo
    public float GetStretchDuration(Vector2 from, Vector2 to, float minimum)
    {
        return Mathf.Clamp(from.DistanceTo(to) / (StretchSpeed * Speed), minimum, Mathf.Max(MaxStretchDuration / Speed, minimum));
    }

    // Ponto onde ficam as pontas dos dedos debaixo da bandeja, no meio das duas comidas
    private Vector2 GetTrayGrip()
    {
        float bottom = Mathf.Max(GetBottom(_food), GetBottom(_second));
        return new Vector2((_food.Position.X + _second.Position.X) / 2f - Side, bottom + Tray.GetHeight() - 2f);
    }

    // Altura da parte de baixo de uma comida, na posição dentro da barraca
    private static float GetBottom(Food food)
    {
        return food.Position.Y + food.Data.Texture.GetHeight() * food.Scale.Y / 2f;
    }

    // Ponto onde ficam as pontas dos dedos: por baixo da comida ou, com a mão virada, por cima
    private Vector2 GetGrip()
    {
        float halfHeight = _food.Data.Texture.GetHeight() * _food.GlobalScale.Y / _store.GlobalScale.Y / 2f;
        Vector2 center = _store.ToLocal(_food.GlobalPosition);
        return _endAngle == 0f
            ? center + new Vector2(-Side, halfHeight - GripHeight)
            : center + new Vector2(Side, GripHeight - halfHeight);
    }

    // Desenha o braço e a mão por cima
    public override void _Draw()
    {
        Texture2D hand = HasArrived || _isCarrying ? ClosedHand : OpenHand;
        if (_angle == 0f)
            DrawStraight(hand);
        else
            DrawStretched(hand);
    }

    // Desenha o braço dentro da janela, linha por linha, sempre em pixels inteiros
    private void DrawStraight(Texture2D hand)
    {
        float bob = _food == null ? Mathf.Round(Mathf.Sin(_time * BobSpeed) * 0.9f) : 0f;
        Vector2 tip = _tip.Round() + Vector2.Down * bob;
        Vector2 handSize = hand.GetSize();

        float wristY = tip.Y + handSize.Y - 2f;
        float wristX = tip.X + 2f * Side;
        float baseX = Mathf.Lerp(HomePosition.X, tip.X, BaseFollow);
        for (float y = wristY; y < BaseY; y++)
        {
            float x = Mathf.Lerp(wristX, baseX, Mathf.SmoothStep(wristY, BaseY, y));
            DrawTexture(Sleeve, new Vector2(Mathf.Round(x - Sleeve.GetWidth() / 2f), y));
        }

        DrawTexture(hand, new Vector2(tip.X - Mathf.Floor(handSize.X / 2f), tip.Y));
        if (HasTray)
            DrawTexture(Tray, new Vector2(tip.X - Mathf.Floor(Tray.GetWidth() / 2f), tip.Y + 2f - Tray.GetHeight()));
    }

    // Desenha o braço de borracha: sai da base para cima, faz uma curva e chega na mão pelo punho
    private void DrawStretched(Texture2D hand)
    {
        Vector2 handSize = hand.GetSize();
        Vector2 back = Vector2.Down.Rotated(_angle);
        Vector2 wrist = _tip + new Vector2(Side, handSize.Y - 4f).Rotated(_angle);
        var start = new Vector2(HomePosition.X + Side, BaseY - Sleeve.GetWidth() / 2f);
        float bend = Mathf.Clamp(start.DistanceTo(wrist) * 0.45f, 8f, 110f);
        Vector2 startBend = start + Vector2.Up * bend;
        Vector2 endBend = wrist + back * bend;

        int count = Mathf.CeilToInt((start.DistanceTo(startBend) + startBend.DistanceTo(endBend) + endBend.DistanceTo(wrist)) / ArmStep);
        var points = new Vector2[count + 1];
        for (int i = 0; i <= count; i++)
            points[i] = start.BezierInterpolate(startBend, endBend, wrist, (float)i / count).Round();

        // Uma camada de cada vez, para o contorno de um pedaço não cobrir o vizinho
        foreach (Vector2 point in points)
            DrawDot(point, 7f, _outline);
        foreach (Vector2 point in points)
            DrawDot(point, 6f, _fill);
        for (int i = 1; i <= count; i++)
        {
            Vector2 side = (points[i] - points[i - 1]).Normalized().Orthogonal() * -4f;
            DrawRect(new Rect2((points[i] - side).Round() - Vector2.One, Vector2.One * 2f), _light);
            DrawRect(new Rect2((points[i] + side).Round() - Vector2.One, Vector2.One * 3f), _shade);
        }

        DrawSetTransform(_tip.Round(), _angle);
        DrawTexture(hand, new Vector2(-Mathf.Floor(handSize.X / 2f), 0f));
        DrawSetTransform(Vector2.Zero);
    }

    // Desenha um pedaço redondo do braço, com cantos em degraus
    private void DrawDot(Vector2 center, float radius, Color color)
    {
        for (float cut = 0f; cut <= 2f; cut++)
        {
            var half = new Vector2(radius - cut, radius - 2f + cut);
            DrawRect(new Rect2(center - half, half * 2f), color);
        }
    }
}
