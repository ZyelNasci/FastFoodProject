using Godot;

// Mini gerente: anda em cima do balcão de uma barraca, que rende mais enquanto ele está nela, e de tempo em tempo pula para outra.
// No terremoto ele cai no fim da tela, fica no chão até acabar e pula de volta para a mesma barraca.
// Quem escolhe para onde ele vai é o MiniManagerCrew
public partial class MiniManager : Node2D
{
    // Grupo com todos os mini gerentes da cena
    public const string GroupName = "MiniManagers";

    /// <summary>Quanto cada venda da barraca rende a mais com ele no balcão, sem as vantagens do prestígio: 0,1 é 10%.</summary>
    [Export(PropertyHint.Range, "0,1,0.01,or_greater")] public float BaseSaleBonus { get; private set; } = 0.1f;

    /// <summary>Tempo mínimo em cada barraca, em segundos.</summary>
    [Export(PropertyHint.Range, "1,600,1,or_greater")] public float MinStay { get; private set; } = 25f;

    /// <summary>Tempo máximo em cada barraca, em segundos.</summary>
    [Export(PropertyHint.Range, "1,600,1,or_greater")] public float MaxStay { get; private set; } = 50f;

    /// <summary>Velocidade ao andar, em pixels da barraca por segundo.</summary>
    [Export] public float WalkSpeed { get; private set; } = 16f;

    /// <summary>Até onde ele anda para cada lado, em pixels, a partir do meio do balcão.</summary>
    [Export] public float WalkLimit { get; private set; } = 58f;

    /// <summary>Velocidade do pulo entre as barracas, em pixels da tela por segundo.</summary>
    [Export] public float JumpSpeed { get; private set; } = 700f;

    // Quadros da imagem: parado, os dois passos e o pulo
    private const int IdleFrame = 0;
    private const int StepFrame = 1;
    private const int JumpFrame = 3;

    // Passos por segundo
    private const float StepRate = 6f;

    // Tempo mínimo e máximo de um pulo e das paradas entre uma caminhada e outra, em segundos
    private const float MinJumpTime = 0.6f;
    private const float MaxJumpTime = 1.4f;
    private const double MinPause = 1.0;
    private const double MaxPause = 4.0;

    // Altura do pulo, em relação à distância, e a altura mínima, em pixels da tela
    private const float JumpArc = 0.25f;
    private const float MinJumpHeight = 90f;

    // Tempo mínimo e máximo tremendo até ele cair, e quanto o terremoto ainda precisa durar para derrubar, em segundos
    private const double MinTossDelay = 0.4;
    private const double MaxTossDelay = 1.6;
    private const double MinQuakeLeft = 1.5;

    // Queda: gravidade e impulso para cima, em pixels da tela por segundo, quanto sobra em cada quique, e o quique mais fraco que ainda acontece
    private const float FallGravity = 1300f;
    private const float TossSpeed = 520f;
    private const float Bounciness = 0.35f;
    private const float MinBounceSpeed = 110f;

    // Do pé até o meio do corpo, e do meio até a lateral, em pixels da imagem. Deitado, ele fica apoiado de lado
    private const float BodyCenter = 12f;
    private const float BodySide = 5f;

    // Camada de desenho no pulo, na frente das barracas
    private const int JumpZIndex = 20;

    // Quanto ele rende agora, com as vantagens Leadership
    public float SaleBonus => BaseSaleBonus + _prestige.GetBonus(PerkType.ManagerIncome);

    // Barraca onde ele está ou para onde está pulando
    public FoodStore Store { get; private set; }

    // O que ele está fazendo
    private enum State { Walking, Jumping, Falling, Fallen }

    // Diz se ele está no balcão
    public bool IsWalking => _state == State.Walking;

    // Diz se ele está no ar, pulando para uma barraca
    public bool IsJumping => _state == State.Jumping;

    // Diz se o terremoto derrubou ele: está caindo ou já no chão
    public bool IsDown => _state is State.Falling or State.Fallen;

    // Lugar no fim da tela onde ele cai
    public float GroundX { get; private set; }

    // Metade do espaço que ele ocupa deitado no chão, em pixels da tela
    public Vector2 HalfSize => new Vector2(BodyCenter, BodySide) * Scale;

    // Quem escolhe a próxima barraca
    public MiniManagerCrew Crew { get; set; }

    private Sprite2D _sprite;
    private GameEventManager _events;
    private PrestigeManager _prestige;
    private State _state;
    private double _tossDelay;
    private Vector2 _fallCenter;
    private float _fallSpeed;
    private float _fallTime;
    private float _fallDuration;
    private float _fallTurn;
    private double _stay;
    private double _pause;
    private float _walkTo;
    private float _stepTime;
    private Vector2 _jumpStart;
    private Vector2 _jumpScale;
    private float _landingX;
    private float _jumpTime;
    private float _jumpDuration;

