using Godot;

// Base das janelas flutuantes: dá para arrastar, trocar de tamanho, e o lugar e o tamanho ficam salvos
public partial class FloatingWindow : Draggable
{
    private const string PositionKey = "position";
    private const string SizeKey = "size";

    // Cor do contorno das molduras
    private static readonly Color RimColor = new("2a1420");

    // Avisa que o tamanho mudou
    [Signal] public delegate void ResizedEventHandler();

    // Avisa que uma janela foi colada nesta, ou saiu
    [Signal] public delegate void AttachedChangedEventHandler();

    /// <summary>Tamanhos que a janela pode ter.</summary>
    [Export] public WindowSettings WindowSettings { get; private set; }

    /// <summary>Nome desta janela no save. Precisa ser diferente para cada janela. As janelas coladas não usam.</summary>
    [Export] public string SaveId { get; set; } = "";

    /// <summary>Tamanho em que a janela aparece na primeira vez: 0 é o menor.</summary>
    [Export(PropertyHint.Range, "0,2,1,or_greater")] public int DefaultSizeIndex { get; private set; }

    /// <summary>Menor tamanho que a janela pode ter: 0 é o menor da lista.</summary>
    [Export(PropertyHint.Range, "0,2,1,or_greater")] public int MinSizeIndex { get; private set; }

    // Posição do tamanho atual na lista de tamanhos
    public int SizeIndex { get; private set; }

    // Janela colada nesta, ou nulo
    public AttachedWindow Attached { get; private set; }

    // Metade do tamanho da janela na tela, com o contorno extra
    public override Vector2 HalfSize => base.HalfSize + Vector2.One * GetRim(Scale.X);

    // Parte da janela que se vê na tela, sem as bordas vazias da imagem e com o contorno extra
    public Rect2 VisibleRect => new Rect2(GlobalPosition - base.HalfSize + _visibleArea.Position * Scale, _visibleArea.Size * Scale).Grow(GetRim(Scale.X));

    protected SaveManager SaveManager { get; private set; }

    // Seção desta janela no save
    protected string SaveSection => "window_" + SaveId;

    // Diz se o lugar e o tamanho ficam salvos
    protected virtual bool RemembersPlace => true;

    // Diz se o jogador está arrastando esta janela, ou a que está colada nela
    protected bool IsBeingMoved => IsDragging || Attached is { IsDragging: true };

    // Diz se a janela está aberta
    public virtual bool IsOpen => true;

    // A janela inteira balança, com tudo que tem dentro
    protected override CanvasItem JuiceTarget => this;

    // Duas janelas coladas não se inclinam, para não parecerem soltas uma da outra
    protected override float MaxLean => Attached == null ? 0.03f : 0f;

    private Rect2 _visibleArea;

    // Volta para o lugar e o tamanho salvos
    public override void _Ready()
    {
        base._Ready();
        _visibleArea = Sprite.Texture.GetImage().GetUsedRect();
        if (!RemembersPlace) return;

        if (SaveId == "")
            GD.PushError($"A janela '{Name}' está sem SaveId.");

        int savedSize = SaveManager.Data.GetValue(SaveSection, SizeKey, DefaultSizeIndex).AsInt32();
        SetSizeIndex(Mathf.Clamp(savedSize, MinSizeIndex, WindowSettings.Scales.Length - 1));
        DragTo(SaveManager.Data.GetValue(SaveSection, PositionKey, GlobalPosition).AsVector2());
    }

    // Desenha o contorno extra atrás da janela, com os cantos arredondados iguais aos da imagem
    public override void _Draw()
    {
        float rim = GetRim(Scale.X) / Scale.X;
        if (rim <= 0f) return;

        Rect2 area = new(_visibleArea.Position - Sprite.Texture.GetSize() / 2f, _visibleArea.Size);
        DrawRect(area.GrowIndividual(-3f, 0f, -3f, 0f).Grow(rim), RimColor);
        DrawRect(area.Grow(-1f).Grow(rim), RimColor);
        DrawRect(area.GrowIndividual(0f, -3f, 0f, -3f).Grow(rim), RimColor);
    }

    // Passa a participar do save
    public override void _EnterTree()
    {
        SaveManager = GetNode<SaveManager>("/root/SaveManager");
        SaveManager.Saving += WriteSave;
    }

    // Deixa de participar do save
    public override void _ExitTree()
    {
        SaveManager.Saving -= WriteSave;
    }

    // Ao pegar a janela, a que está colada também vem para a frente
    public override void StartDragging()
    {
        base.StartDragging();
        Attached?.MoveToFront();
        SoundManager.Play(Sfx.Grab, 0.75f, -6f);
        Juice.Pivot = null;
        Juice.Punch(0.02f);
    }

