using Godot;

// Base das janelas flutuantes: dá para arrastar, trocar de tamanho, e o lugar e o tamanho ficam salvos
public partial class FloatingWindow : Draggable
{
    private const string PositionKey = "position";
    private const string SizeKey = "size";

    // Avisa que o tamanho mudou
    [Signal] public delegate void ResizedEventHandler();

    /// <summary>Tamanhos que a janela pode ter.</summary>
    [Export] public WindowSettings WindowSettings { get; private set; }

    /// <summary>Nome desta janela no save. Precisa ser diferente para cada janela.</summary>
    [Export] public string SaveId { get; set; } = "";

    /// <summary>Tamanho em que a janela aparece na primeira vez: 0 é o menor.</summary>
    [Export(PropertyHint.Range, "0,2,1,or_greater")] public int DefaultSizeIndex { get; private set; }

    // Posição do tamanho atual na lista de tamanhos
    public int SizeIndex { get; private set; }

    protected SaveManager SaveManager { get; private set; }

    // Seção desta janela no save
    protected string SaveSection => "window_" + SaveId;

    // Volta para o lugar e o tamanho salvos
    public override void _Ready()
    {
        base._Ready();
        if (SaveId == "")
            GD.PushError($"A janela '{Name}' está sem SaveId.");

        int savedSize = SaveManager.Data.GetValue(SaveSection, SizeKey, DefaultSizeIndex).AsInt32();
        SetSizeIndex(Mathf.Clamp(savedSize, 0, WindowSettings.Scales.Length - 1));
        DragTo(SaveManager.Data.GetValue(SaveSection, PositionKey, GlobalPosition).AsVector2());
    }

    // Passa a participar do save
    public override void _EnterTree()
    {
        SaveManager = GetNode<SaveManager>("/root/SaveManager");
        SaveManager.Saving += WriteSave;
    }

    // Deixa de participar do save
    public override void _ExitTree()
    {
        SaveManager.Saving -= WriteSave;
    }

    // Salva o lugar novo ao terminar o arrasto
    public override void StopDragging()
    {
        base.StopDragging();
        SaveManager.RequestSave();
    }

    // Diz se dá para ir para o tamanho vizinho (-1 = menor, 1 = maior) sem passar da tela
    public bool CanStepSize(int direction)
    {
        int index = SizeIndex + direction;
        if (index < 0 || index >= WindowSettings.Scales.Length) return false;

        Vector2 size = Sprite.Texture.GetSize() * WindowSettings.Scales[index];
        Vector2 screen = GetViewportRect().Size;
        return direction < 0 || (size.X <= screen.X && size.Y <= screen.Y);
    }

    // Vai para o tamanho vizinho, mantendo o ponto âncora no mesmo lugar da tela
    public void StepSize(int direction, Vector2 anchor)
    {
        if (!CanStepSize(direction)) return;

        Vector2 localAnchor = ToLocal(anchor);
        SetSizeIndex(SizeIndex + direction);
        DragTo(GlobalPosition + anchor - ToGlobal(localAnchor));

        OnResized();
        EmitSignal(SignalName.Resized);
        SaveManager.RequestSave();
    }

    // Fica do mesmo tamanho de outra janela
    protected void MatchSize(FloatingWindow other)
    {
        SetSizeIndex(Mathf.Clamp(other.SizeIndex, 0, WindowSettings.Scales.Length - 1));
        OnResized();
        EmitSignal(SignalName.Resized);
    }

    // Escreve o que esta janela precisa guardar
    protected virtual void WriteSave(ConfigFile data)
    {
        data.SetValue(SaveSection, PositionKey, GlobalPosition);
        data.SetValue(SaveSection, SizeKey, SizeIndex);
    }

    // Para cada janela ajustar o próprio conteúdo depois de mudar de tamanho
    protected virtual void OnResized()
    {
    }

    // Aplica um tamanho da lista
    private void SetSizeIndex(int index)
    {
        SizeIndex = index;
        Scale = Vector2.One * WindowSettings.Scales[index];
    }
}