    // Prepara a imagem, que amassa a partir dos pés
    public override void _Ready()
    {
        _sprite = GetNode<Sprite2D>("Sprite2D");
        Juice.Of(_sprite).Pivot = Vector2.Zero;
        _events = GameEventManager.Find(GetTree());
        _prestige = GetNode<PrestigeManager>("/root/PrestigeManager");
        AddToGroup(GroupName);
        DrawTossDelay();
    }

    // Anda pelo balcão, segue o pulo ou a queda, ou espera no chão
    public override void _Process(double delta)
    {
        // A barraca pode sumir com ele no ar, no portal
        if (!IsInstanceValid(Store))
        {
            QueueFree();
            return;
        }

        bool isQuake = _events.IsActive(GameEvent.Earthquake);
        switch (_state)
        {
            case State.Jumping:
                FollowJump((float)delta);
                break;
            case State.Falling:
                FollowFall((float)delta);
                break;
            case State.Fallen when !isQuake:
                JumpTo(Store);
                break;
            case State.Walking:
                Walk((float)delta);
                if (isQuake)
                    HoldOn(delta);
                else
                    CountStay(delta);

                break;
        }
    }

    // Conta o tempo na barraca e, no fim, pula para outra
    private void CountStay(double delta)
    {
        _stay -= delta;
        if (_stay > 0) return;

        DrawStay();
        Crew.SendAway(this);
    }

    // Aguenta o tremor por um instante e cai. No fim do terremoto, ninguém mais cai
    private void HoldOn(double delta)
    {
        _tossDelay -= delta;
        if (_tossDelay > 0 || _events.GetRemaining(GameEvent.Earthquake) < MinQuakeLeft) return;

        DrawTossDelay();
        FallDown();
    }

    // Voa do balcão até um lugar livre no fim da tela. A barraca deixa de ganhar com ele até a volta
    private void FallDown()
    {
        _state = State.Falling;
        LeaveCounter();
        GroundX = Store.ChooseTossTarget(HalfSize);
        _jumpStart = GlobalPosition + Vector2.Up * BodyCenter * Scale.Y;
        _fallCenter = _jumpStart;
        _fallSpeed = -TossSpeed;
        _fallTime = 0f;

        // Tempo no ar até a primeira batida e em cada quique, para ele parar no lugar certo
        float impact = Mathf.Sqrt(TossSpeed * TossSpeed + 2f * FallGravity * Mathf.Max(GetGroundY() - _jumpStart.Y, 0f));
        _fallDuration = (TossSpeed + impact) / FallGravity;
        for (float bounce = impact * Bounciness; bounce >= MinBounceSpeed; bounce *= Bounciness)
            _fallDuration += 2f * bounce / FallGravity;

        // Dá uma volta inteira e termina deitado
        _fallTurn = (GroundX < _jumpStart.X ? -1f : 1f) * (Mathf.Tau + Mathf.Pi / 2f);
        SoundManager.Play(Sfx.Drop, 1.4f, -6f);
    }

    // Avança a queda, girando e quicando, até parar deitado
    private void FollowFall(float delta)
    {
        _fallTime += delta;
        float progress = Mathf.Min(_fallTime / _fallDuration, 1f);
        float ground = GetGroundY();
        _fallSpeed += FallGravity * delta;
        _fallCenter = new Vector2(Mathf.Lerp(_jumpStart.X, GroundX, progress), Mathf.Min(_fallCenter.Y + _fallSpeed * delta, ground));
        if (_fallCenter.Y >= ground && _fallSpeed > 0f)
            HitGround(ground);

        if (progress >= 1f)
        {
            _state = State.Fallen;
            _fallCenter.Y = ground;
        }

        // Gira em volta do meio do corpo, e não dos pés
        Rotation = _fallTurn * Mathf.Min(progress * 1.3f, 1f);
        GlobalPosition = _fallCenter + (Vector2.Down * BodyCenter * Scale.Y).Rotated(Rotation);
    }

    // Bate no chão com poeira e quica mais fraco
    private void HitGround(float ground)
    {
        float strength = Mathf.Clamp(_fallSpeed / 900f, 0f, 1f);
        _fallSpeed = _fallSpeed * Bounciness < MinBounceSpeed ? 0f : -_fallSpeed * Bounciness;
        if (strength < 0.1f) return;

        SoundManager.Play(Sfx.Land, 1.5f, Mathf.LinearToDb(strength) - 6f);
        PixelBurst.Play(GetParent(), BurstType.Dust, new Vector2(_fallCenter.X, ground + HalfSize.Y), strength, scale: Scale.X);
    }

