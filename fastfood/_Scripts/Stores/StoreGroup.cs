using Godot;
using System.Collections.Generic;
using System.Linq;

// Grupo de barracas que estão juntas, com o menu principal ou não, com uma moldura em volta e uma barra em cima que move todas.
// Quem cria, atualiza e remove é o StoreGroupManager
public partial class StoreGroup : Draggable
{
    // Medidas da barra na escala 1x, em pixels
    private const float BarHeight = 16f;
    private const float TitleX = 6f;
    private const float TitleBaseline = 12f;
    private const int FontSize = 10;

    // Quanto a moldura passa das barracas, em pixels da tela. É a espessura da borda, para ela ficar colada nelas
    private const float Margin = 2f;

    private const string Title = "Group";
    private const string FontPath = "res://_Fonts/Pixel.fnt";

    private static readonly Color FillColor = new(0.1f, 0.08f, 0.12f, 0.35f);
    private static readonly Color BarColor = new("4a3a56");
    private static readonly Color BorderColor = new("2a1420");
    private static readonly Color TitleColor = new("f4e8d8");

    // Barracas que fazem parte do grupo
    public IReadOnlyList<FloatingWindow> Members => _members;

    public override Vector2 HalfSize => _size / 2f;

    // A moldura inteira balança, com a barra
    protected override CanvasItem JuiceTarget => this;

    // A inclinação separaria a barra das barracas
    protected override float MaxLean => 0f;

    // Altura da barra na tela. Ela acompanha a menor barraca do grupo
    private float ScaledBarHeight => BarHeight * _barScale;

    // Espaço que a barra ocupa em cima das barracas
    private float BarSpace => ScaledBarHeight + Margin;

    // Área usada no encaixe com outros grupos: a moldura, com metade do espaço entre janelas em volta
    public Rect2 SnapRect => Frame.Grow(_members[0].WindowSettings.SnapGap / 2f);

    private readonly List<FloatingWindow> _members = new();
    private readonly RectangleShape2D _barShape = new();
    private CollisionShape2D _collision;
    private Font _font;
    private Vector2 _size;
    private float _barScale = 1f;
    private bool _isSnapped;

    // Monta a área de clique, que é só a barra. No resto do grupo o clique atravessa
    public override void _Ready()
    {
        AddChild(new Sprite2D { Name = "Sprite2D" });
        base._Ready();
        CollisionLayer = PhysicsLayers.Draggable;
        CollisionMask = 0;
        TextureFilter = TextureFilterEnum.Nearest;
        _font = GD.Load<Font>(FontPath);
        _collision = new CollisionShape2D { Shape = _barShape };
        AddChild(_collision);
        Juice.PopIn(0f, 0.95f);
    }

    // Desenha o fundo, a barra e o título
    public override void _Draw()
    {
        var area = new Rect2(-HalfSize, _size);
        var bar = new Rect2(area.Position, new Vector2(_size.X, ScaledBarHeight));
        DrawRect(area, FillColor);
        DrawRect(bar, BarColor);
        DrawRect(area.Grow(-1f), BorderColor, false, 2f);
        DrawRect(new Rect2(bar.Position.X, bar.End.Y - 2f, bar.Size.X, 2f), BorderColor);

        DrawSetTransform(bar.Position, 0f, Vector2.One * _barScale);
        DrawString(_font, new Vector2(TitleX, TitleBaseline), LanguageManager.Translate(Title), fontSize: FontSize, modulate: TitleColor);
    }

    // Redesenha o título ao trocar o idioma
    public override void _Notification(int what)
    {
        base._Notification(what);
        if (what == NotificationTranslationChanged)
            QueueRedraw();
    }

    // Troca as barracas do grupo
    public void SetMembers(IEnumerable<FloatingWindow> members)
    {
        _members.Clear();
        _members.AddRange(members);
    }

