using Godot;

// Dados de um evento: os textos, quanto dura e quanto custa na loja de eventos. Fica em _Data/Events
[GlobalClass]
public partial class GameEventData : Resource
{
    /// <summary>Qual evento é.</summary>
    [Export] public GameEvent Type { get; private set; }

    /// <summary>Nome que aparece na loja.</summary>
    [Export] public string DisplayName { get; private set; } = "";

    /// <summary>Texto grande que aparece na tela quando ele começa.</summary>
    [Export] public string BannerText { get; private set; } = "";

    /// <summary>Explicação que aparece no balão com o mouse em cima.</summary>
    [Export(PropertyHint.MultilineText)] public string Details { get; private set; } = "";

    /// <summary>Imagem que aparece na loja.</summary>
    [Export] public Texture2D Icon { get; private set; }

    /// <summary>Duração, em segundos.</summary>
    [Export(PropertyHint.Range, "1,300,0.5,or_greater")] public float Duration { get; private set; } = 45f;

    /// <summary>Preço da primeira compra, em Royalties.</summary>
    [Export(PropertyHint.Range, "0,10000000,1,or_greater")] public double BasePrice { get; private set; } = 25000.0;

    /// <summary>Quantas vezes mais caro fica a cada compra. Com 1, o preço não muda.</summary>
    [Export(PropertyHint.Range, "1,10,0.1,or_greater")] public float PriceMultiplier { get; private set; } = 1.5f;

    /// <summary>Tempo, em segundos com o jogo aberto, até poder comprar de novo.</summary>
    [Export(PropertyHint.Range, "0,3600,1,or_greater")] public float Cooldown { get; private set; } = 600f;

    // Nome usado no save, que é o nome do arquivo
    public string Id => ResourcePath.GetFile().GetBaseName();
}
