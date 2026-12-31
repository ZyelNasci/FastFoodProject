using Godot;

// Descobre o que está na frente embaixo do mouse, quando janelas e comidas se sobrepõem
public static class PointerPicker
{
    private const int MaxResults = 32;

    // Devolve a área do jogo desenhada por cima nesta posição, ou nulo
    public static Area2D FindTop(CanvasItem context, Vector2 position)
    {
        // Roda a cada passo da física, então a consulta é liberada na hora, sem acumular na memória
        using var query = new PhysicsPointQueryParameters2D
        {
            Position = position,
            CollisionMask = PhysicsLayers.Draggable | PhysicsLayers.MouseBlocker,
            CollideWithAreas = true,
            CollideWithBodies = false
        };

        Area2D top = null;
        var results = context.GetWorld2D().DirectSpaceState.IntersectPoint(query, MaxResults);
        foreach (var result in results)
        {
            var candidate = result["collider"].As<Area2D>();
            if (candidate != null && (top == null || IsInFront(candidate, top)))
                top = candidate;
        }

        return top;
    }

    // Diz se, nesta posição, há algo de fora da janela do controle na frente dele
    public static bool IsCovered(Control control, Vector2 position)
    {
        Area2D top = FindTop(control, position);
        Area2D window = FindOwner(control);
        if (top == null || window == null || top == window || window.IsAncestorOf(top)) return false;

        return IsInFront(top, window);
    }

    // Diz se uma área é desenhada na frente de outra: vale primeiro a camada de desenho, e depois a ordem na cena
    private static bool IsInFront(Area2D area, Area2D other)
    {
        int layer = GetLayer(area);
        int otherLayer = GetLayer(other);
        return layer == otherLayer ? area.IsGreaterThan(other) : layer > otherLayer;
    }

    // Camada de desenho de um item, somando a dos pais
    private static int GetLayer(CanvasItem item)
    {
        int layer = item.ZIndex;
        while (item.ZAsRelative && item.GetParent() is CanvasItem parent)
        {
            layer += parent.ZIndex;
            item = parent;
        }

        return layer;
    }

    // Procura a janela onde o controle está, ou o grupo, que também tem botões na barra dele
    private static Area2D FindOwner(Node node)
    {
        while (node != null && node is not FloatingWindow and not StoreGroup)
            node = node.GetParent();

        return node as Area2D;
    }

    // Procura a janela onde o nó está
    public static FloatingWindow FindWindow(Node node)
    {
        while (node != null && node is not FloatingWindow)
            node = node.GetParent();

        return node as FloatingWindow;
    }
}
