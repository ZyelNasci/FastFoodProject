using Godot;
using System.Collections.Generic;
using System.Linq;

// Controla os grupos de barracas, em que o menu principal também entra. Duas barracas soltas que se encaixam formam um grupo. Para entrar num grupo pronto,
// a barraca precisa ser puxada para dentro da área dele: encostar por fora só encaixa.
// Tudo acontece durante o arrasto, e a moldura vai se ajustando
public partial class StoreGroupManager : Node
{
    private const string GroupName = "StoreGroupManager";
    private const string EnabledKey = "store_groups";
    private const string Section = "player";
    private const string MembersKey = "groups";
    private const string ParkedAnchorKey = "menu_anchor";
    private const string ParkedOffsetKey = "menu_offset";

    // Quanto da barraca precisa estar dentro da área do grupo para ela entrar, de 0 a 1
    private const float JoinCoverage = 0.25f;

    // Diz se as barracas encaixadas formam grupos
    public bool IsEnabled { get; private set; }

    private readonly List<StoreGroup> _groups = new();
    private SaveManager _save;
    private bool _isLoaded;

    // Lugar guardado para o menu principal voltar ao grupo: a barraca que serve de referência e a distância até ela. Vazio se não há
    private string _parkedAnchor = "";
    private Vector2 _parkedOffset;

    // Janelas abertas que encaixam: todas as barracas e o menu principal
    private List<FloatingWindow> Windows => GetParent().GetChildren().OfType<FloatingWindow>().Where(window => window.CanGroup && window.IsOpen).ToList();

    // Procura quem controla os grupos na cena
    public static StoreGroupManager Find(SceneTree tree)
    {
        return tree.GetFirstNodeInGroup(GroupName) as StoreGroupManager;
    }

    // Lê a escolha do jogador, que sem nenhuma é ligado, e passa a participar do save
    public override void _EnterTree()
    {
        AddToGroup(GroupName);
        _save = GetNode<SaveManager>("/root/SaveManager");
        _save.Saving += WriteSave;
        IsEnabled = _save.Data.GetValue(SaveManager.SettingsSection, EnabledKey, true).AsBool();
    }

    // Deixa de participar do save
    public override void _ExitTree()
    {
        _save.Saving -= WriteSave;
    }

    // Para de cuidar dos grupos e apaga as molduras, porque as barracas vão para outro universo. O save não muda
    public void CloseDown()
    {
        const float duration = 0.3f;
        ProcessMode = ProcessModeEnum.Disabled;
        foreach (StoreGroup group in _groups)
        {
            group.CreateTween().TweenProperty(group, "modulate:a", 0f, duration);
            group.CollisionLayer = 0;
        }
    }

    // Forma os grupos novos e ajusta as molduras a cada quadro
    public override void _Process(double delta)
    {
        foreach (FloatingWindow window in Windows)
            window.SettleIfReleased(this);

        if (!IsEnabled || !TryLoad()) return;

        // O menu pode ter sido aberto antes de os grupos do save estarem prontos
        if (_parkedAnchor != "" && MainMenuWindow.Find(GetTree()) is { IsOpen: true } menu)
            Return(menu);

        FormGroups();

        // Com algo na mão, a correção espera o jogador soltar, para nada fugir do mouse
        bool isMoving = _groups.Any(group => group.IsDragging) || Windows.Any(window => window.IsHeld);

        foreach (StoreGroup group in _groups)
        {
            group.Arrange();
            if (!isMoving && group.KeepOnScreen())
                _save.RequestSave();
        }
    }

    // Liga ou desliga os grupos e salva a escolha. Ao desligar, as barracas ficam onde estão
    public void SetEnabled(bool enabled)
    {
        IsEnabled = enabled;
        _isLoaded = true;
        if (!enabled)
        {
            _parkedAnchor = "";
            foreach (StoreGroup group in _groups.ToList())
                Remove(group);
        }

        _save.Data.SetValue(SaveManager.SettingsSection, EnabledKey, enabled);
        _save.RequestSave();
    }

    // Áreas em que uma barraca ou um grupo encaixa: a moldura dos outros grupos, as barracas soltas e as do próprio grupo
    public List<Rect2> GetSnapTargets(Node moving)
    {
        StoreGroup own = moving is FloatingWindow store ? FindGroup(store) : moving as StoreGroup;
        IEnumerable<FloatingWindow> stores = GetLoose();
        if (moving is FloatingWindow && own != null)
            stores = stores.Concat(own.Members);

        return _groups.Where(group => group != own).Select(group => group.SnapRect)
            .Concat(stores.Where(other => other != moving).Select(other => other.SnapRect)).ToList();
    }

    // As outras janelas do grupo desta, ou nenhuma
    public IEnumerable<FloatingWindow> GetPartners(FloatingWindow window)
    {
        return FindGroup(window)?.Members.Where(member => member != window) ?? Enumerable.Empty<FloatingWindow>();
    }

