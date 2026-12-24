using Godot;

// Deforma só o desenho de um nó, com molas: pulos, amassadas, giros e tremidas.
// A posição, o tamanho e a área de clique do nó não mudam, então nenhuma regra do jogo percebe.
// Use Juice.Of(nó). Parado, não gasta processamento
public partial class Juice : Node
{
    private const string NodeName = "Juice";

    // Força e freio de cada mola
    private const float ScaleStiffness = 380f;
    private const float BouncyDamping = 15f;
    private const float CalmDamping = 32f;
    private const float RotationStiffness = 260f;
    private const float RotationDamping = 11f;
    private const float OffsetStiffness = 900f;
    private const float OffsetDamping = 15f;

    // Passo máximo da conta das molas, para elas não explodirem com o jogo lento
    private const float MaxStep = 1f / 120f;
    private const float MaxDelta = 0.05f;

    // Menor escala desenhada. Zero deixaria o desenho sem volta
    private const float MinScale = 0.001f;

    // Ponto que fica parado nas deformações, dentro do nó. Nulo usa o centro
    public Vector2? Pivot { get; set; }

    // Calmo, o nó cresce e encolhe quase sem passar do tamanho certo. Bom para o que não pode sair de uma janela
    public bool IsCalm { get; set; }

    private CanvasItem _target;
    private Vector2 _scale = Vector2.One;
    private Vector2 _scaleSpeed;
    private Vector2 _targetScale = Vector2.One;
    private float _rotation;
    private float _rotationSpeed;
    private float _targetRotation;
    private Vector2 _offset;
    private Vector2 _offsetSpeed;
    private Vector2 _targetOffset;
    private float _delay;
    private Tween _flash;

    // Devolve o Juice de um nó, criando na primeira vez
    public static Juice Of(CanvasItem target)
    {
        var juice = target.GetNodeOrNull<Juice>(NodeName);
        if (juice != null) return juice;

        juice = new Juice { Name = NodeName, _target = target, ProcessMode = ProcessModeEnum.Always };
        target.AddChild(juice);
        return juice;
    }

    // Começa parado
    public override void _Ready()
    {
        if (IsAtRest())
            SetProcess(false);
    }

    // Avança as molas e redesenha o nó no lugar novo
    public override void _Process(double delta)
    {
        if (_delay > 0f)
        {
            _delay -= (float)delta;
            Apply();
            return;
        }

        float remaining = Mathf.Min((float)delta, MaxDelta);
        while (remaining > 0f)
        {
            float step = Mathf.Min(remaining, MaxStep);
            Advance(step);
            remaining -= step;
        }

        if (IsAtRest())
            Rest();
        else
            Apply();
    }

    // Tamanho em que o nó fica até ser mudado de novo. 1 é o normal
    public void HoldScale(Vector2 scale)
    {
        if (_targetScale == scale) return;

        _targetScale = scale;
        SetProcess(true);
    }

    // Inclinação em que o nó fica até ser mudada de novo, em radianos
    public void HoldRotation(float rotation)
    {
        if (_targetRotation == rotation) return;

        _targetRotation = rotation;
        SetProcess(true);
    }

    // Deslocamento em que o nó fica até ser mudado de novo, em pixels do nó
    public void HoldOffset(Vector2 offset)
    {
        if (_targetOffset == offset) return;

        _targetOffset = offset;
        SetProcess(true);
    }

    // Cresce de repente e volta balançando. Com valor negativo, encolhe
    public void Punch(float strength)
    {
        Stretch(new Vector2(strength, strength));
    }

    // Amassa: alarga e abaixa, e volta balançando. Com valor negativo, estica para cima
    public void Squash(float strength)
    {
        Stretch(new Vector2(strength, -strength));
    }

    // Muda o tamanho de repente, em cada direção, e volta balançando
    public void Stretch(Vector2 amount)
    {
        _scale += amount;
        SetProcess(true);
    }

    // Gira de repente, em radianos, e volta balançando
    public void Twist(float angle)
    {
        _rotation += angle;
        SetProcess(true);
    }

    // Desloca de repente, em pixels do nó, e volta tremendo
    public void Shake(Vector2 offset)
    {
        _offset += offset;
        SetProcess(true);
    }

    // Aparece crescendo a partir de um tamanho. O delay segura o começo, em segundos
    public void PopIn(float delay = 0f, float from = 0f)
    {
        GrowFrom(new Vector2(from, from), delay);
    }

    // Começa num tamanho e vai até o normal. O delay segura o começo, em segundos
    public void GrowFrom(Vector2 scale, float delay = 0f)
    {
        _scale = scale;
        _scaleSpeed = Vector2.Zero;
        _delay = delay;
        Apply();
        SetProcess(true);
    }

    // Clareia o nó por um instante
    public void Flash(float brightness = 1.4f, float duration = 0.25f)
    {
        _flash?.Kill();
        _target.Modulate = new Color(brightness, brightness, brightness);
        _flash = CreateTween();
        _flash.TweenProperty(_target, "modulate", Colors.White, duration);
    }

    // Anda um passo com as três molas
    private void Advance(float step)
    {
        float scaleDamping = IsCalm ? CalmDamping : BouncyDamping;
        _scaleSpeed += ((_targetScale - _scale) * ScaleStiffness - _scaleSpeed * scaleDamping) * step;
        _scale += _scaleSpeed * step;
        _rotationSpeed += ((_targetRotation - _rotation) * RotationStiffness - _rotationSpeed * RotationDamping) * step;
        _rotation += _rotationSpeed * step;
        _offsetSpeed += ((_targetOffset - _offset) * OffsetStiffness - _offsetSpeed * OffsetDamping) * step;
        _offset += _offsetSpeed * step;
    }

    // Diz se tudo voltou ao normal e parou
    private bool IsAtRest()
    {
        return _delay <= 0f
            && _targetScale == Vector2.One && _targetRotation == 0f && _targetOffset == Vector2.Zero
            && _scale.DistanceTo(Vector2.One) < 0.002f && _scaleSpeed.Length() < 0.02f
            && Mathf.Abs(_rotation) < 0.001f && Mathf.Abs(_rotationSpeed) < 0.01f
            && _offset.Length() < 0.05f && _offsetSpeed.Length() < 0.5f;
    }

    // Devolve o desenho ao lugar exato e para de processar
    private void Rest()
    {
        _scale = Vector2.One;
        _scaleSpeed = Vector2.Zero;
        _rotation = 0f;
        _rotationSpeed = 0f;
        _offset = Vector2.Zero;
        _offsetSpeed = Vector2.Zero;
        RenderingServer.CanvasItemSetTransform(_target.GetCanvasItem(), GetBaseTransform());
        SetProcess(false);
    }

    // Muda só o desenho, direto no servidor de imagem. O nó continua com a posição e o tamanho dele
    private void Apply()
    {
        Vector2 pivot = Pivot ?? (_target is Control control ? control.Size / 2f : Vector2.Zero);
        var deform = new Transform2D(_rotation, _scale.Max(new Vector2(MinScale, MinScale)), 0f, pivot + _offset);
        RenderingServer.CanvasItemSetTransform(_target.GetCanvasItem(), GetBaseTransform() * deform.TranslatedLocal(-pivot));
    }

    // Lugar normal do nó, sem deformação. Os controles ficam em pixels inteiros, como o Godot faz
    private Transform2D GetBaseTransform()
    {
        Transform2D transform = _target.GetTransform();
        if (_target is Control)
            transform.Origin = transform.Origin.Round();

        return transform;
    }
}
