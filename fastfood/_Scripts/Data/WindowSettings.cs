using Godot;

// Ajustes das janelas flutuantes
[GlobalClass]
public partial class WindowSettings : Resource
{
    /// <summary>Tamanhos da janela, do menor para o maior. Use números inteiros para os pixels ficarem iguais.</summary>
    [Export] public float[] Scales { get; private set; } = { 1f, 2f, 3f };
}
