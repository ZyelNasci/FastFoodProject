using Godot;
using System;
using System.Collections.Generic;
using System.Linq;

// Balão que explica o que está embaixo do mouse. Aparece ao lado da janela, apontando para o item. Fica na cena principal.
// Para um controle ter balão, use InfoBalloon.Attach
public partial class InfoBalloon : PanelContainer
{
    // Comprimento da ponta do balão, em pixels dele
    private const int TailLength = 5;

    /// <summary>Tempo com o mouse parado no item até o balão aparecer, em segundos.</summary>
    [Export] public float Delay { get; private set; } = 0.2f;

    /// <summary>Cor de dentro da ponta, igual à do balão.</summary>
    [Export] public Color FillColor { get; private set; } = new("fff0cf");

    /// <summary>Cor do contorno da ponta, igual à do balão.</summary>
    [Export] public Color LineColor { get; private set; } = new("4a160c");

    // Controles com balão, de onde vem o texto de cada um e as partes em que o mouse abre o balão
    private static readonly Dictionary<Control, (Func<InfoText> GetInfo, Control[] Areas)> Sources = new();

    // Botão de compra de cada controle, para quem tem um
    private static readonly Dictionary<Control, Button> BuyButtons = new();

    private ClickThroughManager _mouse;
    private Label _title;
    private Label _body;
    private Label _values;
    private Control _current;
    private float _wait;
    private bool _isOnLeft;
    private float _tailY;
    private bool _hasStoreTags;

    // Dá um balão a um controle. O texto é lido de novo a cada quadro, então acompanha as compras. Nulo não mostra nada.
    // Com areas, o balão só abre com o mouse nessas partes, mas as etiquetas das lojas continuam valendo para o controle inteiro
    public static void Attach(Control source, Func<InfoText> getInfo, params Control[] areas)
    {
        Sources[source] = (getInfo, areas.Length > 0 ? areas : new[] { source });
        source.TreeExiting += () => Sources.Remove(source);
    }

    // Diz qual é o botão de compra de um controle com balão. Com o mouse nele, as etiquetas mostram quais lojas recebem a compra
    public static void SetBuyButton(Control source, Button button)
    {
        BuyButtons[source] = button;
        source.TreeExiting += () => BuyButtons.Remove(source);
    }

    // Começa escondido
    public override void _Ready()
    {
        _mouse = GetNode<ClickThroughManager>("/root/ClickThroughManager");
        _title = GetNode<Label>("Texts/Title");
        _body = GetNode<Label>("Texts/Body");
        _values = GetNode<Label>("Texts/Values");
        Hide();
    }

    // Acompanha o mouse
    public override void _Process(double delta)
    {
        Follow(_mouse.MousePosition, (float)delta);
    }

    // Troca de item conforme a posição do mouse, e segue o item enquanto ele se mexe
    public void Follow(Vector2 position, float delta)
    {
        Control hovered = FindAt(position);
        if (hovered != _current)
        {
            _current = hovered;
            _wait = Delay;
            Dismiss();
        }

        if (_current == null) return;

        _wait -= delta;
        if (_wait > 0f) return;

        ShowStoreTags(_current, position);
        if (Sources[_current].Areas.Any(area => area.GetGlobalRect().HasPoint(position)))
            ShowFor(_current);
        else
            Hide();
    }

    // Procura o controle com balão que está visível nesta posição, ou nulo
    public Control FindAt(Vector2 position)
    {
        return Sources.Keys.FirstOrDefault(source => source.IsVisibleInTree()
            && source.GetGlobalRect().HasPoint(position)
            && IsInsideScroll(source, position)
            && !PointerPicker.IsCovered(source, position));
    }

