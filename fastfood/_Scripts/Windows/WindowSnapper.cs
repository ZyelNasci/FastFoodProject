using Godot;
using System.Collections.Generic;

// Calcula o encaixe de uma janela nas vizinhas: encosta as bordas e alinha os lados
public static class WindowSnapper
{
    // Devolve a posição encaixada, ou a mesma se não houver vizinha perto. As posições são do canto de cima, à esquerda
    public static Vector2 Snap(Rect2 window, IEnumerable<Rect2> others, float distance)
    {
        // Um pouco acima do limite, para só valer o que estiver dentro dele
        float bestX = distance + 1f;
        float bestY = distance + 1f;

        foreach (Rect2 other in others)
        {
            // Encostar pelas laterais só vale ao lado da outra, e encostar por cima ou por baixo só vale na mesma coluna
            if (IsNear(window.Position.Y, window.End.Y, other.Position.Y, other.End.Y, distance))
            {
                TakeCloser(ref bestX, other.End.X - window.Position.X);
                TakeCloser(ref bestX, other.Position.X - window.End.X);
            }

            if (IsNear(window.Position.X, window.End.X, other.Position.X, other.End.X, distance))
            {
                TakeCloser(ref bestY, other.End.Y - window.Position.Y);
                TakeCloser(ref bestY, other.Position.Y - window.End.Y);
            }

            // Já encostando num lado, alinha também as pontas
            if (IsTouching(window.Position.Y, window.End.Y, other.Position.Y, other.End.Y, distance))
            {
                TakeCloser(ref bestX, other.Position.X - window.Position.X);
                TakeCloser(ref bestX, other.End.X - window.End.X);
            }

            if (IsTouching(window.Position.X, window.End.X, other.Position.X, other.End.X, distance))
            {
                TakeCloser(ref bestY, other.Position.Y - window.Position.Y);
                TakeCloser(ref bestY, other.End.Y - window.End.Y);
            }
        }

        return window.Position + new Vector2(
            Mathf.Abs(bestX) <= distance ? bestX : 0f,
            Mathf.Abs(bestY) <= distance ? bestY : 0f);
    }

    // Quanto falta para uma beirada vertical da janela, a da direita (isEnd) ou a da esquerda, encaixar numa vizinha. Zero se não houver perto
    public static float GetEdgeSnap(Rect2 window, float edge, bool isEnd, IEnumerable<Rect2> others, float distance)
    {
        float best = distance + 1f;
        foreach (Rect2 other in others)
        {
            // Encosta em quem está ao lado, e alinha com quem está encostado em cima ou embaixo
            if (IsNear(window.Position.Y, window.End.Y, other.Position.Y, other.End.Y, distance))
                TakeCloser(ref best, (isEnd ? other.Position.X : other.End.X) - edge);

            if (IsTouching(window.Position.Y, window.End.Y, other.Position.Y, other.End.Y, distance))
                TakeCloser(ref best, (isEnd ? other.End.X : other.Position.X) - edge);
        }

        return Mathf.Abs(best) <= distance ? best : 0f;
    }

    // Diz se dois intervalos se cruzam ou quase
    private static bool IsNear(float startA, float endA, float startB, float endB, float distance)
    {
        return startA <= endB + distance && endA >= startB - distance;
    }

    // Diz se o fim de um intervalo está perto do começo do outro
    private static bool IsTouching(float startA, float endA, float startB, float endB, float distance)
    {
        return Mathf.Abs(startA - endB) <= distance || Mathf.Abs(endA - startB) <= distance;
    }

    // Fica com o menor deslocamento
    private static void TakeCloser(ref float best, float candidate)
    {
        if (Mathf.Abs(candidate) < Mathf.Abs(best))
            best = candidate;
    }
}