    // As outras barracas encostadas nesta, direto ou através de outras. Vale também com os grupos desligados
    public static IEnumerable<FoodStore> GetConnected(FoodStore store)
    {
        List<FloatingWindow> stores = store.GetTree().GetNodesInGroup(FoodStore.GroupName).OfType<FloatingWindow>().ToList();
        List<FloatingWindow> cluster = FindClusters(stores).Find(cluster => cluster.Contains(store));
        return cluster?.OfType<FoodStore>().Where(other => other != store) ?? Enumerable.Empty<FoodStore>();
    }

    // Tira do grupo uma janela que vai fechar e guarda o lugar dela
    public void Park(FloatingWindow window)
    {
        StoreGroup group = FindGroup(window);
        if (group == null) return;

        (_parkedAnchor, _parkedOffset) = GetPlace(window, group);
        RemoveMember(group, window);
        _save.RequestSave();
    }

    // Devolve ao grupo a janela que abriu de novo, no lugar guardado. Se ele estiver ocupado, vai para o espaço livre mais perto
    public void Return(FloatingWindow window)
    {
        if (!IsEnabled || !_isLoaded || _parkedAnchor == "" || IsGrouped(window)) return;

        FloatingWindow anchor = Windows.FirstOrDefault(other => other is FoodStore && other.SaveId == _parkedAnchor);
        _parkedAnchor = "";
        if (anchor == null) return;

        StoreGroup group = FindGroup(anchor);
        List<FloatingWindow> partners = group?.Members.ToList() ?? new List<FloatingWindow> { anchor };
        List<Rect2> members = partners.Select(member => member.SnapRect).ToList();
        List<Rect2> obstacles = _groups.Where(other => other != group).Select(other => other.SnapRect)
            .Concat(GetLoose().Where(other => other != window && other != anchor).Select(other => other.SnapRect)).ToList();

        var screen = new Rect2(Vector2.Zero, window.GetViewportRect().Size);
        var place = new Rect2(anchor.SnapRect.Position + _parkedOffset, window.SnapRect.Size);
        bool isFree = screen.Encloses(place) && !StoreSnapper.CoversAny(place, members) && !StoreSnapper.CoversAny(place, obstacles)
            && members.Any(member => StoreSnapper.AreJoined(place, member));
        Vector2? corner = isFree ? place.Position : StoreSnapper.FindSlot(place, members, obstacles, screen);

        // Sem lugar em volta do grupo, abre solta onde estava
        if (corner == null) return;

        window.DragTo(window.GlobalPosition + corner.Value - window.SnapRect.Position);
        if (group == null)
            Create(new List<FloatingWindow> { anchor, window });
        else
            group.SetMembers(partners.Append(window).ToList());

        _save.RequestSave();
    }

    // Diz se a barraca faz parte de um grupo
    private bool IsGrouped(FloatingWindow store)
    {
        return FindGroup(store) != null;
    }

    // Põe a barraca solta no grupo em que ela entrou o bastante. O offset é o movimento pedido
    public void TryEnter(FloatingWindow store, Vector2 offset)
    {
        if (IsGrouped(store)) return;

        var area = new Rect2(store.VisibleRect.Position + offset, store.VisibleRect.Size);
        StoreGroup target = _groups.Where(group => StoreSnapper.GetCoverage(area, group.Frame) >= JoinCoverage)
            .MaxBy(group => StoreSnapper.GetCoverage(area, group.Frame));

        target?.SetMembers(target.Members.Append(store).ToList());
    }

    // Tira a barraca do grupo quando ela não encosta em nenhuma das outras e já saiu da área delas.
    // Um grupo não fica com uma barraca só
    public void TryLeave(FloatingWindow store, Vector2 offset)
    {
        StoreGroup group = FindGroup(store);
        if (group == null) return;

        List<FloatingWindow> rest = GetPartners(store).ToList();
        var area = new Rect2(store.SnapRect.Position + offset, store.SnapRect.Size);
        if (rest.Any(member => StoreSnapper.AreJoined(area, member.SnapRect))) return;
        if (rest.Count > 1 && area.Intersects(group.GetFrame(rest))) return;

        RemoveMember(group, store);
    }

    // Ao soltar a barraca dentro de um grupo, sem encaixar ou por cima de outra, ela vai para o lugar livre mais perto
    public void Drop(FloatingWindow store)
    {
        StoreGroup group = FindGroup(store);
        if (group == null) return;

        List<Rect2> members = group.Members.Where(member => member != store).Select(member => member.SnapRect).ToList();
        if (members.Any(member => StoreSnapper.AreJoined(store.SnapRect, member)) && !StoreSnapper.CoversAny(store.SnapRect, members)) return;

        List<Rect2> obstacles = GetSnapTargets(store).Except(members).ToList();
        var screen = new Rect2(Vector2.Zero, store.GetViewportRect().Size);
        Vector2? slot = StoreSnapper.FindSlot(store.SnapRect, members, obstacles, screen)
            ?? StoreSnapper.FindSlot(store.SnapRect, members, new List<Rect2>(), screen);
        if (slot == null) return;

        store.DragTo(store.GlobalPosition + slot.Value - store.SnapRect.Position);
        SoundManager.Play(Sfx.Snap);
        store.Bounce(0.03f);
        _save.RequestSave();
    }

