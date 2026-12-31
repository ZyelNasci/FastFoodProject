using Godot;
using System.Collections.Generic;
using System.Linq;

// Grupo de barracas que estão juntas, com o menu principal ou não, com uma moldura em volta e uma barra em cima que move todas
// e muda o tamanho de todas as barracas de uma vez.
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
    private const string DecreasePath = "res://_Sprites/UI/ButtonDecrease.png";
    private const string IncreasePath = "res://_Sprites/UI/ButtonIncrease.png";

    // Lugar dos botões de tamanho a partir da ponta direita da barra, na escala 1x
    private static readonly Vector2 DecreasePlace = new(-32f, 1f);
    private static readonly Vector2 IncreasePlace = new(-17f, 1f);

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
    private PixelButton _decrease;
    private PixelButton _increase;

    // Como o grupo fica ao diminuir e ao aumentar, ou nulo se não dá, e a situação em que as contas foram feitas
    private Plan _smaller;
    private Plan _bigger;
    private int _planKey;

    // Tamanho e lugar novos de cada janela do grupo, na mesma ordem delas
    private record Plan(List<int> Sizes, List<Rect2> Areas);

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
        _decrease = AddButton("DecreaseButton", DecreasePath, -1);
        _increase = AddButton("IncreaseButton", IncreasePath, 1);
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
            PlaceButton(_decrease, DecreasePlace);
            PlaceButton(_increase, IncreasePlace);
            QueueRedraw();
        }

        UpdatePlans();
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
        SetCarried(true);
        _isSnapped = true;
        BringToFront();
        foreach (FloatingWindow store in _members)
            store.Bounce(0.02f);

        SoundManager.Play(Sfx.Grab, 0.65f, -6f);
    }

    // Encaixa o grupo no monitor em que ele foi solto e salva os lugares novos
    public override void StopDragging()
    {
        base.StopDragging();
        SetCarried(false);
        MoveBy(Vector2.Zero);
        GetNode<SaveManager>("/root/SaveManager").RequestSave();
        SoundManager.Play(Sfx.Drop, 0.65f, -6f);
    }

    // Avisa as barracas que o grupo está na mão do jogador, para elas poderem passar de um monitor para o outro
    private void SetCarried(bool carried)
    {
        foreach (FloatingWindow store in _members)
            store.IsCarriedByGroup = carried;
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

    // Muda o tamanho de todas as barracas (-1 = menor, 1 = maior) e arruma o grupo. O botão clicado continua embaixo do mouse,
    // a não ser que o grupo precise andar para caber na tela
    private void StepSize(int direction)
    {
        Plan plan = direction < 0 ? _smaller : _bigger;
        if (plan == null) return;

        PixelButton button = direction < 0 ? _decrease : _increase;
        Vector2 center = button.GetGlobalRect().GetCenter();
        Vector2 place = (direction < 0 ? DecreasePlace : IncreasePlace) + button.Size / 2f;

        float scale = GetBarScale(plan.Sizes);
        Rect2 bounds = StoreArranger.GetBounds(plan.Areas);
        Vector2 size = bounds.Size + new Vector2(0f, BarHeight * scale);
        Rect2 screen = Screens.At(Frame);
        Vector2 corner = center - place * scale - new Vector2(size.X, 0f);
        corner = corner.Clamp(screen.Position, (screen.End - size).Max(screen.Position)).Round();

        BringToFront();
        Vector2 offset = corner + new Vector2(0f, BarHeight * scale) - bounds.Position;
        for (int i = 0; i < _members.Count; i++)
            _members[i].PlaceAt(plan.Sizes[i], plan.Areas[i].Position + offset);

        Arrange();
        SoundManager.Play(Sfx.Resize, direction > 0 ? 1.2f : 0.85f);
        GetNode<SaveManager>("/root/SaveManager").RequestSave();
    }

    // Refaz as contas dos dois tamanhos quando algo no grupo ou na tela muda, e desliga o botão que não tem para onde ir
    private void UpdatePlans()
    {
        var key = new System.HashCode();
        key.Add(Screens.At(Frame).Size);
        foreach (FloatingWindow member in _members)
        {
            key.Add(member.GetInstanceId());
            key.Add(member.SizeIndex);
            key.Add((member.SnapRect.Position - _members[0].SnapRect.Position).Round());
            key.Add(member.SnapRect.Size);
        }

        int newKey = key.ToHashCode();
        if (newKey == _planKey) return;

        _planKey = newKey;
        _smaller = MakePlan(-1);
        _bigger = MakePlan(1);
        _decrease.SetEnabled(_smaller != null);
        _increase.SetEnabled(_bigger != null);
    }

    // Calcula o grupo com todas as barracas um tamanho menores ou maiores. As que já estão no limite ficam como estão, e o menu
    // principal também. Nulo se nenhuma muda ou se não cabe na tela
    private Plan MakePlan(int direction)
    {
        List<int> sizes = _members.Select(member => member is FoodStore ? StepIndex(member, direction) : member.SizeIndex).ToList();
        if (!_members.Where((member, i) => member.SizeIndex != sizes[i]).Any()) return null;

        Vector2 space = Screens.At(Frame).Size - new Vector2(0f, BarHeight * GetBarScale(sizes));
        List<Rect2> areas = StoreArranger.Arrange(_members.Select(member => member.SnapRect).ToList(),
            _members.Select((member, i) => member.GetSnapSize(sizes[i])).ToList(), space);
        return areas == null ? null : new Plan(sizes, areas);
    }

    // Tamanho vizinho de uma barraca, sem passar do menor nem do maior
    private static int StepIndex(FloatingWindow store, int direction)
    {
        return Mathf.Clamp(store.SizeIndex + direction, store.MinSizeIndex, store.WindowSettings.Scales.Length - 1);
    }

    // Escala da barra quando as janelas têm estes tamanhos: a da menor
    private float GetBarScale(IEnumerable<int> sizes)
    {
        return _members[0].WindowSettings.Scales[sizes.Min()];
    }

    // Cria um botão de tamanho na barra
    private PixelButton AddButton(string name, string texture, int direction)
    {
        var button = new PixelButton { Name = name, TextureNormal = GD.Load<Texture2D>(texture), FocusMode = Control.FocusModeEnum.None };
        button.Pressed += () => StepSize(direction);
        AddChild(button);
        return button;
    }

    // Põe um botão no lugar dele na barra, na escala dela
    private void PlaceButton(PixelButton button, Vector2 place)
    {
        button.Scale = Vector2.One * _barScale;
        button.Position = new Vector2(HalfSize.X, -HalfSize.Y) + place * _barScale;
    }

    // Traz as barracas para a frente, na mesma ordem em que estavam, cada uma com o menu dela logo em cima
    private void BringToFront()
    {
        foreach (FloatingWindow store in _members.OrderBy(store => store.GetIndex()).ToList())
        {
            store.MoveToFront();
            store.Attached?.MoveToFront();
        }
    }

    // Move todas a mesma distância, parando o grupo inteiro na borda da tela. Devolve verdadeiro se saiu do lugar
    private bool MoveBy(Vector2 offset)
    {
        Rect2 stores = _members.Select(store => store.OuterRect)
            .Aggregate((a, b) => a.Merge(b));
        Rect2 area = Frame.Merge(stores);
        Rect2 screen = GetLimits(area);
        offset = new Vector2(
            LimitOffset(offset.X, area.Position.X, area.End.X, stores.Position.X, stores.End.X, screen.Position.X, screen.End.X),
            LimitOffset(offset.Y, area.Position.Y, area.End.Y, stores.Position.Y, stores.End.Y, screen.Position.Y, screen.End.Y)).Round();
        if (offset == Vector2.Zero) return false;

        foreach (FloatingWindow store in _members)
            store.DragTo(store.GlobalPosition + offset);

        Arrange();
        return true;
    }

    // Limita o movimento numa direção. Se o grupo com a barra não cabe na tela, só as barracas contam, e se nem elas cabem, não move
    private static float LimitOffset(float offset, float start, float end, float storesStart, float storesEnd, float screenStart, float screenEnd)
    {
        float screen = screenEnd - screenStart;
        if (end - start > screen)
            (start, end) = (storesStart, storesEnd);

        return end - start > screen ? 0f : Mathf.Clamp(offset, screenStart - start, screenEnd - end);
    }

    // Área em que o grupo pode ficar: o monitor dele ou, na mão do jogador, todos. Também vale para todos se ele não cabe em um só,
    // ou se tem barracas inteiras em mais de um
    private Rect2 GetLimits(Rect2 area)
    {
        Rect2 screen = Screens.At(area);
        bool fits = area.Size.X <= screen.Size.X && area.Size.Y <= screen.Size.Y;
        bool isSplit = _members.Any(member => Screens.At(member.OuterRect) != screen)
            && _members.All(member => Screens.At(member.OuterRect).Encloses(member.OuterRect));
        return IsDragging || !fits || isSplit ? Screens.All : screen;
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
