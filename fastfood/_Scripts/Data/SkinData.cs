using Godot;

// Dados de uma skin. Para criar uma nova, crie um arquivo deste tipo em _Data/Skins
[GlobalClass]
public partial class SkinData : UnlockableData
{
    /// <summary>Parte da loja que esta skin muda: a moldura ou o fundo.</summary>
    [Export] public SkinCategory Category { get; private set; }

    /// <summary>Imagem da skin, de 148 x 211. A moldura precisa ter as mesmas partes da Wood.</summary>
    [Export] public Texture2D Texture { get; private set; }

    /// <summary>Só para molduras: imagem do menu da loja quando ele abre ao lado dela, de 148 x 210. Vazia, ele fica com a de madeira.</summary>
    [Export] public Texture2D MenuTexture { get; private set; }
}
