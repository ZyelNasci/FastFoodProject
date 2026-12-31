using Godot;
using System.Collections.Generic;
using System.Linq;

// Base das janelas flutuantes: dá para arrastar, trocar de tamanho, e o lugar e o tamanho ficam salvos.
// Algumas também esticam pelas beiradas e encaixam nas outras
public partial class FloatingWindow : Draggable
{
    private const string PositionKey = "position";
    private const string SizeKey = "size";
    private const string ImageSizeKey = "image_size";
    private const string SlackKey = "slack";

    // Cor do contorno das molduras
    private static readonly Color RimColor = new("2a1420");

    // Parte não vazia de cada imagem já usada
    private static readonly Dictionary<string, Rect2> VisibleAreas = new();

    // Avisa que o tamanho mudou
    [Signal] public delegate void ResizedEventHandler();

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
    public override Vector2 HalfSize => OuterRect.Size / 2f;

    // Janela inteira na tela, com as bordas vazias da imagem e o contorno extra
    public Rect2 OuterRect => ToScreen(new Rect2(ImageOrigin, _imageSize));

    // Parte da janela que se vê na tela, sem as bordas vazias da imagem e com o contorno extra
    public Rect2 VisibleRect => ToScreen(new Rect2(ImageOrigin + _visibleArea.Position, _visibleArea.Size + Extra));

    // Área usada no encaixe: só a parte visível da janela, com metade do espaço entre janelas em volta
    public Rect2 SnapRect => VisibleRect.Grow(WindowSettings.SnapGap / 2f);

    // Diz se dá para puxar as beiradas da janela
    public virtual bool CanStretch => false;

    // Diz se a janela encaixa nas outras e entra nos grupos
    public virtual bool CanGroup => false;

    // Diz se o balão de informação aparece ao lado do item, em vez de ao lado da janela
    public virtual bool HasInfoBesideItem => false;

    // Diz se está na mão do jogador, ou acabou de ser solta e ainda não achou o lugar dela
    public bool IsHeld => IsBeingMoved || _isStretching || _needsPlace;

    // Meio da janela, dentro dela. Uma janela esticada cresce para a direita e para baixo do centro original
    public Vector2 Middle => Extra / 2f;

    // Diz se o grupo desta janela está na mão do jogador
    public bool IsCarriedByGroup { get; set; }

    // Diz se ela pode ficar entre dois monitores, o que só acontece no meio de um arrasto
    public virtual bool CanCrossScreens => IsBeingMoved || IsCarriedByGroup;

    protected SaveManager SaveManager { get; private set; }

    // Seção desta janela no save
    protected string SaveSection => "window_" + SaveId;

    // Diz se o lugar e o tamanho ficam salvos
    protected virtual bool RemembersPlace => true;

    // Diz se a janela desenha o contorno extra dos tamanhos maiores
    protected virtual bool HasRim => true;

    // Altura em que a parte visível da imagem começa, dentro da janela
    protected float VisibleTop => ImageOrigin.Y + _visibleArea.Position.Y;

    // Diz se o jogador está arrastando esta janela, ou a que está colada nela
    protected bool IsBeingMoved => IsDragging || Attached is { IsDragging: true };

    // Diz se a janela está aberta
    public virtual bool IsOpen => true;

    // A janela inteira balança, com tudo que tem dentro
    protected override CanvasItem JuiceTarget => this;

    // Duas janelas coladas não se inclinam, para não parecerem soltas uma da outra
    protected override float MaxLean => Attached == null ? 0.03f : 0f;

    // Tamanho da imagem da moldura, sem esticar
    private Vector2 BaseSize => Sprite.Texture.GetSize();

    // Canto de cima, à esquerda, da imagem, dentro da janela
    private Vector2 ImageOrigin => -BaseSize / 2f;

    // Quanto a janela está esticada, em pixels da imagem
    private Vector2 Extra => _imageSize - BaseSize;

    // Parte da imagem que não é vazia, sem esticar
    private Rect2 _visibleArea;

    // Tamanho da imagem, já esticada
    private Vector2 _imageSize;

    // Pixels da tela que sobram à direita e embaixo quando o tamanho não é múltiplo da escala. O contorno cobre eles
    private Vector2 _slack;

    private StretchedFrame _frame;
    private readonly List<ResizeGrip> _grips = new();
    private Rect2 _stretchStart;
    private bool _isStretching;
    private bool _isSnapped;
    private bool _needsPlace;

