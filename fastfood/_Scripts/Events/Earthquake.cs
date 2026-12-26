using Godot;
using System.Collections.Generic;

// O terremoto: as barracas tremem, sai poeira do chão, e as comidas pulam para fora das janelas
public class Earthquake
{
    // Tempo tremendo antes da primeira comida pular, e entre uma e outra, em segundos
    private const float TossDelay = 0.6f;
    private const float TossInterval = 0.3f;

    // Tempo entre os trancos e entre os barulhos com poeira, em segundos
    private const float ShakeInterval = 0.05f;
    private const float RumbleInterval = 0.18f;

    // Força do tremor, em pixels da barraca e em radianos, e tempo no fim em que ela vai diminuindo, em segundos
    private const float ShakeStrength = 2.2f;
    private const float TwistStrength = 0.006f;
    private const float FadeDuration = 1f;

    private float _tossTime;
    private float _shakeTime;
    private float _rumbleTime;

    // Prepara um terremoto novo
    public void Begin()
    {
        _tossTime = TossDelay;
        _shakeTime = 0f;
        _rumbleTime = 0f;
    }

    // Avança o tremor. O remaining é quanto falta para acabar, em segundos
    public void Advance(List<FoodStore> stores, float delta, float remaining)
    {
        float strength = Mathf.Clamp(remaining / FadeDuration, 0f, 1f);

        if (Tick(ref _shakeTime, delta, ShakeInterval))
        {
            foreach (FoodStore store in stores)
                Shake(store, strength);
        }

        if (Tick(ref _rumbleTime, delta, RumbleInterval))
        {
            SoundManager.Play(Sfx.Land, (float)GD.RandRange(0.35, 0.6), Mathf.LinearToDb(Mathf.Max(strength, 0.05f)) - 4f);
            foreach (FoodStore store in stores)
                PixelBurst.Play(store, BurstType.Dust, new Vector2((float)GD.RandRange(-70.0, 70.0), 104f), strength);
        }

        // No fim ninguém mais pula, para o Atendente poder arrumar
        if (strength >= 1f && Tick(ref _tossTime, delta, TossInterval))
        {
            foreach (FoodStore store in stores)
                store.TossFood();
        }
    }

    // Dá um tranco na barraca e na janela colada nela
    private static void Shake(FoodStore store, float strength)
    {
        var offset = new Vector2((float)GD.RandRange(-1.0, 1.0), (float)GD.RandRange(-1.0, 1.0)) * ShakeStrength * strength;
        float twist = (float)GD.RandRange(-1.0, 1.0) * TwistStrength * strength;
        Juice.Of(store).Shake(offset);
        Juice.Of(store).Twist(twist);
        if (store.Attached == null) return;

        Juice.Of(store.Attached).Shake(offset);
        Juice.Of(store.Attached).Twist(twist);
    }

    // Conta o tempo e diz se chegou a hora, começando de novo
    private static bool Tick(ref float time, float delta, float interval)
    {
        time -= delta;
        if (time > 0f) return false;

        time = interval;
        return true;
    }
}
