using Godot;

// Base das janelas que abrem e fecham. Começa escondida e tem um botão de fechar na barra de cima
public partial class PopupWindow : FloatingWindow
{
    // Liga o botão de fechar e começa escondida
    public override void _Ready()
    {
        base._Ready();
        GetNode<PixelButton>("TopBar/CloseButton").Pressed += Close;
        Close();
    }

    // Abre na frente das outras janelas
    public virtual void Open()
    {
        MoveToFront();
        Attached?.MoveToFront();
        SetOpen(true);
    }

    // Fecha a janela, e a que está colada nela
    public virtual void Close()
    {
        Attached?.Close();
        SetOpen(false);
    }

    // Mostra ou esconde a janela. Desligar o processamento também tira as áreas dela da física
    private void SetOpen(bool open)
    {
        Visible = open;
        ProcessMode = open ? ProcessModeEnum.Inherit : ProcessModeEnum.Disabled;
    }
}
