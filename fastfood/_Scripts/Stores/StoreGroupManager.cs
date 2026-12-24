using Godot;
using System.Collections.Generic;
using System.Linq;

// Controla os grupos de barracas. Duas barracas soltas que se encaixam formam um grupo. Para entrar num grupo pronto,
// a barraca precisa ser puxada para dentro da área dele: encostar por fora só encaixa.
// Tudo acontece durante o arrasto, e a moldura vai se ajustando
public partial class StoreGroupManager : Node
{
    private const string GroupName = "StoreGroupManager";
    private const string EnabledKey = "store_groups";
    private const string Section = "player";
    private const string MembersKey = "groups";

    // Quanto da barraca precisa estar dentro da área do grupo para ela entrar, de 0 a 1
    private const float JoinCoverage = 0.25f;

    // Diz se as barracas encaixadas formam grupos
    public bool IsEnabled { get; private set; }

    private readonly List<StoreGroup> _groups = new();
    private SaveManager _save;
    private bool _isLoaded;

    // Todas as barracas da cena
    private List<FoodStore> Stores => GetTree().GetNodesInGroup(FoodStore.GroupName).OfType<FoodStore>().ToList();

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

    // Forma os grupos novos e ajusta as molduras a cada quadro
    public override void _Process(double delta)
    {
        if (!IsEnabled || !TryLoad()) return;

        FormGroups();

        // Com algo na mão, a correção espera o jogador soltar, para nada fugir do mouse
        bool isMoving = _groups.Any(group => group.IsDragging) || Stores.Any(store => store.IsHeld);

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
            foreach (StoreGroup group in _groups.ToList())
                Remove(group);
        }

        _save.Data.SetValue(SaveManager.SettingsSection, EnabledKey, enabled);
        _save.RequestSave();
    }

    // Áreas em que uma barraca ou um grupo encaixa: a moldura dos outros grupos, as barracas soltas e as do próprio grupo
    public List<Rect2> GetSnapTargets(Node moving)
    {
        StoreGroup own = moving is FoodStore store ? FindGroup(store) : moving as StoreGroup;
        IEnumerable<FoodStore> stores = GetLoose();
        if (moving is FoodStore && own != null)
            stores = stores.Concat(own.Members);

        return _groups.Where(group => group != own).Select(group => group.SnapRect)
            .Concat(stores.Where(other => other != moving).Select(other => other.SnapRect)).ToList();
    }

    // Diz se a barraca faz parte de um grupo
    private bool IsGrouped(FoodStore store)
    {
        return FindGroup(store) != null;
    }

    // Põe a barraca solta no grupo em que ela entrou o bastante. O offset é o movimento pedido
    public void TryEnter(FoodStore store, Vector2 offset)
    {
        if (IsGrouped(store)) return;

        var area = new Rect2(store.VisibleRect.Position + offset, store.VisibleRect.Size);
        StoreGroup target = _groups.Where(group => StoreSnapper.GetCoverage(area, group.Frame) >= JoinCoverage)
            .MaxBy(group => StoreSnapper.GetCoverage(area, group.Frame));

        target?.SetMembers(target.Members.Append(store).ToList());
    }

    // Tira a barraca do grupo quando ela não encosta em nenhuma das outras e já saiu da área delas.
    // Um grupo não fica com uma barraca só
    public void TryLeave(FoodStore store, Vector2 offset)
    {
        StoreGroup group = FindGroup(store);
        if (group == null) return;

        List<FoodStore> rest = group.Members.Where(member => member != store).ToList();
        var area = new Rect2(store.SnapRect.Position + offset, store.SnapRect.Size);
        if (rest.Any(member => StoreSnapper.AreJoined(area, member.SnapRect))) return;
        if (rest.Count > 1 && area.Intersects(group.GetFrame(rest))) return;

        group.SetMembers(rest);
        if (rest.Count < 2)
            Remove(group);
    }

    // Ao soltar a barraca dentro de um grupo, sem encaixar ou por cima de outra, ela vai para o lugar livre mais perto
    public void Drop(FoodStore store)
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
        Juice.Of(store).Punch(0.03f);
        _save.RequestSave();
    }

    // Junta em grupos novos as barracas soltas que estão encaixadas
    private void FormGroups()
    {
        foreach (List<FoodStore> cluster in FindClusters(GetLoose()))
        {
            Create(cluster);
            _save.RequestSave();
        }
    }

    // Cria um grupo
    private void Create(List<FoodStore> members)
    {
        var group = new StoreGroup { Name = "StoreGroup" };
        group.SetMembers(members);
        GetParent().AddChild(group);
        _groups.Add(group);
    }

    // Desfaz um grupo. As barracas ficam onde estão
    private void Remove(StoreGroup group)
    {
        _groups.Remove(group);
        group.QueueFree();
    }

    // Procura o grupo de uma barraca, ou nulo
    private StoreGroup FindGroup(FoodStore store)
    {
        return _groups.FirstOrDefault(group => group.Members.Contains(store));
    }

    // Barracas que não estão em nenhum grupo
    private List<FoodStore> GetLoose()
    {
        return Stores.Where(store => !IsGrouped(store)).ToList();
    }

    // Refaz os grupos salvos, assim que todas as barracas estiverem na cena. Devolve falso enquanto não estiverem
    private bool TryLoad()
    {
        if (_isLoaded) return true;

        List<FoodStore> stores = Stores;
        if (stores.Count < GetParent().GetChildren().OfType<StoreManager>().First().Count) return false;

        _isLoaded = true;
        foreach (string line in _save.Data.GetValue(Section, MembersKey, System.Array.Empty<string>()).AsStringArray())
        {
            string[] ids = line.Split(',');
            List<FoodStore> members = stores.Where(store => ids.Contains(store.SaveId) && !IsGrouped(store)).ToList();
            if (members.Count > 1)
                Create(members);
        }

        return true;
    }

    // Guarda quais barracas estão em cada grupo
    private void WriteSave(ConfigFile data)
    {
        if (IsEnabled && !_isLoaded) return;

        data.SetValue(Section, MembersKey, _groups.Select(group => string.Join(",", group.Members.Select(store => store.SaveId))).ToArray());
    }

    // Separa as barracas em conjuntos ligados, direto ou através de outra. Barraca sozinha não forma grupo
    private static List<List<FoodStore>> FindClusters(List<FoodStore> stores)
    {
        var clusters = new List<List<FoodStore>>();
        var remaining = new List<FoodStore>(stores);
        while (remaining.Count > 0)
        {
            var cluster = new List<FoodStore> { remaining[0] };
            remaining.RemoveAt(0);

            // A lista cresce durante o laço, então as vizinhas das vizinhas também entram
            for (int i = 0; i < cluster.Count; i++)
            {
                Rect2 area = cluster[i].SnapRect;
                List<FoodStore> joined = remaining.Where(store => StoreSnapper.AreJoined(area, store.SnapRect)).ToList();
                cluster.AddRange(joined);
                remaining.RemoveAll(joined.Contains);
            }

            if (cluster.Count > 1)
                clusters.Add(cluster);
        }

        return clusters;
    }
}
