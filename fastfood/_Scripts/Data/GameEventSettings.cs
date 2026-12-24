using Godot;

// Tempos dos eventos
[GlobalClass]
public partial class GameEventSettings : Resource
{
    /// <summary>Tempo mínimo, em segundos, entre um evento e outro.</summary>
    [Export(PropertyHint.Range, "0,3600,1,or_greater")] public float MinDelay { get; private set; } = 600f;

    /// <summary>Tempo máximo, em segundos, entre um evento e outro.</summary>
    [Export(PropertyHint.Range, "0,3600,1,or_greater")] public float MaxDelay { get; private set; } = 1200f;

    /// <summary>Duração da Rush hour (hora do pico), em segundos.</summary>
    [Export(PropertyHint.Range, "1,300,1,or_greater")] public float RushHourDuration { get; private set; } = 45f;

    /// <summary>Duração do terremoto, em segundos.</summary>
    [Export(PropertyHint.Range, "1,60,0.5,or_greater")] public float EarthquakeDuration { get; private set; } = 6f;
}
