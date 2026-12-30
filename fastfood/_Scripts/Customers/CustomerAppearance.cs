using Godot;

// Monta um cliente aleatório com camadas de imagem e anima todas juntas
public partial class CustomerAppearance : Node2D
{
    /// <summary>Velocidade da animação, em quadros por segundo.</summary>
    [Export] public float FramesPerSecond { get; private set; } = 5f;

    // Tons de dourado do cliente VIP
    private static readonly Color GoldSkin = new(1.25f, 1.02f, 0.32f);
    private static readonly Color GoldHair = new(1.4f, 1.3f, 0.75f);
    private static readonly Color GoldClothes = new(1.35f, 0.85f, 0.12f);

    // Peças e cores que podem ser sorteadas, que são as do universo de agora
    private CustomerAppearanceData Data => GetNode<PrestigeManager>("/root/PrestigeManager").Current.Appearance;

    private Sprite2D[] _layers;
    private double _time;

    // Guarda as camadas e sorteia a aparência
    public override void _Ready()
    {
        _layers = new[]
        {
            GetNode<Sprite2D>("Body"), GetNode<Sprite2D>("Clothes"), GetNode<Sprite2D>("ClothesDetail"),
            GetNode<Sprite2D>("Face"), GetNode<Sprite2D>("Beard"), GetNode<Sprite2D>("Hair"), GetNode<Sprite2D>("Glasses"),
            GetNode<Sprite2D>("Hat")
        };
        Randomize();
    }

    // Pinta tudo de dourado, menos o rosto e os óculos
    public void MakeGolden()
    {
        GetNode<Sprite2D>("Body").SelfModulate = GoldSkin;
        GetNode<Sprite2D>("Hair").SelfModulate = GoldHair;
        GetNode<Sprite2D>("Beard").SelfModulate = GoldHair;
        GetNode<Sprite2D>("Clothes").SelfModulate = GoldClothes;
        GetNode<Sprite2D>("ClothesDetail").SelfModulate = GoldHair;
        GetNode<Sprite2D>("Hat").SelfModulate = GoldClothes;
    }

    // Avança a animação em todas as camadas ao mesmo tempo
    public override void _Process(double delta)
    {
        _time += delta * FramesPerSecond;
        foreach (Sprite2D layer in _layers)
            layer.Frame = (int)(_time % layer.Hframes);
    }

    // Sorteia pele, rosto, roupa, cabelo, barba, óculos e chapéu
    private void Randomize()
    {
        Color hairColor = Pick(Data.HairColors, Colors.White);

        GetNode<Sprite2D>("Body").Texture = Data.Body;
        GetNode<Sprite2D>("Body").SelfModulate = Pick(Data.SkinTones, Colors.White);
        SetLayer("Face", Data.Faces, 1f, Colors.White);
        SetLayer("Clothes", Data.Clothes, 1f, Pick(Data.ClothesColors, Colors.White));
        SetLayer("ClothesDetail", Data.ClothesDetails, Data.ClothesDetailChance, Pick(Data.ClothesColors, Colors.White));
        SetLayer("Hair", Data.Hairs, Data.HairChance, hairColor);
        SetLayer("Beard", Data.Beards, Data.BeardChance, hairColor);
        SetLayer("Glasses", Data.Glasses, Data.GlassesChance, Colors.White);
        SetLayer("Hat", Data.Hats, Data.HatChance, Pick(Data.HatColors, Colors.White));
    }

    // Sorteia a imagem de uma camada e aplica a cor. A camada some se não passar na chance
    private void SetLayer(string layerName, Texture2D[] options, float chance, Color color)
    {
        var layer = GetNode<Sprite2D>(layerName);
        layer.Texture = GD.Randf() < chance ? Pick(options, null) : null;
        layer.SelfModulate = color;
    }

    // Sorteia um item da lista, ou devolve o valor reserva se ela estiver vazia
    private static T Pick<T>(T[] options, T fallback)
    {
        return options.Length == 0 ? fallback : options[GD.RandRange(0, options.Length - 1)];
    }
}
