using Godot;

// Faz o objeto pai (um Draggable) cair até uma superfície ou até a borda de baixo da tela.
// Arremessado, ele voa num arco, quica nas paredes e no chão e desliza até parar
public partial class FallBehaviour : Node
{
    // Avisa onde o objeto parou. O ground é nulo quando ele parou na borda da tela
    [Signal] public delegate void LandedEventHandler(Node2D ground);

    // Avisa que ele bateu em algo no meio de um arremesso, e com que velocidade
    [Signal] public delegate void BouncedEventHandler(float speed);

    /// <summary>Aceleração da queda, em pixels por segundo ao quadrado.</summary>
    [Export] public float Acceleration { get; private set; } = 500f;

    /// <summary>Aceleração da queda de algo arremessado, em pixels por segundo ao quadrado.</summary>
    [Export] public float ThrowGravity { get; private set; } = 1300f;

    /// <summary>Quanto da velocidade sobra num quique no chão, de 0 a 1.</summary>
    [Export(PropertyHint.Range, "0,0.9,0.05")] public float Bounciness { get; private set; } = 0.35f;

    /// <summary>Quanto da velocidade sobra ao bater numa lateral ou no alto da tela, de 0 a 1.</summary>
    [Export(PropertyHint.Range, "0,0.9,0.05")] public float WallBounciness { get; private set; } = 0.5f;

    /// <summary>Quanto da velocidade para o lado sobra a cada batida no chão, de 0 a 1.</summary>
    [Export(PropertyHint.Range, "0.1,1,0.05")] public float Grip { get; private set; } = 0.7f;

    /// <summary>Rapidez com que ele perde velocidade ao deslizar, em pixels por segundo ao quadrado.</summary>
    [Export] public float Friction { get; private set; } = 1400f;

    // Quique mais fraco que ainda acontece, em pixels por segundo. Abaixo dele, só desliza
    private const float MinBounceSpeed = 110f;

    // Distância embaixo do objeto em que ainda conta como apoiado, em pixels
    private const float SupportReach = 2f;

    // Velocidade atual da queda, em pixels por segundo
    public float Speed { get; private set; }

    // Diz se ainda está caindo
    public bool IsFalling => _isFalling;

    // Diz se foi arremessado e ainda não parou
    public bool IsFlying { get; private set; }

    // Velocidade para o lado durante um arremesso, em pixels por segundo
    public float SideSpeed { get; private set; }

    // Onde um arremesso com alvo vai parar, na horizontal. Nulo nos outros
    public float? TargetX { get; private set; }

    // Velocidade em que ele bateu no último pouso
    public float LandingSpeed { get; private set; }

    private Draggable _body;
    private CollisionShape2D _collision;
    private bool _isFalling = true;
    private bool _isSliding;

    // Monitor onde o objeto está
    private Rect2 Screen => Screens.At(_body.GlobalPosition);

    // Altura do objeto encostado no fim da tela
    private float BottomLimit => Screen.End.Y - _body.HalfSize.Y;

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