    // Altura do meio do corpo com ele deitado no fim da tela
    private float GetGroundY()
    {
        return Screens.At(new Vector2(GroundX, _jumpStart.Y)).End.Y - HalfSize.Y;
    }

    // Sai do balcão para o ar, na frente das barracas
    private void LeaveCounter()
    {
        Reparent(GetTree().CurrentScene);
        ZIndex = JumpZIndex;
        _sprite.Frame = JumpFrame;
    }

    // Aparece no balcão de uma barraca
    public void Appear(FoodStore store)
    {
        Store = store;
        store.ManagerFloor.AddChild(this);
        Position = new Vector2(DrawPlace(), 0f);
        Juice.Of(_sprite).PopIn();
        Settle();
    }

    // Pula para uma barraca, do balcão ou do chão. A de antes já deixa de ganhar com ele
    public void JumpTo(FoodStore store)
    {
        if (_state is State.Jumping or State.Falling) return;

        // Do chão, primeiro ele fica de pé
        if (_state == State.Fallen)
        {
            Rotation = 0f;
            GlobalPosition = new Vector2(_fallCenter.X, _fallCenter.Y + HalfSize.Y);
        }

        Store = store;
        _state = State.Jumping;
        LeaveCounter();
        _landingX = DrawPlace();
        _jumpStart = GlobalPosition;
        _jumpScale = Scale;
        _jumpTime = 0f;

        float distance = _jumpStart.DistanceTo(GetLandingPoint());
        _jumpDuration = Mathf.Clamp(distance / JumpSpeed, MinJumpTime, MaxJumpTime);
        _sprite.FlipH = GetLandingPoint().X < _jumpStart.X;
        Juice.Of(_sprite).Squash(-0.3f);
        PixelBurst.Play(GetParent(), BurstType.Dust, _jumpStart, 0.4f, scale: Scale.X);
    }

    // Move num arco até o balcão, que pode estar sendo arrastado
    private void FollowJump(float delta)
    {
        _jumpTime += delta;
        float progress = Mathf.Min(_jumpTime / _jumpDuration, 1f);
        Vector2 end = GetLandingPoint();
        float height = Mathf.Max(_jumpStart.DistanceTo(end) * JumpArc, MinJumpHeight);
        GlobalPosition = _jumpStart.Lerp(end, progress) + Vector2.Up * Mathf.Sin(progress * Mathf.Pi) * height;
        Scale = _jumpScale.Lerp(Store.Scale, progress);
        if (progress >= 1f)
            Land();
    }

    // Chega no balcão, que passa a render mais
    private void Land()
    {
        _state = State.Walking;
        ZIndex = 0;
        Reparent(Store.ManagerFloor);
        Transform = new Transform2D(0f, new Vector2(_landingX, 0f));
        Juice.Of(_sprite).Squash(0.35f);
        Store.WelcomeManager(this, _landingX);
        Settle();
    }

    // Começa a contar o tempo na barraca, parado por um instante
    private void Settle()
    {
        _sprite.Frame = IdleFrame;
        _walkTo = Position.X;
        _pause = MinPause;
        DrawStay();
    }

    // Vai de um lugar a outro do balcão, com paradas
    private void Walk(float delta)
    {
        if (_pause > 0)
        {
            _pause -= delta;
            if (_pause <= 0)
                _walkTo = DrawPlace();

            return;
        }

        float x = Mathf.MoveToward(Position.X, _walkTo, WalkSpeed * delta);
        _stepTime += delta * StepRate;
        _sprite.FlipH = _walkTo < Position.X;
        _sprite.Frame = StepFrame + (int)_stepTime % 2;
        Position = new Vector2(x, 0f);
        if (x != _walkTo) return;

        _sprite.Frame = IdleFrame;
        _pause = GD.RandRange(MinPause, MaxPause);
    }

    // Onde os pés dele vão pousar, na tela
    private Vector2 GetLandingPoint()
    {
        return Store.ManagerFloor.ToGlobal(new Vector2(_landingX, 0f));
    }

    // Sorteia um lugar do balcão
    private float DrawPlace()
    {
        return Mathf.Round((float)GD.RandRange(-WalkLimit, WalkLimit));
    }

    // Sorteia quanto tempo ele aguenta o próximo terremoto
    private void DrawTossDelay()
    {
        _tossDelay = GD.RandRange(MinTossDelay, MaxTossDelay);
    }

    // Sorteia quanto tempo ele fica
    private void DrawStay()
    {
        _stay = GD.RandRange((double)MinStay, MaxStay);
    }
}
