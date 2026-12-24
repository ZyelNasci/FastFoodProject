using Godot;

// Dados de uma skin de barraca. Para criar uma nova, crie um arquivo deste tipo em _Data/Skins
[GlobalClass]
public partial class SkinData : UnlockableData
{
    /// <summary>Imagem da janela da barraca. Precisa ter o mesmo tamanho e as mesmas partes da original.</summary>
    [Export] public Texture2D Texture { get; private set; }
}
