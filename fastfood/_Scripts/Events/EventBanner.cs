using Godot;
using System.Linq;

// Nome do evento ou da conquista, que salta no alto da tela, fica um pouco e some. Pode ter uma lista menor embaixo
public partial class EventBanner : Label
{
    /// <summary>Distância até o alto da tela, em pixels.</summary>
    [Export] public float Top { get; private set; } = 60f;

    /// <summary>Tempo na tela antes de começar a sumir, em segundos.</summary>
    [Export] public float HoldDuration { get; private set; } = 2f;

    /// <summary>Tempo a mais na tela para cada linha da lista, em segundos.</summary>
    [Export] public float HoldPerLine { get; private set; } = 0.4f;

    // Fim do aviso na tela, contando a lista
    private float Bottom => Position.Y + Height;

    // Altura na tela, contando a lista
    private float Height => (Size.Y + (_list.Visible ? _list.Size.Y * _list.Scale.Y : 0f)) * Scale.Y;

    private Label _list;

    // Mostra o texto no meio da tela, na largura, com as linhas da lista embaixo
    public void Play(string text, params string[] lines)
    {
        _list = GetNode<Label>("List");
        _list.Visible = lines.Length > 0;
        _list.Text = string.Join("\n", lines);
        _list.Size = _list.GetMinimumSize();

        Text = text;
        Size = GetMinimumSize();
        _list.Position = new Vector2((Size.X - _list.Size.X * _list.Scale.X) / 2f, Size.Y).Round();
        Position = new Vector2((GetViewportRect().Size.X - Size.X * Scale.X) / 2f, FindFreeTop()).Round();
        Juice.Of(this).PopIn();
        Juice.Of(this).Twist(0.15f);

        Tween tween = CreateTween();
        tween.TweenInterval(HoldDuration + HoldPerLine * lines.Length);
        tween.TweenProperty(this, "self_modulate:a", 0f, 0.4f);
        tween.Parallel().TweenProperty(_list, "self_modulate:a", 0f, 0.4f);
        tween.TweenCallback(Callable.From(QueueFree));
    }

    // Altura livre mais alta, embaixo dos avisos que já estão na tela
    private float FindFreeTop()
    {
        float top = Top;
        foreach (EventBanner other in GetParent().GetChildren().OfType<EventBanner>().Where(banner => banner != this).OrderBy(banner => banner.Position.Y))
        {
            if (top + Height > other.Position.Y && top < other.Bottom)
                top = other.Bottom;
        }

        return Mathf.Round(top);
    }
}