    // Salva o lugar novo ao terminar o arrasto
    public override void StopDragging()
    {
        base.StopDragging();
        SaveManager.RequestSave();
        SoundManager.Play(Sfx.Drop, 0.75f, -6f);
        Juice.Squash(0.02f);
    }

    // Move a janela e leva junto a que está colada
    public override void DragTo(Vector2 target)
    {
        base.DragTo(Attached?.MakeRoom(target) ?? target);

        // O canto fica sempre num pixel inteiro, para os espaços entre as janelas saírem iguais
        Vector2 half = base.HalfSize;
        GlobalPosition = (GlobalPosition - half).Round() + half;
        Attached?.FollowHost();
    }

    // Troca a janela colada nesta. Só a própria AttachedWindow deve usar
    public void SetAttached(AttachedWindow window)
    {
        Attached = window;
        EmitSignal(SignalName.AttachedChanged);
    }

    // Diz se dá para ir para o tamanho vizinho (-1 = menor, 1 = maior) sem passar da tela, contando a janela colada
    public virtual bool CanStepSize(int direction)
    {
        int index = SizeIndex + direction;
        if (index < MinSizeIndex || index >= WindowSettings.Scales.Length) return false;
        if (direction < 0) return true;

        float scale = WindowSettings.Scales[index];
        Vector2 rims = Vector2.One * GetRim(scale) * 2f;
        Vector2 size = Sprite.Texture.GetSize() * scale + rims;
        if (Attached != null)
        {
            Vector2 other = Attached.Sprite.Texture.GetSize() * scale + rims;
            float width = Attached.ReplacesHost ? Mathf.Max(size.X, other.X) : size.X + WindowSettings.SnapGap + other.X;
            size = new Vector2(width, Mathf.Max(size.Y, other.Y));
        }

        Vector2 screen = GetViewportRect().Size;
        return size.X <= screen.X && size.Y <= screen.Y;
    }

    // Vai para o tamanho vizinho, mantendo o ponto âncora no mesmo lugar da tela. A janela colada muda junto
    public virtual void StepSize(int direction, Vector2 anchor)
    {
        if (!CanStepSize(direction)) return;

        Vector2 localAnchor = ToLocal(anchor);
        float oldScale = Scale.X;
        SetSizeIndex(SizeIndex + direction);
        Attached?.MatchSize(this);
        DragTo(GlobalPosition + anchor - ToGlobal(localAnchor));

        // O desenho sai do tamanho antigo e vai até o novo. O botão clicado continua parado, e a janela colada usa o mesmo
        // ponto, para as duas crescerem como uma só
        SoundManager.Play(Sfx.Resize, direction > 0 ? 1.2f : 0.85f);
        Vector2 center = ToGlobal(localAnchor);
        AnimateResize(center, oldScale);
        Attached?.AnimateResize(center, oldScale);

        OnResized();
        EmitSignal(SignalName.Resized);
        SaveManager.RequestSave();
    }

    // Anima o desenho do tamanho antigo até o atual, com um ponto da tela parado
    private void AnimateResize(Vector2 center, float oldScale)
    {
        Juice.Pivot = ToLocal(center);
        Juice.PopIn(0f, oldScale / Scale.X);
    }

    // Fica do mesmo tamanho de outra janela
    protected void MatchSize(FloatingWindow other)
    {
        SetSizeIndex(Mathf.Clamp(other.SizeIndex, 0, WindowSettings.Scales.Length - 1));
        OnResized();
        EmitSignal(SignalName.Resized);
    }

    // Escreve o que esta janela precisa guardar
    protected virtual void WriteSave(ConfigFile data)
    {
        if (!RemembersPlace) return;

        data.SetValue(SaveSection, PositionKey, GlobalPosition);
        data.SetValue(SaveSection, SizeKey, SizeIndex);
    }

    // Para cada janela ajustar o próprio conteúdo depois de mudar de tamanho
    protected virtual void OnResized()
    {
    }

    // Espessura, em pixels da tela, do contorno extra de cada tamanho. Com ele, uma janela 2x fica do tamanho exato de
    // 2 janelas 1x mais o espaço entre elas, uma 3x do tamanho de 3, e assim por diante
    private float GetRim(float scale)
    {
        return WindowSettings.SnapGap * (scale - 1f) / 2f;
    }

    // Aplica um tamanho da lista
    private void SetSizeIndex(int index)
    {
        SizeIndex = index;
        Scale = Vector2.One * WindowSettings.Scales[index];
        QueueRedraw();
    }
}