    // Volta para o lugar e o tamanho salvos
    public override void _Ready()
    {
        base._Ready();
        _visibleArea = GetVisibleArea(Sprite.Texture);
        _imageSize = BaseSize;
        if (CanStretch)
            PrepareStretch();

        if (!RemembersPlace) return;

        if (SaveId == "")
            GD.PushError($"A janela '{Name}' está sem SaveId.");

        // Vai logo para o lugar salvo, porque o tamanho máximo depende do monitor
        GlobalPosition = SaveManager.Data.GetValue(SaveSection, PositionKey, GlobalPosition).AsVector2();
        int savedSize = SaveManager.Data.GetValue(SaveSection, SizeKey, DefaultSizeIndex).AsInt32();
        SetSizeIndex(Mathf.Clamp(savedSize, MinSizeIndex, WindowSettings.Scales.Length - 1));
        if (CanStretch)
        {
            SetImageSize(
                SaveManager.Data.GetValue(SaveSection, ImageSizeKey, WindowSettings.MinStretchSize).AsVector2(),
                SaveManager.Data.GetValue(SaveSection, SlackKey, Vector2.Zero).AsVector2());
        }

        DragTo(GlobalPosition);
    }

    // Desenha o contorno extra atrás da janela, com os cantos arredondados iguais aos da imagem
    public override void _Draw()
    {
        float rim = GetRim(Scale.X) / Scale.X;
        if (rim <= 0f || !HasRim) return;

        // O meio fica vazio, porque o fundo de algumas janelas é um pouco transparente
        Rect2 area = new(_visibleArea.Position + ImageOrigin, _visibleArea.Size + Extra + _slack / Scale);
        Rect2 hole = area.Grow(-3f);
        DrawAround(area.GrowIndividual(-3f, 0f, -3f, 0f).Grow(rim), hole);
        DrawAround(area.Grow(-1f).Grow(rim), hole);
        DrawAround(area.GrowIndividual(0f, -3f, 0f, -3f).Grow(rim), hole);
    }

    // Pinta uma área com a cor do contorno, menos o buraco no meio dela
    private void DrawAround(Rect2 area, Rect2 hole)
    {
        DrawRect(new Rect2(area.Position, area.Size.X, hole.Position.Y - area.Position.Y), RimColor);
        DrawRect(new Rect2(area.Position.X, hole.End.Y, area.Size.X, area.End.Y - hole.End.Y), RimColor);
        DrawRect(new Rect2(area.Position.X, hole.Position.Y, hole.Position.X - area.Position.X, hole.Size.Y), RimColor);
        DrawRect(new Rect2(hole.End.X, hole.Position.Y, area.End.X - hole.End.X, hole.Size.Y), RimColor);
    }

    // Passa a participar do save
    public override void _EnterTree()
    {
        SaveManager = GetNode<SaveManager>("/root/SaveManager");
        SaveManager.Saving += WriteSave;
        Screens.Changed += OnScreensChanged;
    }

    // Deixa de participar do save
    public override void _ExitTree()
    {
        SaveManager.Saving -= WriteSave;
        Screens.Changed -= OnScreensChanged;
    }

    // Um monitor que sumiu pode ter deixado a janela fora da tela
    private void OnScreensChanged()
    {
        if (IsNodeReady())
            SettleOnScreen();
    }

    // Fica inteira no monitor em que está. Se for grande demais para ele, diminui
    public void SettleOnScreen()
    {
        if (CanStretch)
            SetImageSize(_imageSize, _slack);

        while (!FitsScreen() && CanStepSize(-1))
            StepSize(-1, GlobalPosition);

        DragTo(GlobalPosition);
    }

    // Diz se ela cabe no monitor em que está
    private bool FitsScreen()
    {
        Vector2 space = Screens.At(OuterRect).Size;
        return OuterRect.Size.X <= space.X && OuterRect.Size.Y <= space.Y;
    }

    // Ao pegar a janela, a que está colada também vem para a frente
    public override void StartDragging()
    {
        base.StartDragging();
        Attached?.MoveToFront();
        SoundManager.Play(Sfx.Grab, 0.75f, -6f);
        Bounce(0.02f);
    }

