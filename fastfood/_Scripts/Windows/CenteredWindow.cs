using Godot;
using System.Linq;

// Base das telas grandes, como a de prestígio e a de conquistas: abrem no meio da tela, no lugar do menu principal,
// e o botão de voltar e o Esc trazem ele de volta. Não guardam o lugar nem o tamanho
public abstract partial class CenteredWindow : PopupWindow
{
    /// <summary>Tamanho em que ela abre, contando do zero na lista de tamanhos: 1 é o segundo. Se não couber na tela, usa um menor.</summary>
    [Export(PropertyHint.Range, "0,5,1")] public int OpeningSize { get; private set; } = 1;

    // Abre sempre no meio e no mesmo tamanho
    protected override bool RemembersPlace => false;

    // A janela é grande demais para o balão ficar ao lado dela
    public override bool HasInfoBesideItem => true;

    // Procura a tela grande que está aberta, ou nulo. Só uma abre por vez
    public static CenteredWindow FindOpen(SceneTree tree)
    {
        return MainMenuWindow.Find(tree).GetParent().GetChildren().OfType<CenteredWindow>().FirstOrDefault(window => window.IsOpen);
    }

    // Liga o botão de voltar
    public override void _Ready()
    {
        base._Ready();
        GetNode<PixelButton>("TopBar/BackButton").Pressed += GoBack;
    }

    // Fecha o menu principal e abre no meio do monitor em que ele estava
    public virtual void OpenFor(MainMenuWindow menu)
    {
        Rect2 screen = Screens.At(menu.VisibleRect);
        menu.Close();
        CenterOnScreen(screen);
        Open();
    }

    // Fecha e volta para o menu principal
    public void GoBack()
    {
        Close();
        MainMenuWindow.Find(GetTree()).Open();
    }

    // Vai para o meio do monitor, no tamanho de abertura ou no maior que couber abaixo dele
    private void CenterOnScreen(Rect2 screen)
    {
        int index = Mathf.Min(OpeningSize, WindowSettings.Scales.Length - 1);
        while (index > 0 && !Fits(index, screen.Size))
            index--;

        PlaceAt(index, screen.Position + (screen.Size - GetSnapSize(index)) / 2f);
    }

    // Diz se a janela cabe na tela em um dos tamanhos da lista
    private bool Fits(int sizeIndex, Vector2 screen)
    {
        Vector2 size = GetSnapSize(sizeIndex) - Vector2.One * WindowSettings.SnapGap;
        return size.X <= screen.X && size.Y <= screen.Y;
    }
}
