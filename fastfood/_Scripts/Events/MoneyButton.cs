using Godot;
using System.Collections.Generic;
using System.Linq;

// Botão do evento Botão de dinheiro. Quando o jogador aperta, todas as lojas ganham. Quando a mão de uma loja aperta, só ela ganha
public partial class MoneyButton : PixelButton
{
    /// <summary>Quantas vezes maior que a imagem ele aparece na tela.</summary>
    [Export] public float ScreenScale { get; private set; } = 3f;

    // Distância entre os lugares que o botão testa ao procurar um espaço livre, em pixels da tela
    private const float SearchStep = 60f;

    // Espaço entre os dedos de uma mão e os da outra, em pixels do botão, e quantos lugares há
    private const float FingerSpacing = 8f;
    private const int FingerPlaces = 5;

    // Altura do topo do botão, onde as mãos batem, em pixels do botão
    private const float TopY = 10f;

    // Diz se ainda dá para apertar
    public bool IsOpen { get; private set; } = true;

    private float _pressRate;

    // Todas as lojas do jogador
    private IEnumerable<FoodStore> Stores => GetTree().GetNodesInGroup(FoodStore.GroupName).OfType<FoodStore>();

    // Aparece no espaço livre mais perto do meio da tela e segura o clique
    public override void _Ready()
    {
        base._Ready();
        AddToGroup(ClickThroughManager.UiGroup);
        Scale = Vector2.One * ScreenScale;
        Position = FindPlace();
        ActionMode = ActionModeEnum.Press;
        Pressed += OnPlayerPressed;
        Juice.Of(this).PopIn();
    }

    // Diz quanto cada aperto dá, em partes de uma venda média
    public void Setup(float pressRate)
    {
        _pressRate = pressRate;
    }

    // Ponto da tela em que uma mão bate. O número dela escolhe o lugar, para elas não ficarem todas juntas
    public Vector2 GetPressPoint(int hand)
    {
        int place = hand % FingerPlaces - FingerPlaces / 2;
        return GlobalPosition + new Vector2(Size.X / 2f + place * FingerSpacing, TopY) * ScreenScale;
    }

    // A mão de uma loja apertou: só ela ganha
    public void PressBy(FoodStore store)
    {
        if (!IsOpen) return;

        store.EarnFromButton(_pressRate);
        React(0.05f, -10f);
    }

    // Some, no fim do evento
    public void Close()
    {
        IsOpen = false;
        Disabled = true;
        Tween tween = CreateTween();
        tween.TweenProperty(this, "modulate:a", 0f, 0.3f);
        tween.TweenCallback(Callable.From(QueueFree));
    }

    // O jogador apertou: todas as lojas ganham
    private void OnPlayerPressed()
    {
        foreach (FoodStore store in Stores)
            store.EarnFromButton(_pressRate);

        PixelBurst.Play(GetParent(), BurstType.Sparkles, GlobalPosition + Size * ScreenScale / 2f, 2f, scale: ScreenScale);
        React(0.15f, 0f);
    }

    // Amassa e faz som
    private void React(float squash, float volume)
    {
        Juice.Of(this).Squash(squash);
        SoundManager.Play(Sfx.Coin, (float)GD.RandRange(0.9, 1.2), volume);
    }

    // Procura o lugar mais perto do meio da tela sem nenhuma janela embaixo. Se não houver, fica no meio, na frente delas
    private Vector2 FindPlace()
    {
        Vector2 screen = GetViewportRect().Size;
        Vector2 size = Size * ScreenScale;
        Vector2 center = ((screen - size) / 2f).Round();
        List<Rect2> windows = GetParent().GetChildren().OfType<FloatingWindow>().Where(window => window.IsVisibleInTree()).Select(window => window.VisibleRect).ToList();

        Vector2 best = center;
        float bestDistance = float.MaxValue;
        for (float y = 0f; y <= screen.Y - size.Y; y += SearchStep)
        {
            for (float x = 0f; x <= screen.X - size.X; x += SearchStep)
            {
                var place = new Vector2(x, y);
                float distance = place.DistanceTo(center);
                if (distance >= bestDistance || windows.Any(window => window.Intersects(new Rect2(place, size)))) continue;

                best = place;
                bestDistance = distance;
            }
        }

        return best;
    }
}