    // Mostra o balão de um controle, ou atualiza se ele já está na tela
    public void ShowFor(Control source)
    {
        InfoText info = Sources[source].GetInfo();
        if (info == null)
        {
            Hide();
            return;
        }

        _title.Text = info.Title;
        _body.Text = info.Body;
        _values.Text = info.Values;
        _values.Visible = info.Values != "";
        Place(source);
        if (Visible) return;

        Show();
        Juice juice = Juice.Of(this);
        juice.IsCalm = true;
        juice.PopIn();
    }

    // Esconde o balão e as etiquetas das lojas
    public void Dismiss()
    {
        Hide();
        if (!_hasStoreTags) return;

        _hasStoreTags = false;
        foreach (FoodStore store in GetStores())
            store.Tag.Hide();
    }

    // Desenha a ponta do lado que encosta na janela, coluna por coluna
    public override void _Draw()
    {
        for (int i = 0; i <= TailLength; i++)
        {
            float x = _isOnLeft ? Size.X - 1f + i : -i;
            int half = TailLength - i;
            DrawRect(new Rect2(x, _tailY - half, 1f, half * 2 + 1), LineColor);
            if (half > 0)
                DrawRect(new Rect2(x, _tailY - half + 1, 1f, half * 2 - 1), FillColor);
        }
    }

    // Mostra em cada loja a etiqueta do item, se ele tiver uma. No botão de compra ligado, mostra a etiqueta da compra
    public void ShowStoreTags(Control source, Vector2 position)
    {
        InfoText info = Sources[source].GetInfo();
        if (info?.GetStoreNote == null) return;

        bool isBuying = info.GetBuyNote != null && BuyButtons.TryGetValue(source, out Button button)
            && !button.Disabled && button.GetGlobalRect().HasPoint(position);
        Func<FoodStore, StoreNote> getNote = isBuying ? info.GetBuyNote : info.GetStoreNote;

        _hasStoreTags = true;
        foreach (FoodStore store in GetStores())
            store.Tag.Display(getNote(store));
    }

    // Todas as lojas do jogador
    private IEnumerable<FoodStore> GetStores()
    {
        return GetTree().GetNodesInGroup(FoodStore.GroupName).OfType<FoodStore>();
    }

    // Fica à direita da janela do item, ou do próprio item nas janelas grandes, ou à esquerda se não couber, e sempre dentro da tela
    private void Place(Control source)
    {
        FloatingWindow window = PointerPicker.FindWindow(source);
        Scale = window.Scale;
        Size = GetCombinedMinimumSize();

        Rect2 screen = Screens.At(source.GetGlobalRect());
        Vector2 size = Size * Scale;
        float gap = (TailLength + 1) * Scale.X;
        Rect2 area = window.HasInfoBesideItem ? source.GetGlobalRect() : window.VisibleRect;
        float centerY = source.GetGlobalRect().GetCenter().Y;

        _isOnLeft = area.End.X + gap + size.X > screen.End.X;
        float x = _isOnLeft ? area.Position.X - gap - size.X : area.End.X + gap;
        float y = Mathf.Clamp(centerY - size.Y / 2f, screen.Position.Y, Mathf.Max(screen.End.Y - size.Y, screen.Position.Y));
        GlobalPosition = new Vector2(Mathf.Max(x, screen.Position.X), y).Round();

        // A ponta segue o item, sem chegar nos cantos do balão
        const float corner = TailLength + 2f;
        _tailY = Mathf.Round(Mathf.Clamp((centerY - GlobalPosition.Y) / Scale.Y, corner, Size.Y - corner - 1f));
        Juice.Of(this).Pivot = new Vector2(_isOnLeft ? Size.X : 0f, _tailY);
        QueueRedraw();
    }

    // Diz se a posição está na parte visível da lista com rolagem ou da área que se arrasta, quando o controle está em uma
    private static bool IsInsideScroll(Control source, Vector2 position)
    {
        for (Node node = source.GetParent(); node is Control parent; node = node.GetParent())
        {
            if (parent.ClipContents && !parent.GetGlobalRect().HasPoint(position)) return false;
        }

        return true;
    }
}
