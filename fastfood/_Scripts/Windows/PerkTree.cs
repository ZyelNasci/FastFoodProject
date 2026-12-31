using Godot;
using System.Collections.Generic;
using System.Linq;

// Árvore de vantagens permanentes: cria uma bolha para cada uma, desenha as linhas entre elas e faz as linhas acenderem na compra.
// Ela é maior que a tela de prestígio: fica dentro de um PanView, que se arrasta com o mouse
// O meio do começo da árvore fica no nó Start
public partial class PerkTree : Control
{
    // Distância entre os pontos das linhas, em pixels, e a rapidez com que a luz anda por elas, em pontos por segundo
    private const float DotStep = 6f;
    private const float DotSpeed = 5f;

    // Tempo que uma linha leva para acender até a bolha que ela abre, em segundos
    private const float GrowTime = 0.45f;

    // Estrelas que piscam no fundo
    private const int TwinkleCount = 110;

    // Espaço em volta das bolhas, do meio delas até o fim da área que dá para ver, em pixels. Embaixo cabem o nome e o preço
    private static readonly Vector2 TopLeftMargin = new(56f, 52f);
    private static readonly Vector2 BottomRightMargin = new(56f, 56f);

    private static readonly Color OwnedColor = new("ffd23f");
    private static readonly Color OwnedLight = new("fff6c8");
    private static readonly Color OpenColor = new("b9a5f2");
    private static readonly Color LockedColor = new("4b3a78");

    /// <summary>Cena usada para criar cada bolha.</summary>
    [Export] public PackedScene BubbleScene { get; private set; }

    private readonly List<PerkBubble> _bubbles = new();

    // Quanto da linha até cada bolha recém-aberta já acendeu, de 0 a 1
    private readonly Dictionary<PerkData, float> _growing = new();
    private readonly List<(Vector2 Position, float Phase)> _twinkles = new();
    private PrestigeManager _prestige;
    private PanView _view;
    private float _time;

    private Vector2 StartPosition => GetNode<Node2D>("Start").Position;

    // Cria as bolhas e sorteia as estrelas do fundo
    public override void _Ready()
    {
        _prestige = GetNode<PrestigeManager>("/root/PrestigeManager");
        _view = GetParent<PanView>();
        foreach (PerkData perk in GetNode<ContentCatalog>("/root/ContentCatalog").Perks)
        {
            var bubble = BubbleScene.Instantiate<PerkBubble>();
            bubble.Name = perk.Id;
            AddChild(bubble);
            bubble.Setup(_prestige, perk, _view);
            _bubbles.Add(bubble);
        }

        Rect2 sky = GetArea();
        _view.ContentArea = sky;
        for (int i = 0; i < TwinkleCount; i++)
        {
            var place = new Vector2((float)GD.RandRange(0.0, sky.Size.X), (float)GD.RandRange(0.0, sky.Size.Y));
            _twinkles.Add(((sky.Position + place).Round(), GD.Randf() * Mathf.Tau));
        }

        _prestige.PerkBought += OnPerkBought;
    }

    // Deixa de acompanhar as compras ao sair da cena
    public override void _ExitTree()
    {
        _prestige.PerkBought -= OnPerkBought;
    }

    // Anda com as luzes e, quando uma linha chega na bolha, ela abre
    public override void _Process(double delta)
    {
        _time += (float)delta;
        foreach (PerkData perk in _growing.Keys.ToList())
        {
            _growing[perk] += (float)delta / GrowTime;
            if (_growing[perk] < 1f) continue;

            _growing.Remove(perk);
            Reveal(_bubbles.First(bubble => bubble.Perk == perk));
        }

        QueueRedraw();
    }

    // Área que junta todas as bolhas, com o espaço em volta
    private Rect2 GetArea()
    {
        var area = new Rect2(StartPosition, Vector2.Zero);
        foreach (PerkBubble bubble in _bubbles)
            area = area.Expand(bubble.Perk.Position);

        return new Rect2(area.Position - TopLeftMargin, area.Size + TopLeftMargin + BottomRightMargin);
    }

