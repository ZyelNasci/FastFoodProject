using Godot;
using System;

// Visor com o dinheiro de uma barraca ou com a segunda moeda. O número corre até o valor novo, e brilha quando ganha ou gasta
public partial class MoneyCounter : Label
{
    /// <summary>Tempo que o número leva para chegar no valor novo, em segundos.</summary>
    [Export] public float RollDuration { get; private set; } = 0.5f;

    /// <summary>Cor do brilho ao ganhar.</summary>
    [Export] public Color GainColor { get; private set; } = new(0.9f, 1f, 0.75f);

    /// <summary>Cor do brilho ao gastar.</summary>
    [Export] public Color SpendColor { get; private set; } = new(1f, 0.25f, 0.2f);

    private Wallet _wallet;
    private Func<double, string> _format;
    private Color _normalColor;
    private double _shown;
    private Tween _roll;

    // Prepara a cor. O valor aparece quando alguém diz o que acompanhar
    public override void _Ready()
    {
        // Uma cópia só deste visor, para o brilho não aparecer nos outros
        LabelSettings = (LabelSettings)LabelSettings.Duplicate();
        _normalColor = LabelSettings.FontColor;
    }

    // Mostra o total de uma carteira e passa a acompanhar as mudanças. O format escreve o valor com o símbolo da moeda
    public void Follow(Wallet wallet, Func<double, string> format)
    {
        _wallet = wallet;
        _format = format;
        _wallet.Changed += OnTotalChanged;
        Write(_wallet.Total);
    }

    // Deixa de acompanhar o dinheiro ao sair da cena
    public override void _ExitTree()
    {
        if (_wallet != null)
            _wallet.Changed -= OnTotalChanged;
    }

    // Reescreve o valor ao trocar o idioma, porque os separadores mudam
    public override void _Notification(int what)
    {
        if (what == NotificationTranslationChanged && _wallet != null)
            Write(_shown);
    }

    // Dá um pulinho, como quando chega uma moeda
    public void Bump()
    {
        Juice juice = Juice.Of(this);
        juice.Pivot = new Vector2(0f, Size.Y / 2f);
        juice.Punch(0.1f);
    }

    // Faz o número correr até o total novo
    private void OnTotalChanged(double total)
    {
        bool isSpending = total < _shown;
        double from = _shown;
        LabelSettings.FontColor = isSpending ? SpendColor : GainColor;
        if (isSpending)
            Juice.Of(this).Shake(new Vector2(2f, 0f));

        _roll?.Kill();
        _roll = CreateTween().SetTrans(Tween.TransitionType.Quad).SetEase(Tween.EaseType.Out);
        _roll.TweenMethod(Callable.From<double>(progress => Write(progress >= 1.0 ? total : from + (total - from) * progress)), 0.0, 1.0, RollDuration);
        _roll.Parallel().TweenProperty(LabelSettings, "font_color", _normalColor, RollDuration);
    }

    // Escreve um valor
    private void Write(double value)
    {
        _shown = value;
        Text = _format(value);
    }
}
