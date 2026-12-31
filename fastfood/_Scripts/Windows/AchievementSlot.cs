using Godot;

// Um nicho da estante de conquistas. Trancado, ele fica no escuro e a imagem só deixa ver o formato. Desbloqueado, acende e brilha.
// O balão diz o que é preciso fazer
public partial class AchievementSlot : TextureRect
{
    // Cor da imagem de uma conquista trancada, que deixa ver só o formato
    private static readonly Color LockedColor = new(0.3f, 0.22f, 0.22f);

    // Brilhos que piscam num nicho aceso, e a parte dele em que aparecem, longe da tábua
    private const int SparkleCount = 3;
    private const float SparkleTime = 2.4f;
    private static readonly Rect2I SparkleArea = new(5, 5, 36, 28);

    // Tamanho do troféu com o mouse em cima
    private const float HoverScale = 1.2f;

    /// <summary>Nicho de uma conquista trancada.</summary>
    [Export] public Texture2D LockedTexture { get; private set; }

    /// <summary>Nicho de uma conquista desbloqueada.</summary>
    [Export] public Texture2D UnlockedTexture { get; private set; }

    public bool IsUnlocked => _achievements.IsUnlocked(_achievement);

    private TextureRect Icon => GetNode<TextureRect>("Icon");

    private AchievementManager _achievements;
    private AchievementData _achievement;
    private float _time;

    // Faz o troféu crescer com o mouse em cima, e sorteia o começo dos brilhos, para os nichos não piscarem juntos
    public override void _Ready()
    {
        _time = GD.Randf() * 100f;
        MouseEntered += () => Juice.Of(Icon).HoldScale(Vector2.One * HoverScale);
        MouseExited += () => Juice.Of(Icon).HoldScale(Vector2.One);
    }

    // Anda com os brilhos. Trancado, não processa
    public override void _Process(double delta)
    {
        _time += (float)delta;
        QueueRedraw();
    }

    // Desenha os brilhos, atrás do troféu. Cada um muda de lugar sempre que apaga
    public override void _Draw()
    {
        if (_achievement == null || !IsUnlocked) return;

        for (int i = 0; i < SparkleCount; i++)
        {
            float age = _time / SparkleTime + (float)i / SparkleCount;
            uint seed = (uint)GD.Hash(new Vector3I(GetIndex(), i, Mathf.FloorToInt(age)));
            Vector2 place = SparkleArea.Position + new Vector2(seed % (uint)SparkleArea.Size.X, seed / 97 % (uint)SparkleArea.Size.Y);
            float light = Mathf.Sin(Mathf.PosMod(age, 1f) * Mathf.Pi);
            int arm = Mathf.RoundToInt(light * 2f);
            var color = new Color(1f, 1f, 1f, light);
            DrawRect(new Rect2(place - new Vector2(arm, 0f), new Vector2(arm * 2 + 1, 1f)), color);
            DrawRect(new Rect2(place - new Vector2(0f, arm), new Vector2(1f, arm * 2 + 1)), color);
        }
    }

    // Recebe a conquista que ele mostra
    public void Setup(AchievementManager achievements, AchievementData achievement)
    {
        _achievements = achievements;
        _achievement = achievement;
        Icon.Texture = achievement.Icon;
        InfoBalloon.Attach(this, GetInfo);
        Refresh();
    }

    // Mostra se está trancada ou não
    public void Refresh()
    {
        Texture = IsUnlocked ? UnlockedTexture : LockedTexture;
        Icon.SelfModulate = IsUnlocked ? Colors.White : LockedColor;
        SetProcess(IsUnlocked);
        QueueRedraw();
    }

    // Faz o troféu aparecer depois de uma espera, em segundos
    public void PlayOpening(float delay)
    {
        Juice.Of(Icon).PopIn(delay);
    }

    // Explica o que fazer, o prêmio e quanto falta
    private InfoText GetInfo()
    {
        string values = IsUnlocked ? LanguageManager.Translate("Unlocked!") : GetProgressText();
        if (_achievement.DiscountFood is { } food)
        {
            string prize = LanguageManager.Translate("Prize: {0} {1}% cheaper", LanguageManager.TranslateInline(food.DisplayName), Mathf.RoundToInt(_achievement.Discount * 100f));
            values = values == "" ? prize : prize + "\n" + values;
        }

        return new InfoText(LanguageManager.Translate(_achievement.DisplayName), LanguageManager.Translate(_achievement.Details, Format(_achievements.GetGoal(_achievement))), values);
    }

    // Quanto já foi feito e a meta. As de encaixar as lojas num desenho não têm conta
    private string GetProgressText()
    {
        return _achievement.Type is AchievementType.LShape or AchievementType.SquareShape ? "" : $"{Format(_achievements.GetProgress(_achievement))} / {Format(_achievements.GetGoal(_achievement))}";
    }

    // Escreve um valor do jeito do que a conquista conta
    private string Format(double value)
    {
        return _achievement.Type == AchievementType.StoreEarnings ? MoneyManager.Format(value) : LanguageManager.FormatNumber(value);
    }
}