    // Atualiza as bolhas. As que uma linha ainda está abrindo esperam ela chegar
    public void Refresh()
    {
        foreach (PerkBubble bubble in _bubbles.Where(bubble => !_growing.ContainsKey(bubble.Perk)))
            bubble.Refresh();
    }

    // Volta para o meio da árvore e faz todas as bolhas aparecerem, das mais perto do começo para as mais longe
    public void PlayOpening()
    {
        _view.CenterOn(StartPosition);
        _growing.Clear();
        Refresh();
        foreach (PerkBubble bubble in _bubbles)
            Juice.Of(bubble).PopIn(bubble.Perk.Position.DistanceTo(StartPosition) * 0.0015f);
    }

    // Festeja a compra e começa a acender as linhas até as bolhas que ela abriu
    private void OnPerkBought(PerkData perk)
    {
        if (!IsVisibleInTree()) return;

        foreach (PerkBubble bubble in _bubbles)
        {
            if (bubble.Perk == perk)
                bubble.Celebrate();
            else if (bubble.Perk.IsChildOf(perk) && !_prestige.IsOwned(bubble.Perk))
                _growing[bubble.Perk] = 0f;
        }
    }

    // Abre uma bolha, com um pulinho
    private static void Reveal(PerkBubble bubble)
    {
        bubble.Refresh();
        SoundManager.Play(Sfx.Snap, 1.2f);
        Juice.Of(bubble).Punch(0.25f);
        PixelBurst.Play(bubble.GetParent(), BurstType.Sparkles, bubble.Perk.Position);
    }

    // Desenha as estrelas do fundo e as linhas, que ficam atrás das bolhas
    public override void _Draw()
    {
        foreach (var (position, phase) in _twinkles)
        {
            float light = Mathf.Sin(_time * 1.5f + phase);
            if (light < 0.2f) continue;

            DrawRect(new Rect2(position, Vector2.One), new Color(1f, 1f, 1f, light * 0.8f));
            if (light > 0.92f)
            {
                DrawRect(new Rect2(position + new Vector2(-1f, 0f), new Vector2(3f, 1f)), new Color(1f, 1f, 1f, 0.5f));
                DrawRect(new Rect2(position + new Vector2(0f, -1f), new Vector2(1f, 3f)), new Color(1f, 1f, 1f, 0.5f));
            }
        }

        foreach (PerkBubble bubble in _bubbles)
        {
            if (bubble.Perk.Parents.Length == 0)
                DrawLink(StartPosition, true, bubble.Perk);

            foreach (PerkData parent in bubble.Perk.Parents)
                DrawLink(parent.Position, _prestige.IsOwned(parent), bubble.Perk);
        }
    }

    // Desenha uma linha de pontos até uma bolha: apagada, aberta ou acesa, com uma luz que anda por ela
    private void DrawLink(Vector2 from, bool isFromOwned, PerkData to)
    {
        bool isOwned = isFromOwned && _prestige.IsOwned(to);
        float grown = _growing.TryGetValue(to, out float progress) ? progress : 1f;
        int count = Mathf.Max(Mathf.RoundToInt(from.DistanceTo(to.Position) / DotStep), 1);
        for (int i = 0; i <= count; i++)
        {
            Vector2 point = from.Lerp(to.Position, (float)i / count).Round();
            if (_bubbles.Any(bubble => bubble.IsOverText(point))) continue;

            bool isLit = isFromOwned && (float)i / count <= grown;
            Color color = !isLit ? LockedColor : isOwned ? OwnedColor : OpenColor;
            bool isBright = isLit && Mathf.PosMod(i - _time * DotSpeed, 6f) < 1f;
            if (isBright)
                color = isOwned ? OwnedLight : Colors.White;

            float size = isOwned || isBright ? 3f : 2f;
            DrawRect(new Rect2(point - Vector2.One, Vector2.One * size), color);
        }
    }
}