    // Ajusta a área do grupo às barracas e fica logo atrás delas
    public void Arrange()
    {
        _barScale = _members.Min(store => store.Scale.X);
        Rect2 area = Frame;
        GlobalPosition = area.GetCenter();

        if (_size != area.Size)
        {
            _size = area.Size;
            _barShape.Size = new Vector2(_size.X, ScaledBarHeight);
            _collision.Position = new Vector2(0f, (ScaledBarHeight - _size.Y) / 2f);
            QueueRedraw();
        }

        int index = GetIndex();
        int lowest = _members.Min(store => store.GetIndex());
        int desired = index < lowest ? lowest - 1 : lowest;
        if (index != desired)
            GetParent().MoveChild(this, desired);
    }

    // Traz o grupo para dentro da tela, para a barra ficar sempre ao alcance. Devolve verdadeiro se precisou mover
    public bool KeepOnScreen()
    {
        return MoveBy(Vector2.Zero);
    }

    // Ao pegar a barra, todas as barracas vêm para a frente e dão um pulinho
    public override void StartDragging()
    {
        base.StartDragging();
        _isSnapped = true;
        foreach (FloatingWindow store in _members.OrderBy(store => store.GetIndex()).ToList())
        {
            store.MoveToFront();
            Juice juice = Juice.Of(store.Front);
            juice.Pivot = store.Front.Middle;
            juice.Punch(0.02f);
        }

        // Só depois de todas, para nenhuma barraca cobrir a janela de compras de outra
        foreach (FloatingWindow store in _members)
            store.Attached?.MoveToFront();

        SoundManager.Play(Sfx.Grab, 0.65f, -6f);
    }

    // Salva os lugares novos ao soltar
    public override void StopDragging()
    {
        base.StopDragging();
        GetNode<SaveManager>("/root/SaveManager").RequestSave();
        SoundManager.Play(Sfx.Drop, 0.65f, -6f);
    }

    // Move todas as barracas juntas, encaixando o grupo na moldura de outro ou em uma barraca solta
    public override void DragTo(Vector2 target)
    {
        Vector2 offset = (target - GlobalPosition).Round();
        List<Rect2> targets = StoreGroupManager.Find(GetTree()).GetSnapTargets(this);
        var moved = new Rect2(SnapRect.Position + offset, SnapRect.Size);
        Vector2? snap = StoreSnapper.FindSnap(moved, targets, _members[0].WindowSettings.SnapDistance);
        MoveBy(offset + (snap ?? Vector2.Zero));

        if (snap != null && !_isSnapped)
            SoundManager.Play(Sfx.Snap);
        _isSnapped = snap != null;
    }

    // Move todas a mesma distância, parando o grupo inteiro na borda da tela. Devolve verdadeiro se saiu do lugar
    private bool MoveBy(Vector2 offset)
    {
        Rect2 stores = _members.Select(store => store.OuterRect)
            .Aggregate((a, b) => a.Merge(b));
        Rect2 area = Frame.Merge(stores);
        Vector2 screen = GetViewportRect().Size;
        offset = new Vector2(
            LimitOffset(offset.X, area.Position.X, area.End.X, stores.Position.X, stores.End.X, screen.X),
            LimitOffset(offset.Y, area.Position.Y, area.End.Y, stores.Position.Y, stores.End.Y, screen.Y)).Round();
        if (offset == Vector2.Zero) return false;

        foreach (FloatingWindow store in _members)
            store.DragTo(store.GlobalPosition + offset);

        Arrange();
        return true;
    }

    // Limita o movimento numa direção. Se o grupo com a barra não cabe na tela, só as barracas contam, e se nem elas cabem, não move
    private static float LimitOffset(float offset, float start, float end, float storesStart, float storesEnd, float screen)
    {
        if (end - start > screen)
            (start, end) = (storesStart, storesEnd);

        return end - start > screen ? 0f : Mathf.Clamp(offset, -start, screen - end);
    }

    // Área da moldura na tela
    public Rect2 Frame => GetFrame(_members);

    // Área da moldura se o grupo tivesse só estas barracas: todas elas, a margem e a barra em cima
    public Rect2 GetFrame(IEnumerable<FloatingWindow> stores)
    {
        return stores.Select(store => store.VisibleRect).Aggregate((a, b) => a.Merge(b))
            .GrowIndividual(Margin, BarSpace, Margin, Margin);
    }
}
