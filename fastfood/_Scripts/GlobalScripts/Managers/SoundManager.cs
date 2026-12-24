using Godot;
using System;
using System.Collections.Generic;

// Autoload. Toca os sons e guarda o volume. Cada som é um arquivo de _Sounds com o nome igual ao do Sfx
public partial class SoundManager : Node
{
    private const string VolumeKey = "volume";
    private const float DefaultVolume = 0.5f;

    // Quantos sons podem tocar ao mesmo tempo
    private const int VoiceCount = 12;

    // Tempo mínimo entre dois sons iguais, em milissegundos, para várias lojas juntas não estourarem o volume
    private const ulong MinInterval = 45;

    private static SoundManager _instance;

    // Volume geral, de 0 a 1
    public float Volume { get; private set; }

    private readonly Dictionary<Sfx, AudioStream> _streams = new();
    private readonly Dictionary<Sfx, ulong> _lastPlayed = new();
    private readonly AudioStreamPlayer[] _voices = new AudioStreamPlayer[VoiceCount];
    private SaveManager _save;
    private int _nextVoice;

    // Carrega os sons e o volume salvo
    public override void _Ready()
    {
        _instance = this;
        foreach (Sfx sfx in Enum.GetValues<Sfx>())
            _streams[sfx] = GD.Load<AudioStream>($"res://_Sounds/{sfx}.wav");

        for (int i = 0; i < VoiceCount; i++)
        {
            _voices[i] = new AudioStreamPlayer();
            AddChild(_voices[i]);
        }

        _save = GetNode<SaveManager>("/root/SaveManager");
        ApplyVolume(_save.Data.GetValue(SaveManager.SettingsSection, VolumeKey, DefaultVolume).AsSingle());
    }

    // Toca um som. O pitch muda o tom (1 é o normal), com uma pequena variação para não cansar
    public static void Play(Sfx sfx, float pitch = 1f, float volumeDb = 0f)
    {
        _instance?.PlayNow(sfx, pitch, volumeDb);
    }

    // Muda o volume geral e salva
    public void SetVolume(float volume)
    {
        ApplyVolume(volume);
        _save.Data.SetValue(SaveManager.SettingsSection, VolumeKey, Volume);
        _save.RequestSave();
    }

    // Aplica o volume em tudo que toca
    private void ApplyVolume(float volume)
    {
        const int masterBus = 0;
        Volume = Mathf.Clamp(volume, 0f, 1f);
        AudioServer.SetBusVolumeLinear(masterBus, Volume);
        AudioServer.SetBusMute(masterBus, Volume <= 0f);
    }

    // Toca na próxima voz, a não ser que o mesmo som tenha acabado de tocar
    private void PlayNow(Sfx sfx, float pitch, float volumeDb)
    {
        ulong now = Time.GetTicksMsec();
        if (Volume <= 0f || (_lastPlayed.TryGetValue(sfx, out ulong last) && now - last < MinInterval)) return;

        _lastPlayed[sfx] = now;
        AudioStreamPlayer voice = _voices[_nextVoice];
        _nextVoice = (_nextVoice + 1) % VoiceCount;
        voice.Stream = _streams[sfx];
        voice.PitchScale = pitch * (float)GD.RandRange(0.97, 1.03);
        voice.VolumeDb = volumeDb;
        voice.Play();
    }
}
