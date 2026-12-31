using Godot;
using System;

// Autoload. Guarda o progresso e as preferências num arquivo na pasta do usuário.
// Quem tem algo para salvar escuta o Saving e escreve no Data; para ler, usa o Data direto
public partial class SaveManager : Node
{
    private const string SavePath = "user://save.cfg";
    private const string TempPath = "user://save.tmp";
    private const string BrokenPath = "user://save_broken.cfg";

    // Seção das preferências, que não é apagada junto com o progresso
    public const string SettingsSection = "settings";

    // Seção do lugar e do tamanho do menu principal, que continua num prestígio
    private const string MainMenuSection = "window_main_menu";

    // Avisa que o progresso foi apagado, logo antes de a cena recomeçar
    [Signal] public delegate void ProgressResetEventHandler();

    // Avisa que um universo novo vai começar do zero, logo antes de a cena recomeçar
    [Signal] public delegate void RunRestartedEventHandler();

    // Pede para cada um escrever o que precisa no arquivo
    public event Action<ConfigFile> Saving;

    public ConfigFile Data { get; } = new();

    private bool _isPending;

    // Lê o arquivo. Um arquivo com defeito é guardado à parte, e o jogo começa do zero
    public override void _Ready()
    {
        // Se o jogo fechou no meio da troca dos arquivos, só o temporário existe
        if (!FileAccess.FileExists(SavePath) && FileAccess.FileExists(TempPath))
            DirAccess.RenameAbsolute(TempPath, SavePath);

        if (!FileAccess.FileExists(SavePath)) return;

        Error error = Data.Load(SavePath);
        if (error == Error.Ok) return;

        GD.PushWarning($"O save não pôde ser lido ({error}) e foi guardado em {BrokenPath}.");
        DirAccess.CopyAbsolute(SavePath, BrokenPath);
        Data.Clear();
    }

    // Salva no máximo uma vez por quadro, mesmo com vários pedidos
    public override void _Process(double delta)
    {
        if (_isPending)
            SaveNow();
    }

    // Salva quando a janela é fechada pelo sistema
    public override void _Notification(int what)
    {
        if (what == NotificationWMCloseRequest)
            SaveNow();
    }

    // Pede para salvar. Use sempre que algo importante mudar
    public void RequestSave()
    {
        _isPending = true;
    }

    // Salva e fecha o jogo
    public void SaveAndQuit()
    {
        SaveNow();
        GetTree().Quit();
    }

    // Apaga o progresso, mantém as preferências e recomeça a cena
    public void ResetProgress()
    {
        Erase(SettingsSection);
        EmitSignal(SignalName.ProgressReset);
        GetTree().ReloadCurrentScene();
    }

    // Apaga as barracas e o dinheiro, mas mantém as preferências, as conquistas, as receitas e o que é do prestígio, e recomeça a cena
    public void StartNewRun()
    {
        Saving?.Invoke(Data);
        Erase(SettingsSection, PrestigeManager.Section, AchievementManager.Section, RecipeManager.Section, MainMenuSection);
        EmitSignal(SignalName.RunRestarted);
        GetTree().ReloadCurrentScene();
    }

    // Apaga tudo do arquivo, menos estas seções
    private void Erase(params string[] kept)
    {
        _isPending = false;
        foreach (string section in Data.GetSections())
        {
            if (Array.IndexOf(kept, section) < 0)
                Data.EraseSection(section);
        }

        WriteFile();
    }

    // Junta os dados de todos e grava
    private void SaveNow()
    {
        _isPending = false;
        Saving?.Invoke(Data);
        WriteFile();
    }

    // Grava num arquivo temporário e só depois troca, para uma queda no meio não estragar o save
    private void WriteFile()
    {
        Error error = Data.Save(TempPath);
        if (error == Error.Ok)
            error = DirAccess.RenameAbsolute(TempPath, SavePath);

        if (error != Error.Ok)
            GD.PushError($"Não foi possível salvar o jogo: {error}.");
    }
}