        if (_isSliding)
            Slide((float)delta);
        else if (IsFlying)
            Fly((float)delta);
        else
        {
            Speed += Acceleration * (float)delta;
            Fall(Speed * (float)delta);
        }
    }

    // Começa uma queda nova, do zero. Também serve para reavaliar o apoio depois de mudar o tamanho
    public void StartFalling()
    {
        Stop();
        _isFalling = true;
    }

    // Solta com uma velocidade. Ele pode parar num balcão ou no fim da tela
    public void Throw(Vector2 velocity)
    {
        Launch(velocity);

        // Solto já encostado num balcão, sem estar subindo: vai para cima dele, para não atravessar
        if (velocity.Y < -MinBounceSpeed || FindGround(0f) == null) return;

        ClimbGround();
        HitGround();
    }

    // Arremessa para cima, com a velocidade para o lado certa para parar num lugar do fim da tela, já contando os quiques.
    // Passa na frente de tudo, sem encostar em nenhum balcão
    public void ThrowTo(float targetX, float upSpeed)
    {
        Launch(new Vector2(0f, -upSpeed));
        TargetX = targetX;

        float height = Mathf.Max(BottomLimit - _body.GlobalPosition.Y, 0f);
        float impact = Mathf.Sqrt(upSpeed * upSpeed + 2f * ThrowGravity * height);
        AimSide((upSpeed + impact) / ThrowGravity, impact);
    }

    // Começa a voar
    private void Launch(Vector2 velocity)
    {
        Stop();
        Speed = velocity.Y;
        SideSpeed = velocity.X;
        IsFlying = true;
        _isFalling = true;
    }

    // Vai para cima da superfície em que está encostado, porque o CastMotion ignora o que já está encostado
    private void ClimbGround()
    {
        float height = _body.HalfSize.Y * 2f;
        MoveTo(_body.GlobalPosition.Y - height + height * CastDown(-height, height)[0]);
    }

    // Interrompe a queda
    private void StopFalling()
    {
        Stop();
        _isFalling = false;
    }

    // Zera o movimento
    private void Stop()
    {
        Speed = 0f;
        SideSpeed = 0f;
        TargetX = null;
        IsFlying = false;
        _isSliding = false;
    }

    // Escolhe a velocidade para o lado que leva até o alvo. O airTime é o tempo até a próxima batida no chão, e o impact, a velocidade dela.
    // Soma o caminho no ar, em cada quique e no deslize do fim
    private void AimSide(float airTime, float impact)
    {
        float kept = Grip;
        float time = airTime;
        for (float bounce = impact * Bounciness; bounce >= MinBounceSpeed; bounce *= Bounciness)
        {
            time += kept * 2f * bounce / ThrowGravity;
            kept *= Grip;
        }

        // O deslize depende do quadrado da velocidade, então é uma conta de segundo grau
        float distance = TargetX.Value - _body.GlobalPosition.X;
        float slide = kept * kept / (2f * Friction);
        float speed = (Mathf.Sqrt(time * time + 4f * slide * Mathf.Abs(distance)) - time) / (2f * slide);
        SideSpeed = speed * Mathf.Sign(distance);
    }

    // Avança um passo do arremesso
    private void Fly(float step)
    {
        Speed += ThrowGravity * step;
        MoveSide(SideSpeed * step);

        float y = _body.GlobalPosition.Y;
        float distance = Speed * step;
        float topLimit = Screen.Position.Y + _body.HalfSize.Y;
        if (TargetX == null && Speed < 0f && y + distance < topLimit)
        {
            MoveTo(topLimit);
            EmitSignal(SignalName.Bounced, -Speed);
            Speed *= -WallBounciness;
            return;
        }

        // Só bate num balcão vindo de cima. Subindo ou entrando pelo lado, passa na frente dele
        float[] cast = TargetX == null && Speed > 0f ? CastDown(0f, distance) : new[] { 1f, 1f };
        float nextY = y + distance * cast[0];
        if (nextY < BottomLimit && cast[1] >= 1f)
        {
            MoveTo(nextY);
            return;
        }

        MoveTo(Mathf.Min(nextY, BottomLimit));
        HitGround();
    }

    // Bate no chão: quica mais fraco ou, sem força para isso, começa a deslizar
    private void HitGround()
    {
        float bounce = Speed * Bounciness;
        EmitSignal(SignalName.Bounced, Speed);
        SideSpeed *= Grip;
        _isSliding = bounce < MinBounceSpeed;
        Speed = _isSliding ? 0f : -bounce;
        if (TargetX == null) return;

        // Acerta a mira, para os arredondamentos do caminho não se somarem
        float distance = TargetX.Value - _body.GlobalPosition.X;
        if (_isSliding)
            SideSpeed = Mathf.Sqrt(2f * Friction * Mathf.Abs(distance)) * Mathf.Sign(distance);
        else
            AimSide(2f * bounce / ThrowGravity, bounce);
    }

    // Desliza no chão até parar. Se passar da ponta do balcão, volta a cair
    private void Slide(float step)
    {
        float slower = Mathf.MoveToward(SideSpeed, 0f, Friction * step);
        MoveSide((SideSpeed + slower) / 2f * step);
        SideSpeed = slower;

        float y = _body.GlobalPosition.Y;
        Node2D ground = y >= BottomLimit - SupportReach ? null : FindGround(SupportReach);
        if (ground == null && y < BottomLimit - SupportReach)
            _isSliding = false;
        else if (SideSpeed == 0f)
            Land(y, ground);
    }

    // Anda para o lado e quica nas laterais da tela
    private void MoveSide(float distance)
    {
        Rect2 screen = Screen;
        float min = screen.Position.X + _body.HalfSize.X;
        float max = Mathf.Max(screen.End.X - _body.HalfSize.X, min);
        float x = _body.GlobalPosition.X + distance;
        if (x < min && SideSpeed < 0f || x > max && SideSpeed > 0f)
        {
            EmitSignal(SignalName.Bounced, Mathf.Abs(SideSpeed));
            SideSpeed *= -WallBounciness;
        }

        _body.GlobalPosition = new Vector2(Mathf.Clamp(x, min, max), _body.GlobalPosition.Y);
    }

    // Desce a distância pedida, parando antes se encontrar uma superfície ou o fim da tela
    private void Fall(float distance)
    {
        float y = _body.GlobalPosition.Y;

        // Solta já encostada numa superfície: vai para cima dela
        Node2D touching = FindGround(0f);
        if (touching != null)
        {
            ClimbGround();
            Land(_body.GlobalPosition.Y, touching);
            return;
        }

        float[] cast = CastDown(0f, distance);
        float nextY = y + distance * cast[0];

        if (nextY >= BottomLimit)
            Land(BottomLimit, null);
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
