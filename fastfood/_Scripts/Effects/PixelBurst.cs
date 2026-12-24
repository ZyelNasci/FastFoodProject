using Godot;
using System.Collections.Generic;

// Explosão de partículas em pixels. Aparece, espalha e se remove sozinha. Não segura o clique
public partial class PixelBurst : Node2D
{
    // Quantas cores são sorteadas de uma imagem
    private const int SampleCount = 12;

    private static readonly Dictionary<BurstType, BurstData> DataCache = new();
    private static readonly Dictionary<Texture2D, Color[]> ColorCache = new();

    // Uma partícula no ar
    private struct Particle
    {
        public Vector2 Position;
        public Vector2 Velocity;
        public Color Color;
        public float Age;
        public float Lifetime;
        public int Size;
    }

    private BurstData _data;
    private Particle[] _particles;

    // Solta uma explosão dentro do pai. O amount multiplica a quantidade, e o colors troca as cores do arquivo
    public static void Play(Node parent, BurstType type, Vector2 position, float amount = 1f, Color[] colors = null, float scale = 1f)
    {
        BurstData data = GetData(type);
        var burst = new PixelBurst { _data = data, Position = position, Scale = new Vector2(scale, scale), TextureFilter = TextureFilterEnum.Nearest };
        burst.Fill(Mathf.Max(1, Mathf.RoundToInt(data.Count * amount)), colors ?? data.Colors);
        parent.AddChild(burst);
    }

    // Sorteia cores de uma imagem, para as migalhas saírem da cor da comida
    public static Color[] GetColors(Texture2D texture)
    {
        if (ColorCache.TryGetValue(texture, out Color[] cached)) return cached;

        Image image = texture.GetImage();
        var colors = new List<Color>();
        for (int attempt = 0; attempt < 200 && colors.Count < SampleCount; attempt++)
        {
            Color pixel = image.GetPixel(GD.RandRange(0, image.GetWidth() - 1), GD.RandRange(0, image.GetHeight() - 1));
            if (pixel.A > 0.9f && pixel.V > 0.35f)
                colors.Add(pixel);
        }

        if (colors.Count == 0)
            colors.Add(Colors.White);

        return ColorCache[texture] = colors.ToArray();
    }

    // Move as partículas e remove a explosão quando todas somem
    public override void _Process(double delta)
    {
        float step = (float)delta;
        bool isAlive = false;
        for (int i = 0; i < _particles.Length; i++)
        {
            ref Particle particle = ref _particles[i];
            particle.Age += step;
            particle.Velocity += Vector2.Down * _data.Gravity * step;
            particle.Velocity *= Mathf.Max(1f - _data.Drag * step, 0f);
            particle.Position += particle.Velocity * step;
            isAlive |= particle.Age < particle.Lifetime;
        }

        if (isAlive)
            QueueRedraw();
        else
            QueueFree();
    }

    // Desenha as que ainda estão no ar. Elas somem no fim da vida
    public override void _Draw()
    {
        foreach (Particle particle in _particles)
        {
            if (particle.Age >= particle.Lifetime) continue;

            float fade = Mathf.Clamp((1f - particle.Age / particle.Lifetime) * 3f, 0f, 1f);
            PixelShapes.Draw(this, _data.Shape, particle.Position, new Color(particle.Color, fade), particle.Age, particle.Size);
        }
    }

    // Lê o arquivo de um tipo, uma vez só
    private static BurstData GetData(BurstType type)
    {
        if (!DataCache.TryGetValue(type, out BurstData data))
            DataCache[type] = data = GD.Load<BurstData>($"res://_Data/Effects/{type}.tres");

        return data;
    }

    // Sorteia direção, velocidade, cor e duração de cada partícula
    private void Fill(int count, Color[] colors)
    {
        _particles = new Particle[count];
        for (int i = 0; i < count; i++)
        {
            float angle = Mathf.DegToRad(_data.Direction + (GD.Randf() - 0.5f) * _data.Spread);
            _particles[i] = new Particle
            {
                Velocity = Vector2.FromAngle(angle) * (float)GD.RandRange(_data.Speed.X, _data.Speed.Y),
                Color = colors[GD.RandRange(0, colors.Length - 1)],
                Lifetime = (float)GD.RandRange(_data.Lifetime.X, _data.Lifetime.Y),
                Size = GD.RandRange(1, 2)
            };
        }
    }
}
