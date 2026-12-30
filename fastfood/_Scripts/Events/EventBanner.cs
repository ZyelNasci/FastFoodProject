using Godot;
using System.Collections.Generic;
using System.Linq;

// Nome do evento, que salta no alto da tela, fica um pouco e some
public partial class EventBanner : Label
{
    /// <summary>Distância até o alto da tela, em pixels.</summary>
    [Export] public float Top { get; private set; } = 60f;

    /// <summary>Tempo na tela antes de começar a sumir, em segundos.</summary>
    [Export] public float HoldDuration { get; private set; } = 2f;

    // Mostra o texto no meio da tela, na largura
    public void Play(string text)
    {
        Text = text;
        Size = GetMinimumSize();
        Position = new Vector2((GetViewportRect().Size.X - Size.X * Scale.X) / 2f, FindFreeTop()).Round();
        Juice.Of(this).PopIn();
        Juice.Of(this).Twist(0.15f);

        Tween tween = CreateTween();
        tween.TweenInterval(HoldDuration);
        tween.TweenProperty(this, "self_modulate:a", 0f, 0.4f);
        tween.TweenCallback(Callable.From(QueueFree));
    }

    // Altura livre mais alta, embaixo dos avisos que já estão na tela
    private float FindFreeTop()
    {
        List<float> taken = GetParent().GetChildren().OfType<EventBanner>().Where(banner => banner != this).Select(banner => banner.Position.Y).ToList();
        float top = Top;
        while (taken.Any(other => Mathf.Abs(other - top) < 1f))
            top += Mathf.Round(Size.Y * Scale.Y);

        return top;
    }
}
