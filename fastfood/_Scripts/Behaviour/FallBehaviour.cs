using Godot;

// Faz o objeto pai (um Draggable) cair até uma superfície ou até a borda de baixo da tela
public partial class FallBehaviour : Node
{
    // Avisa onde o objeto parou. O ground é nulo quando ele parou na borda da tela
    [Signal] public delegate void LandedEventHandler(Node2D ground);

    /// <summary>Aceleração da queda, em pixels por segundo ao quadrado.</summary>
    [Export] public float Acceleration { get; private set; } = 500f;

    // Velocidade atual da queda, em pixels por segundo
    public float Speed { get; private set; }

    // Diz se ainda está caindo
    public bool IsFalling => _isFalling;

    // Diz se foi arremessado e ainda não chegou no fim da tela
    public bool IsFlying { get; private set; }

    // Velocidade em que ele bateu no último pouso
    public float LandingSpeed { get; private set; }

    private Draggable _body;
    private CollisionShape2D _collision;
    private bool _isFalling = true;
    private float _sideSpeed;
    private float _flightTime;

    // Guarda o objeto pai e passa a acompanhar o arrasto dele
    public override void _Ready()
    {
        _body = GetParent<Draggable>();
        _collision = _body.GetNode<CollisionShape2D>("CollisionShape2D");
        _body.DragStarted += StopFalling;
        _body.DragEnded += StartFalling;
    }

    // Passa a acompanhar o tamanho da tela
    public override void _EnterTree()
    {
        GetViewport().SizeChanged += StartFalling;
    }

    // Deixa de acompanhar o tamanho da tela
    public override void _ExitTree()
    {
        GetViewport().SizeChanged -= StartFalling;
    }

    // Aplica a queda a cada passo da física
    public override void _PhysicsProcess(double delta)
    {
        if (!_isFalling || _body.IsDragging) return;

        Speed += Acceleration * (float)delta;
        if (IsFlying)
        {
            Fly((float)delta);
            return;
        }

        Fall(Speed * (float)delta);
    }

    // Começa uma queda nova, do zero. Também serve para reavaliar o apoio depois de mudar o tamanho
    public void StartFalling()
    {
        Speed = 0f;
        IsFlying = false;
        _isFalling = true;
    }

    // Arremessa: vai para o lado durante o tempo pedido, em segundos, e depois cai reto. Só para no fim da tela, sem encostar em nenhum balcão
    public void Launch(Vector2 velocity, float duration)
    {
        Speed = velocity.Y;
        _sideSpeed = velocity.X;
        _flightTime = duration;
        IsFlying = true;
        _isFalling = true;
    }

    // Interrompe a queda
    private void StopFalling()
    {
        Speed = 0f;
        IsFlying = false;
        _isFalling = false;
    }

    // Avança um passo do arremesso, sem passar do fim da tela
    private void Fly(float step)
    {
        float sideStep = Mathf.Min(step, _flightTime);
        _flightTime -= sideStep;
        _body.GlobalPosition += new Vector2(_sideSpeed * sideStep, Speed * step);

        float bottomLimit = _body.GetViewportRect().Size.Y - _body.HalfSize.Y;
        if (_body.GlobalPosition.Y >= bottomLimit)
            Land(bottomLimit, null);
    }

    // Desce a distância pedida, parando antes se encontrar uma superfície ou o fim da tela
    private void Fall(float distance)
    {
        float y = _body.GlobalPosition.Y;

        // Solta já encostada numa superfície: vai para cima dela, porque o CastMotion ignora o que já está encostado
        Node2D touching = FindGround(0f);
        if (touching != null)
        {
            float height = _body.HalfSize.Y * 2f;
            Land(y - height + height * CastDown(-height, height)[0], touching);
            return;
        }

        float[] cast = CastDown(0f, distance);
        float bottomLimit = _body.GetViewportRect().Size.Y - _body.HalfSize.Y;
        float nextY = y + distance * cast[0];

        if (nextY >= bottomLimit)
            Land(bottomLimit, null);
        else if (cast[1] < 1f)
            Land(nextY, FindGround(distance * cast[1]));
        else
            MoveTo(nextY);
    }

    // Testa uma descida a partir da altura atual mais o offset.
    // Devolve quanto do caminho está livre e em que ponto ele bate (1 = não bate)
    private float[] CastDown(float offset, float distance)
    {
        PhysicsShapeQueryParameters2D query = CreateQuery(offset);
        query.Motion = Vector2.Down * distance;
        return _body.GetWorld2D().DirectSpaceState.CastMotion(query);
    }

    // Devolve a superfície encostada no objeto, na altura atual mais o offset, ou nulo
    private Node2D FindGround(float offset)
    {
        var hits = _body.GetWorld2D().DirectSpaceState.IntersectShape(CreateQuery(offset), 1);
        return hits.Count > 0 ? hits[0]["collider"].As<Node2D>() : null;
    }

    // Monta a consulta de física com a forma do objeto, deslocada na vertical
    private PhysicsShapeQueryParameters2D CreateQuery(float offset)
    {
        return new PhysicsShapeQueryParameters2D
        {
            Shape = _collision.Shape,
            Transform = _collision.GlobalTransform.Translated(Vector2.Down * offset),
            CollisionMask = PhysicsLayers.Ground,
            CollideWithBodies = true,
            CollideWithAreas = false
        };
    }

    // Para o objeto na altura pedida e avisa onde ele pousou
    private void Land(float y, Node2D ground)
    {
        MoveTo(y);
        LandingSpeed = Speed;
        StopFalling();
        EmitSignal(SignalName.Landed, ground);
    }

    // Muda só a altura do objeto
    private void MoveTo(float y)
    {
        _body.GlobalPosition = new Vector2(_body.GlobalPosition.X, y);
    }
}