    // Ao terminar o arrasto, fica inteira no monitor em que foi solta e salva o lugar novo
    public override void StopDragging()
    {
        base.StopDragging();
        SettleOnScreen();
        SaveManager.RequestSave();
        SoundManager.Play(Sfx.Drop, 0.75f, -6f);
        Juice.Squash(0.02f);
    }

    // Move a janela, sem sair do monitor, e leva junto a que está colada. Na mão do jogador, ela passa de um monitor para o outro
    // e encaixa nas outras
    public override void DragTo(Vector2 target)
    {
        if (CanGroup && IsBeingMoved)
            target = SnapToOthers(target);

        // O canto fica sempre num pixel inteiro, para os espaços entre as janelas saírem iguais
        Rect2 area = OuterRect;
        var moved = new Rect2(area.Position + target - GlobalPosition, area.Size);
        Rect2 screen = CanCrossScreens ? Screens.All : Screens.At(moved);
        Vector2 corner = moved.Position.Clamp(screen.Position, (screen.End - area.Size).Max(screen.Position)).Round();
        GlobalPosition += corner - area.Position;
        Attached?.FollowHost();
    }

    // Troca a janela colada nesta. Só a própria AttachedWindow deve usar
    public void SetAttached(AttachedWindow window)
    {
        Attached = window;

        // Se a janela colada fechou com a beirada na mão, ela não avisa que soltou
        if (window == null)
            _isStretching = false;
    }

    // Dá um pulinho. A janela colada pula junto, no mesmo ponto, para as duas parecerem uma só
    public void Bounce(float strength)
    {
        Juice.IsCalm = false;
        Juice.Pivot = Middle;
        Juice.Punch(strength);
        Attached?.Bounce(strength);
    }

    // Área que esta janela ocuparia no encaixe se tivesse outro tamanho da lista
    public Vector2 GetSnapSize(int sizeIndex)
    {
        float scale = WindowSettings.Scales[sizeIndex];
        return (_visibleArea.Size + Extra) * scale + _slack + Vector2.One * (GetRim(scale) * 2f + WindowSettings.SnapGap);
    }

    // Vai para um tamanho e um lugar de uma vez, ao ser arrumada pelo grupo. O canto é o da área de encaixe
    public void PlaceAt(int sizeIndex, Vector2 snapCorner)
    {
        float oldScale = Scale.X;
        bool isResizing = sizeIndex != SizeIndex;
        if (isResizing)
        {
            SetSizeIndex(sizeIndex);
            Attached?.MatchSize(this);
        }

        DragTo(GlobalPosition + snapCorner - SnapRect.Position);
        if (!isResizing) return;

        AnimateResize(ToGlobal(Middle), oldScale);
        Attached?.AnimateResize(ToGlobal(Middle), oldScale);
        OnResized();
        EmitSignal(SignalName.Resized);
    }

    // Depois de solta, se arruma no grupo em que estiver. Quem chama é o StoreGroupManager
    public void SettleIfReleased(StoreGroupManager groups)
    {
        if (!_needsPlace || IsBeingMoved) return;

        _needsPlace = false;
        _isSnapped = false;
        groups.Drop(this);
    }

    // Diz se dá para ir para o tamanho vizinho (-1 = menor, 1 = maior) sem passar da tela
    public virtual bool CanStepSize(int direction)
    {
        int index = SizeIndex + direction;
        if (index < MinSizeIndex || index >= WindowSettings.Scales.Length) return false;
        if (direction < 0) return true;

        // Uma janela esticada encolhe o que precisar para caber
        float scale = WindowSettings.Scales[index];
        Vector2 size = (CanStretch ? WindowSettings.MinStretchSize : BaseSize) * scale + Vector2.One * GetRim(scale) * 2f;
        Vector2 screen = Screens.At(VisibleRect).Size;
        return size.X <= screen.X && size.Y <= screen.Y;
    }

