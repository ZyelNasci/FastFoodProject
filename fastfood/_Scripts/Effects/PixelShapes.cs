using Godot;

// Desenhos pequenos em pixels, usados pelas partículas
public static class PixelShapes
{
    // Cada letra é um pixel: "o" é a cor da partícula, "l" a mais clara, "d" a mais escura, e "." é vazio
    private static readonly string[] Heart = { ".o.o.", "olooo", "ooood", ".ood.", "..d.." };
    private static readonly string[] Star = { "..l..", ".ooo.", "loood", ".ood.", "..d.." };

    // A moeda girando, de frente até de lado
    private static readonly string[][] Coin =
    {
        new[] { ".ooo.", "olood", "olood", "olood", ".ddd." },
        new[] { ".oo.", "olod", "olod", "olod", ".dd." },
        new[] { "o", "l", "o", "o", "d" },
        new[] { ".oo.", "olod", "olod", "olod", ".dd." }
    };

    // Desenha uma forma centralizada na posição. O age escolhe o quadro da moeda, e o dotSize só vale para o ponto
    public static void Draw(CanvasItem canvas, PixelShape shape, Vector2 center, Color color, float age, int dotSize)
    {
        if (shape == PixelShape.Dot)
        {
            canvas.DrawRect(new Rect2(center.Round(), new Vector2(dotSize, dotSize)), color);
            return;
        }

        const float coinFramesPerSecond = 14f;
        DrawPattern(canvas, shape switch
        {
            PixelShape.Heart => Heart,
            PixelShape.Star => Star,
            _ => Coin[(int)(age * coinFramesPerSecond) % Coin.Length]
        }, center, color);
    }

    // Desenha os pixels de uma forma, sempre em posições inteiras
    private static void DrawPattern(CanvasItem canvas, string[] rows, Vector2 center, Color color)
    {
        Vector2 corner = (center - new Vector2(rows[0].Length, rows.Length) / 2f).Round();
        for (int y = 0; y < rows.Length; y++)
        {
            for (int x = 0; x < rows[y].Length; x++)
            {
                if (rows[y][x] == '.') continue;

                Color pixel = rows[y][x] switch { 'l' => color.Lightened(0.6f), 'd' => color.Darkened(0.3f), _ => color };
                canvas.DrawRect(new Rect2(corner + new Vector2(x, y), Vector2.One), pixel);
            }
        }
    }
}
