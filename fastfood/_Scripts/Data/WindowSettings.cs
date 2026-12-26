using Godot;

// Ajustes das janelas flutuantes
[GlobalClass]
public partial class WindowSettings : Resource
{
    /// <summary>Tamanhos da janela, do menor para o maior. Use números inteiros para os pixels ficarem iguais.</summary>
    [Export] public float[] Scales { get; private set; } = { 1f, 2f, 3f };

    /// <summary>Distância, em pixels da tela, em que uma loja encaixa na vizinha ao ser arrastada. Com 0, não encaixa.</summary>
    [Export(PropertyHint.Range, "0,100,1")] public float SnapDistance { get; private set; } = 16f;

    /// <summary>Espaço, em pixels da tela, que fica entre duas lojas encaixadas. É igual nas laterais, em cima e embaixo, e os tamanhos maiores se ajustam a ele.</summary>
    [Export(PropertyHint.Range, "0,50,1")] public float SnapGap { get; private set; } = 4f;

    /// <summary>Menor tamanho do menu principal ao puxar as beiradas, em pixels da imagem. Também é o tamanho em que ele começa.</summary>
    [Export] public Vector2 MinStretchSize { get; private set; } = new(148f, 210f);
}