    // Vai para o tamanho vizinho, mantendo o ponto âncora no mesmo lugar da tela. A janela colada muda junto
    public virtual void StepSize(int direction, Vector2 anchor)
    {
        if (!CanStepSize(direction)) return;

        Vector2 localAnchor = ToLocal(anchor);
        float oldScale = Scale.X;
        float oldExtra = Extra.X;
        SetSizeIndex(SizeIndex + direction);
        if (CanStretch)
            SetImageSize(_imageSize, Vector2.Zero);

        // Se a janela precisou encolher para caber, os botões foram junto com a borda da direita
        localAnchor.X += Extra.X - oldExtra;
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

    // Começa a puxar uma beirada
    public virtual void StartStretching()
    {
        _isStretching = true;
        _isSnapped = true;
        _stretchStart = SnapRect;
        MoveToFront();
        Attached?.MoveToFront();
        SoundManager.Play(Sfx.Grab, 0.75f, -6f);
    }

    // Move as beiradas pedidas (-1 = esquerda ou cima, 1 = direita ou baixo, 0 = nenhuma), a partir de onde estavam no começo.
    // O lado oposto fica parado
    public virtual void Stretch(Vector2I edges, Vector2 offset)
    {
        var groups = StoreGroupManager.Find(GetTree());
        List<Rect2> targets = groups.GetSnapTargets(this);
        List<Rect2> walls = groups.GetPartners(this).Select(window => window.SnapRect).ToList();

        Rect2 snapArea = SnapRect;
        Rect2 outer = OuterRect;
        float gap = WindowSettings.SnapGap;
        Vector2 minSize = (WindowSettings.MinStretchSize - BaseSize + _visibleArea.Size) * Scale + Vector2.One * (GetRim(Scale.X) * 2f + gap);
        Rect2 screen = Screens.At(outer);
        Vector2 start = screen.Position + snapArea.Position - outer.Position;
        Vector2 end = screen.End + snapArea.End - outer.End;
        var limits = new Rect2(start, end - start);

        Rect2 area = WindowStretcher.MoveEdges(_stretchStart, edges, offset, minSize, limits, targets, walls, WindowSettings.SnapDistance);
        SetVisibleRect(area.Grow(-gap / 2f));

        bool isSnapped = targets.Any(target => StoreSnapper.AreJoined(target, SnapRect));
        if (isSnapped && !_isSnapped)
            SoundManager.Play(Sfx.Snap);
        _isSnapped = isSnapped;
    }

    // Termina de puxar a beirada e salva
    public virtual void StopStretching()
    {
        _isStretching = false;
        SaveManager.RequestSave();
        SoundManager.Play(Sfx.Drop, 0.75f, -6f);
    }

    // Troca a imagem de uma janela que não estica
    protected void SetTexture(Texture2D texture)
    {
        if (Sprite.Texture == texture) return;

        Sprite.Texture = texture;
        _visibleArea = GetVisibleArea(texture);
        _imageSize = BaseSize;
        QueueRedraw();
    }

    // Tamanho na tela da parte visível de uma imagem, se ela fosse a desta janela, com o contorno extra
    protected Vector2 GetVisibleSize(Texture2D texture)
    {
        return GetVisibleArea(texture).Size * Scale + Vector2.One * GetRim(Scale.X) * 2f;
    }

    // Parte da imagem que não é vazia. Ler a imagem é lento, então cada uma é lida uma vez só
    private static Rect2 GetVisibleArea(Texture2D texture)
    {
        if (!VisibleAreas.TryGetValue(texture.ResourcePath, out Rect2 area))
            VisibleAreas[texture.ResourcePath] = area = texture.GetImage().GetUsedRect();

        return area;
    }

    // Encolhe a janela esticada se ela não couber na tela, e traz ela para dentro
    protected void FitToScreen()
    {
        SetImageSize(_imageSize, _slack);
        DragTo(GlobalPosition);
    }

    // Fica do mesmo tamanho de outra janela
    protected void MatchSize(FloatingWindow other)
    {
        SetSizeIndex(Mathf.Clamp(other.SizeIndex, 0, WindowSettings.Scales.Length - 1));
        if (CanStretch && other.CanStretch)
            SetImageSize(other._imageSize, other._slack);

        OnResized();
        EmitSignal(SignalName.Resized);
    }

    // Escreve o que esta janela precisa guardar
    protected virtual void WriteSave(ConfigFile data)
    {
        if (!RemembersPlace) return;

        data.SetValue(SaveSection, PositionKey, GlobalPosition);
        data.SetValue(SaveSection, SizeKey, SizeIndex);
        if (!CanStretch) return;

        data.SetValue(SaveSection, ImageSizeKey, _imageSize);
        data.SetValue(SaveSection, SlackKey, _slack);
    }

    // Para cada janela ajustar o próprio conteúdo depois de mudar de tamanho
    protected virtual void OnResized()
    {
    }

    // Encaixa nas janelas próximas e por fora dos grupos, e entra ou sai dos grupos pelo caminho. Devolve o destino ajustado
    private Vector2 SnapToOthers(Vector2 target)
    {
        // Ao pegar uma janela já encaixada, o som só toca quando ela encaixar de novo
        if (!_needsPlace)
            _isSnapped = true;

        _needsPlace = true;
        var groups = StoreGroupManager.Find(GetTree());
        groups.TryEnter(this, target - GlobalPosition);

        List<Rect2> others = groups.GetSnapTargets(this);
        var window = new Rect2(SnapRect.Position + target - GlobalPosition, SnapRect.Size);
        Vector2 snapped = WindowSnapper.Snap(window, others, WindowSettings.SnapDistance);
        target += snapped - window.Position;

        groups.TryLeave(this, target - GlobalPosition);

        // Faz um clique e um tranco quando encosta em outra
        bool isSnapped = others.Any(other => StoreSnapper.AreJoined(other, new Rect2(snapped, window.Size)));
        if (isSnapped && !_isSnapped)
        {
            SoundManager.Play(Sfx.Snap);
            Bounce(0.03f);
        }

        _isSnapped = isSnapped;
        return target;
    }

    // Anima o desenho do tamanho antigo até o atual, com um ponto da tela parado
    private void AnimateResize(Vector2 center, float oldScale)
    {
        Juice.IsCalm = false;
        Juice.Pivot = ToLocal(center);
        Juice.PopIn(0f, oldScale / Scale.X);
    }

    // Troca a imagem fixa por uma moldura que estica, e põe as beiradas de puxar
    private void PrepareStretch()
    {
        _frame = new StretchedFrame { Name = "Frame" };
        AddChild(_frame);
        MoveChild(_frame, Sprite.GetIndex() + 1);
        _frame.Setup(this, Sprite.Texture);
        Sprite.Hide();

        for (int x = -1; x <= 1; x++)
        {
            for (int y = -1; y <= 1; y++)
            {
                if (x == 0 && y == 0) continue;

                var grip = new ResizeGrip { Name = $"Grip{_grips.Count + 1}" };
                grip.Setup(this, new Vector2I(x, y));
                AddChild(grip);
                _grips.Add(grip);
            }
        }
    }

    // Faz a parte visível da janela ocupar esta área da tela
    private void SetVisibleRect(Rect2 area)
    {
        float rim = GetRim(Scale.X);
        Vector2 inner = area.Size - Vector2.One * rim * 2f;
        Vector2 pixels = (inner / Scale + Vector2.One * 0.001f).Floor();
        SetImageSize(pixels + BaseSize - _visibleArea.Size, (inner - pixels * Scale).Round());

        GlobalPosition += area.Position - VisibleRect.Position;
        if (Attached == null) return;

        Attached.MatchSize(this);
        Attached.FollowHost();
    }

    // Aplica o tamanho da imagem, entre o mínimo e a tela
    private void SetImageSize(Vector2 size, Vector2 slack)
    {
        Vector2 max = ((Screens.At(OuterRect).Size - Vector2.One * GetRim(Scale.X) * 2f) / Scale).Floor().Max(WindowSettings.MinStretchSize);
        Vector2 clamped = size.Floor().Clamp(WindowSettings.MinStretchSize, max);
        _imageSize = clamped;

        // No limite da tela não sobra nada
        slack = slack.Clamp(Vector2.Zero, Scale - Vector2.One);
        _slack = new Vector2(clamped.X < max.X ? slack.X : 0f, clamped.Y < max.Y ? slack.Y : 0f);

        _frame.Apply(_imageSize);
        PlaceGrips();
        QueueRedraw();
    }

    // Põe as beiradas de puxar em volta da parte visível
    private void PlaceGrips()
    {
        var local = new Rect2((VisibleRect.Position - GlobalPosition) / Scale, VisibleRect.Size / Scale);
        foreach (ResizeGrip grip in _grips)
            grip.Place(local, Scale.X);
    }

    // Leva uma área de dentro da janela para a tela, com o contorno extra
    private Rect2 ToScreen(Rect2 local)
    {
        return new Rect2(GlobalPosition + local.Position * Scale, local.Size * Scale + _slack).Grow(GetRim(Scale.X));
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
