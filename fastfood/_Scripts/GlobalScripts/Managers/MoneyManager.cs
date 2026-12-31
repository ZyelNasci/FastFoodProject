using Godot;

// Autoload. Guarda os Royalties, a moeda do menu principal: uma parte de tudo que entra em todas as barracas.
// O dinheiro de cada barraca fica nela mesma, inteiro
public partial class MoneyManager : Node
{
    private const string Section = "player";
    private const string CoinsKey = "coins";
    private const double Million = 1e6;
    private const double Billion = 1e9;
    private const double Trillion = 1e12;

    // Gastar o dinheiro de uma barraca não mexe nos Royalties
    public Wallet Royalties { get; private set; }

    // Parte do que as barracas ganham que vira Royalties: 0,5 é 50%. Cada prestígio aumenta ela
    public double RoyaltyRate => _settings.RoyaltyRate + _prestige.RoyaltyBonus;

    private ExpansionSettings _settings;
    private PrestigeManager _prestige;

    // Carrega o total salvo e passa a participar do save
    public override void _Ready()
    {
        _settings = GD.Load<ExpansionSettings>("res://_Data/Settings/ExpansionSettings.tres");
        _prestige = GetNode<PrestigeManager>("/root/PrestigeManager");
        var save = GetNode<SaveManager>("/root/SaveManager");
        Royalties = new Wallet(Load(save.Data));
        Royalties.Changed += _ => save.RequestSave();
        save.Saving += data => data.SetValue(Section, CoinsKey, Royalties.Total);
        save.ProgressReset += Royalties.Clear;
        save.RunRestarted += Royalties.Clear;
    }

    // Soma a parte dos Royalties em um ganho de uma barraca. O ganho continua inteiro na barraca
    public void AddRoyalties(double earned)
    {
        double royalties = earned * RoyaltyRate;
        Royalties.Add(royalties);
        _prestige.AddEarned(royalties);
    }

    // Escreve um valor de Royalties, com o símbolo deles. As fontes do jogo desenham ele como uma pedra preciosa.
    // A partir de um bilhão fica curto, para caber no visor
    public static string FormatRoyalties(double value, int decimals = 0)
    {
        return "◆ " + (decimals == 0 ? FormatTotal(value) : LanguageManager.FormatNumber(value, decimals));
    }

    // Escreve um valor do dinheiro das barracas com os centavos, se houver
    public static string FormatExact(double value)
    {
        double rounded = System.Math.Round(value, 2);
        return "$ " + LanguageManager.FormatNumber(rounded, rounded % 1.0 == 0.0 ? 0 : 2);
    }

    // Escreve um preço para caber num botão. A partir de um milhão fica curto, como "$ 2,55M" ou "$ 1,20B", e arredonda para cima, para não
    // parecer mais barato do que é
    public static string FormatPrice(double value)
    {
        return "$ " + Shorten(value, System.Math.Ceiling);
    }

    // Escreve um preço em Royalties, curto como o FormatPrice
    public static string FormatRoyaltyPrice(double value)
    {
        return "◆ " + Shorten(value, System.Math.Ceiling);
    }

    // Escreve um total de Royalties curto, para caberem dois na mesma linha. Arredonda para baixo, para não parecer que já chegou na meta
    public static string FormatShortRoyalties(double value)
    {
        return "◆ " + Shorten(value, System.Math.Floor);
    }

    // Escreve quanto entra de Royalties por segundo. Os centavos só aparecem até mil, e a partir de um milhão fica curto, para caber no visor
    public static string FormatRoyaltyRate(double value)
    {
        if (value >= Million) return "◆ " + Shorten(value, System.Math.Floor);

        return FormatRoyalties(value, value < 1000.0 ? 2 : 0);
    }

    // Encurta um valor a partir de um milhão (M), de um bilhão (B) e de um trilhão (T), com o arredondamento pedido
    private static string Shorten(double value, System.Func<double, double> round)
    {
        if (value < Million) return LanguageManager.FormatNumber(DropCents(value));

        // Um valor quase em um bilhão ou um trilhão, arredondado, já é um
        foreach (var (unit, letter) in new[] { (Million, "M"), (Billion, "B") })
        {
            double rounded = round(value / unit * 100.0) / 100.0;
            if (rounded < 1000.0)
                return LanguageManager.FormatNumber(rounded, 2) + letter;
        }

        return LanguageManager.FormatNumber(round(value / Trillion * 100.0) / 100.0, 2) + "T";
    }

    // Tira os centavos. Arredondar para cima mostraria um dinheiro que ainda não dá para a compra
    private static double DropCents(double value)
    {
        const double tolerance = 0.001;
        return System.Math.Floor(value + tolerance);
    }

    // Escreve um valor do dinheiro das barracas, sem os centavos. A partir de um bilhão fica curto, para caber no visor
    public static string Format(double value)
    {
        return "$ " + FormatTotal(value);
    }

    // Escreve um total sem os centavos. Ao encurtar, arredonda para baixo, para não mostrar um dinheiro que ainda não existe
    private static string FormatTotal(double value)
    {
        return value < Billion ? LanguageManager.FormatNumber(DropCents(value)) : Shorten(value, System.Math.Floor);
    }

    // Lê o total do save. Num save de antes dos Royalties, começa com a parte deles no que as barracas já faturaram
    private double Load(ConfigFile data)
    {
        if (data.HasSectionKey(Section, CoinsKey)) return data.GetValue(Section, CoinsKey).AsDouble();

        return StoreStats.SumEarned(data) * RoyaltyRate;
    }
}
