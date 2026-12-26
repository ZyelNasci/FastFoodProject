using Godot;
using System.Collections.Generic;

// Moldura do menu principal que estica sem deformar: os cantos ficam iguais, e o toldo, as lâmpadas e o fundo se repetem.
// Também leva o conteúdo da janela junto com as beiradas
public partial class StretchedFrame : Node2D
{
    // De quanto em quanto o desenho se repete, em pixels da imagem. Vale para o toldo, as lâmpadas e o fundo ao mesmo tempo
    private const int PeriodX = 48;
    private const int PeriodY = 112;

    // Altura do canto de baixo, que não se repete
    private const int BottomHeight = 8;

    // Faixas da imagem, de cima para baixo: a altura de cada uma e a largura do canto da direita, que não se repete.
    // A faixa do meio e a de baixo dependem da altura da imagem
    private static readonly (int Height, int Corner)[] TopBands = { (2, 6), (21, 4), (1, 5), (1, 6) };
    private const int BodyCorner = 8;
    private const int BottomCorner = 9;

    // Partes do conteúdo que também crescem para baixo. As outras só ficam mais largas
    private static readonly HashSet<string> TallContent = new() { "Items", "Pages", "Scroll" };

    private Texture2D _texture;
    private Vector2I _base;
    private Vector2I _size;
    private Vector2 _extra;
    private CollisionShape2D _bar;
    private CollisionShape2D _body;
    private Control _topBar;
    private Control _back;
    private readonly List<Control> _content = new();

    // Guarda a imagem e as partes da janela que acompanham o tamanho
    public void Setup(FloatingWindow window, Texture2D texture)
    {
        _texture = texture;
        _base = (Vector2I)texture.GetSize();
        _size = _base;
        _bar = window.GetNode<CollisionShape2D>("CollisionShape2D");
        _body = window.GetNode<CollisionShape2D>("MouseBlocker/CollisionShape2D");

        // As formas da cena são as mesmas em todas as cópias dela, e aqui só esta janela pode mudar
        _bar.Shape = (Shape2D)_bar.Shape.Duplicate();
        _body.Shape = (Shape2D)_body.Shape.Duplicate();

        _topBar = window.GetNode<Control>("TopBar");
        _back = window.GetNodeOrNull<Control>("TopBar/BackButton");
        foreach (Node child in window.GetChildren())
        {
            if (child is Control control && control != _topBar)
                _content.Add(control);
        }
    }

    // Vai para o tamanho pedido, em pixels da imagem. Cresce para a direita e para baixo
    public void Apply(Vector2 size)
    {
        _size = (Vector2I)size;
        Vector2 extra = _size - _base;
        Vector2 change = extra - _extra;
        _extra = extra;
        QueueRedraw();
        if (change == Vector2.Zero) return;

        Grow(_bar, new Vector2(change.X, 0f));
        Grow(_body, change);

        // A barra é presa na direita, mas o botão de voltar fica na esquerda
        _topBar.Position += new Vector2(change.X, 0f);
        if (_back != null)
            _back.Position -= new Vector2(change.X, 0f);

        foreach (Control control in _content)
        {
            control.OffsetRight += change.X;
            if (TallContent.Contains(control.Name))
                control.OffsetBottom += change.Y;
        }
    }

    // Desenha a imagem faixa por faixa, repetindo o meio
    public override void _Draw()
    {
        int y = 0;
        foreach ((int height, int corner) in TopBands)
        {
            DrawBand(y, y, height, corner);
            y += height;
        }

        // O meio da imagem, as repetições dele e o canto de baixo
        int bodyEnd = _base.Y - BottomHeight;
        DrawBand(y, y, bodyEnd - y, BodyCorner);

        int extra = _size.Y - _base.Y;
        for (int done = 0; done < extra; done += PeriodY)
            DrawBand(bodyEnd + done, bodyEnd - PeriodY, Mathf.Min(PeriodY, extra - done), BodyCorner);

        DrawBand(bodyEnd + extra, bodyEnd, 1, BodyCorner);
        DrawBand(bodyEnd + extra + 1, bodyEnd + 1, BottomHeight - 1, BottomCorner);
    }

    // Desenha uma faixa da largura inteira: o começo, as repetições e o canto da direita
    private void DrawBand(int y, int sourceY, int height, int corner)
    {
        int end = _base.X - corner;
        DrawPiece(0, y, 0, sourceY, end, height);

        int extra = _size.X - _base.X;
        for (int done = 0; done < extra; done += PeriodX)
            DrawPiece(end + done, y, end - PeriodX, sourceY, Mathf.Min(PeriodX, extra - done), height);

        DrawPiece(end + extra, y, end, sourceY, corner, height);
    }

    // Desenha um pedaço da imagem no tamanho original
    private void DrawPiece(int x, int y, int sourceX, int sourceY, int width, int height)
    {
        var size = new Vector2(width, height);
        DrawTextureRectRegion(_texture, new Rect2(new Vector2(x, y) - (Vector2)_base / 2f, size), new Rect2(sourceX, sourceY, size));
    }

    // Aumenta uma área de clique para a direita e para baixo
    private static void Grow(CollisionShape2D collision, Vector2 change)
    {
        ((RectangleShape2D)collision.Shape).Size += change;
        collision.Position += change / 2f;
    }
}
