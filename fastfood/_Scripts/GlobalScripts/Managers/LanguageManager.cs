using Godot;
using System;
using System.Globalization;

// Autoload. Guarda o idioma do jogo. As traduções ficam em _Localization, um arquivo .po por idioma, e o texto em inglês é a chave.
// O texto fixo das cenas se traduz sozinho. O que é montado no código usa o Translate
public partial class LanguageManager : Node
{
    private const string LanguageKey = "language";

    // Código de cada idioma e o nome dele, escrito nele mesmo. O primeiro é usado quando o do sistema não está na lista
    private static readonly (string Code, string Name)[] Languages =
    {
        ("en", "English"),
        ("pt_BR", "Português"),
        ("es", "Español"),
        ("ja", "にほんご")
    };

    // Separadores dos números no idioma atual
    private static NumberFormatInfo _numbers = CultureInfo.InvariantCulture.NumberFormat;

    // Nome do idioma atual
    public string CurrentName => Languages[_index].Name;

    private SaveManager _save;
    private int _index;

    // Usa o idioma salvo ou, na primeira vez, o do sistema
    public override void _Ready()
    {
        _save = GetNode<SaveManager>("/root/SaveManager");
        string saved = _save.Data.GetValue(SaveManager.SettingsSection, LanguageKey, "").AsString();
        int index = Array.FindIndex(Languages, language => language.Code == saved);
        if (index < 0)
            index = Array.FindIndex(Languages, language => language.Code.Split('_')[0] == OS.GetLocaleLanguage());

        Apply(Mathf.Max(index, 0));
    }

    // Passa para o próximo idioma da lista e salva
    public void UseNext()
    {
        Apply((_index + 1) % Languages.Length);
        _save.Data.SetValue(SaveManager.SettingsSection, LanguageKey, Languages[_index].Code);
        _save.RequestSave();
    }

    // Traduz um texto. Os valores entram no lugar de {0}, {1}...
    public static string Translate(string text, params object[] values)
    {
        string translated = TranslationServer.Translate(text);
        return values.Length == 0 ? translated : string.Format(translated, values);
    }

    // Traduz um texto e deixa ele numa linha só. Um nome comprido pode ter quebra de linha na tradução, para caber nas listas
    public static string TranslateInline(string text)
    {
        return Translate(text).Replace("\n", " ");
    }

    // Escreve um número com os separadores do idioma e a quantidade de casas decimais pedida
    public static string FormatNumber(double value, int decimals = 0)
    {
        return value.ToString("N" + decimals, _numbers);
    }

    // Troca o idioma. O Godot avisa todos os nós com NotificationTranslationChanged
    private void Apply(int index)
    {
        _index = index;
        string code = Languages[index].Code;
        bool usesComma = code is "pt_BR" or "es";
        _numbers = (NumberFormatInfo)CultureInfo.InvariantCulture.NumberFormat.Clone();
        _numbers.NumberGroupSeparator = usesComma ? "." : ",";
        _numbers.NumberDecimalSeparator = usesComma ? "," : ".";
        TranslationServer.SetLocale(code);
    }
}
