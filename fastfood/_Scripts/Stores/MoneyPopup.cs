using Godot;

// Valor ganho numa entrega, que sobe e some
public partial class MoneyPopup : Label
{
    /// <summary>Quanto o texto sobe, em pixels.</summary>
    [Export] public float Rise { get; private set; } = 26f;

    /// <summary>Duração da subida, em segundos.</summary>
    [Export] public float Duration { get; private set; } = 0.9f;

    /// <summary>Cor do texto quando é uma gorjeta ou veio de um cliente VIP.</summary>
    [Export] public Color TipColor { get; private set; } = new(1f, 0.85f, 0.2f);

    // Mostra o valor subindo, centralizado na posição pedida. A gorjeta tem a palavra gorjeta, e uma sequência mostra quantas entregas tem
    public void Play(double value, Vector2 position, bool isTip, bool isGolden, int streak)
    {
        Text = isTip ? LanguageManager.Translate("Tip +{0}", MoneyManager.Format(value)) : "+" + MoneyManager.Format(value);
        if (streak > 1)
            Text += $" x{streak}";
        if (isTip || isGolden)
            AddThemeColorOverride("font_color", TipColor);

        Size = GetMinimumSize();
        Position = (position - Size / 2f).Round();

        // Salta de pequeno para o tamanho normal, passando um pouco dele
        PivotOffset = Size / 2f;
        Scale = Vector2.One * 0.3f;
        CreateTween().TweenProperty(this, "scale", Vector2.One, 0.25f).SetTrans(Tween.TransitionType.Back).SetEase(Tween.EaseType.Out);

        Tween tween = CreateTween();
        tween.TweenProperty(this, "position:y", Position.Y - Rise, Duration).SetTrans(Tween.TransitionType.Quad).SetEase(Tween.EaseType.Out);
        tween.Parallel().TweenProperty(this, "modulate:a", 0f, Duration * 0.4f).SetDelay(Duration * 0.6f);
        tween.TweenCallback(Callable.From(QueueFree));
    }
}
