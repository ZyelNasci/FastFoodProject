using Godot;
using System.Collections.Generic;
using System.Linq;

// Balão de fala com os ícones do que ainda falta entregar, com a quantidade nos repetidos, como "2x". A posição do nó é a ponta do balão
public partial class SpeechBubble : Node2D
{
    // Velocidade do sobe e desce de 1 pixel, em radianos por segundo
    private const float BobSpeed = 3f;

    // Com esta quantidade de produtos ou mais, os ícones ficam um por cima do outro, para o balão ficar estreito
    private const int TightCount = 3;

    // Espaço entre os ícones apertados, em pixels. Negativo faz um cobrir parte do outro
    private const int TightSeparation = -6;

    /// <summary>Quantidades dos produtos repetidos, uma do lado da outra: 2x, 3x e assim por diante.</summary>
    [Export] public Texture2D CountTexture { get; private set; }

    /// <summary>Quantas quantidades há na imagem.</summary>
    [Export(PropertyHint.Range, "1,8,1")] public int CountFrames { get; private set; } = 2;

    // Até onde o balão pode ir para cada lado, em relação à ponta
    public float MinX { get; set; } = float.NegativeInfinity;
    public float MaxX { get; set; } = float.PositiveInfinity;

    private readonly Dictionary<FoodData, TextureRect> _iconOf = new();
    private PanelContainer _panel;
    private HBoxContainer _icons;
    private Sprite2D _tail;
    private Juice _juice;
    private FoodData _highlighted;
    private int _separation;
    private float _baseY;
    private float _time;

    // Guarda as partes do balão
    public override void _Ready()
    {
        _panel = GetNode<PanelContainer>("Panel");
        _icons = GetNode<HBoxContainer>("Panel/Icons");
        _separation = _icons.GetThemeConstant("separation");
        _tail = GetNode<Sprite2D>("Tail");
        _juice = Juice.Of(this);
        _baseY = Position.Y;
    }

    // Flutua de leve, sempre em pixels inteiros
    public override void _Process(double delta)
    {
        if (!Visible) return;

        _time += (float)delta;
        Position = new Vector2(Position.X, _baseY + Mathf.Round(Mathf.Sin(_time * BobSpeed) * 0.9f));
    }

    // Mostra um ícone por produto diferente. Sem produtos, o balão some
    public void ShowItems(IReadOnlyCollection<FoodData> items)
    {
        _iconOf.Clear();
        foreach (Node icon in _icons.GetChildren())
        {
            _icons.RemoveChild(icon);
            icon.QueueFree();
        }

        List<FoodData> arranged = Arrange(items.Distinct().ToList());
        for (int i = 0; i < arranged.Count; i++)
        {
            FoodData item = arranged[i];
            var icon = new TextureRect
            {
                Texture = item.Texture,
                StretchMode = TextureRect.StretchModeEnum.KeepCentered,
                MouseFilter = Control.MouseFilterEnum.Ignore
            };
            _icons.AddChild(icon);
            _iconOf[item] = icon;

            int count = items.Count(other => other == item);
            if (count > 1)
                AddCount(icon, count, i, arranged.Count);
        }

        TightenIcons();
        Visible = items.Count > 0;
        FitToIcons();
        Highlight(_highlighted);
    }

    // Mostra a quantidade embaixo de um ícone. Com os ícones apertados, ela vai para o lado que o do meio não cobre
    private void AddCount(TextureRect icon, int count, int index, int total)
    {
        var size = new Vector2(CountTexture.GetWidth() / CountFrames, CountTexture.GetHeight());
        int frame = Mathf.Min(count - 2, CountFrames - 1);
        float side = total < TightCount || index == total - 1 ? 1f : index == 0 ? 0f : 0.5f;
        float x = Mathf.Round((icon.GetCombinedMinimumSize().X - size.X) * side + (side - 0.5f) * 4f);
        icon.AddChild(new TextureRect
        {
            Texture = new AtlasTexture { Atlas = CountTexture, Region = new Rect2(frame * size.X, 0f, size) },
            AnchorTop = 1f,
            AnchorBottom = 1f,
            OffsetLeft = x,
            OffsetRight = x + size.X,
            OffsetTop = 2f - size.Y,
            OffsetBottom = 2f,
            MouseFilter = Control.MouseFilterEnum.Ignore
        });
    }

    // Abre o balão a partir da ponta, com os ícones aparecendo um depois do outro
    public void PopIn()
    {
        _juice.PopIn();

        float delay = 0.08f;
        foreach (TextureRect icon in _iconOf.Values)
        {
            Juice.Of(icon).PopIn(delay);
            delay += 0.09f;
        }
    }

    // Tira um produto entregue, com um brilho no lugar dele, e mostra os que faltam
    public void TakeItem(FoodData item, IReadOnlyCollection<FoodData> remaining)
    {
        if (_iconOf.TryGetValue(item, out TextureRect icon))
        {
            Vector2 center = _panel.Position + _icons.Position + icon.Position + icon.Size / 2f;
            PixelBurst.Play(GetParent(), BurstType.Sparkles, Position + center);
        }

        ShowItems(remaining);
        _juice.Punch(0.18f);
    }

    // Deixa maior o ícone de um produto, e os outros normais. Com nulo, nenhum fica maior
    public void Highlight(FoodData item)
    {
        _highlighted = item;
        foreach (var (food, icon) in _iconOf)
            Juice.Of(icon).HoldScale(Vector2.One * (food == item ? 1.3f : 1f));
    }

    // Balança o balão, para chamar a atenção
    public void Wiggle()
    {
        _juice.Twist(0.1f);
    }

    // Com os ícones apertados, põe o mais estreito no meio, para ele cobrir pouco dos outros e nenhum sumir
    private static List<FoodData> Arrange(List<FoodData> items)
    {
        if (items.Count < TightCount) return items;

        FoodData narrowest = items.MinBy(item => item.Texture.GetWidth());
        List<FoodData> arranged = items.Where(item => item != narrowest).ToList();
        arranged.Insert(items.Count / 2, narrowest);
        return arranged;
    }

    // Aperta os ícones quando são muitos, com o do meio na frente dos outros. Com poucos, volta ao espaço normal
    private void TightenIcons()
    {
        int count = _icons.GetChildCount();
        bool isTight = count >= TightCount;
        _icons.AddThemeConstantOverride("separation", isTight ? TightSeparation : _separation);

        for (int i = 0; i < count; i++)
            _icons.GetChild<TextureRect>(i).ShowBehindParent = isTight && i != count / 2;
    }

    // Ajusta o tamanho do balão aos ícones, centralizado em cima da ponta. Perto da borda da barraca, ele vai para o lado, para não sair dela
    private void FitToIcons()
    {
        Vector2 size = _panel.GetCombinedMinimumSize();
        float tailHeight = _tail.Texture.GetHeight() - 1;

        _panel.Size = size;
        _panel.Position = new Vector2(Mathf.Round(Mathf.Clamp(-size.X / 2f, MinX, MaxX - size.X)), -size.Y - tailHeight);
    }
}