    // Junta em grupos novos as barracas soltas que estão encaixadas
    private void FormGroups()
    {
        foreach (List<FloatingWindow> cluster in FindClusters(GetLoose()))
        {
            Create(cluster);
            _save.RequestSave();
        }
    }

    // Cria um grupo
    private void Create(List<FloatingWindow> members)
    {
        var group = new StoreGroup { Name = "StoreGroup" };
        group.SetMembers(members);
        GetParent().AddChild(group);
        _groups.Add(group);
    }

    // Tira uma janela do grupo, que não fica com uma só
    private void RemoveMember(StoreGroup group, FloatingWindow window)
    {
        group.SetMembers(group.Members.Where(member => member != window).ToList());
        if (group.Members.Count < 2)
            Remove(group);
    }

    // Lugar de uma janela em relação à barraca do grupo em que ela encosta, ou à primeira se não encosta em nenhuma
    private static (string Anchor, Vector2 Offset) GetPlace(FloatingWindow window, StoreGroup group)
    {
        List<FoodStore> stores = group.Members.OfType<FoodStore>().ToList();
        FoodStore anchor = stores.FirstOrDefault(store => StoreSnapper.AreJoined(store.SnapRect, window.SnapRect)) ?? stores[0];
        return (anchor.SaveId, window.SnapRect.Position - anchor.SnapRect.Position);
    }

    // Desfaz um grupo. As barracas ficam onde estão
    private void Remove(StoreGroup group)
    {
        _groups.Remove(group);
        group.QueueFree();
    }

    // Procura o grupo de uma barraca, ou nulo
    private StoreGroup FindGroup(FloatingWindow store)
    {
        return _groups.FirstOrDefault(group => group.Members.Contains(store));
    }

    // Barracas que não estão em nenhum grupo
    private List<FloatingWindow> GetLoose()
    {
        return Windows.Where(store => !IsGrouped(store)).ToList();
    }

    // Refaz os grupos salvos, assim que todas as barracas estiverem na cena. Devolve falso enquanto não estiverem
    private bool TryLoad()
    {
        if (_isLoaded) return true;

        List<FoodStore> stores = GetTree().GetNodesInGroup(FoodStore.GroupName).OfType<FoodStore>().ToList();
        if (stores.Count < GetParent().GetChildren().OfType<StoreManager>().First().Count) return false;

        _isLoaded = true;
        _parkedAnchor = _save.Data.GetValue(Section, ParkedAnchorKey, "").AsString();
        _parkedOffset = _save.Data.GetValue(Section, ParkedOffsetKey, Vector2.Zero).AsVector2();
        foreach (string line in _save.Data.GetValue(Section, MembersKey, System.Array.Empty<string>()).AsStringArray())
        {
            string[] ids = line.Split(',');
            List<FloatingWindow> members = stores.Where(store => ids.Contains(store.SaveId) && !IsGrouped(store)).ToList<FloatingWindow>();
            if (members.Count > 1)
                Create(members);
        }

        return true;
    }

    // Guarda quais barracas estão em cada grupo
    private void WriteSave(ConfigFile data)
    {
        if (IsEnabled && !_isLoaded) return;

        // O menu começa fechado, então o que fica no save é o lugar dele em relação a uma barraca
        FloatingWindow menu = MainMenuWindow.Find(GetTree());
        StoreGroup menuGroup = menu == null ? null : FindGroup(menu);
        (string anchor, Vector2 offset) = menuGroup == null ? (_parkedAnchor, _parkedOffset) : GetPlace(menu, menuGroup);
        data.SetValue(Section, ParkedAnchorKey, anchor);
        data.SetValue(Section, ParkedOffsetKey, offset);

        data.SetValue(Section, MembersKey, _groups.Select(group => group.Members.OfType<FoodStore>().Select(store => store.SaveId).ToArray())
            .Where(ids => ids.Length > 1).Select(ids => string.Join(",", ids)).ToArray());
    }

    // Separa as barracas em conjuntos ligados, direto ou através de outra. Barraca sozinha não forma grupo
    public static List<List<FloatingWindow>> FindClusters(List<FloatingWindow> stores)
    {
        var clusters = new List<List<FloatingWindow>>();
        var remaining = new List<FloatingWindow>(stores);
        while (remaining.Count > 0)
        {
            var cluster = new List<FloatingWindow> { remaining[0] };
            remaining.RemoveAt(0);

            // A lista cresce durante o laço, então as vizinhas das vizinhas também entram
            for (int i = 0; i < cluster.Count; i++)
            {
                Rect2 area = cluster[i].SnapRect;
                List<FloatingWindow> joined = remaining.Where(store => StoreSnapper.AreJoined(area, store.SnapRect)).ToList();
                cluster.AddRange(joined);
                remaining.RemoveAll(joined.Contains);
            }

            if (cluster.Count > 1)
                clusters.Add(cluster);
        }

        return clusters;
    }
}
