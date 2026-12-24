// Camadas de física do jogo. Os nomes são os mesmos de Project Settings > Layer Names > 2D Physics
public static class PhysicsLayers
{
    // Áreas que o mouse pode pegar e arrastar
    public const uint Draggable = 1 << 0;

    // Superfícies onde a comida para de cair
    public const uint Ground = 1 << 1;

    // Áreas que não são arrastadas, mas seguram o clique para ele não atravessar a janela
    public const uint MouseBlocker = 1 << 2;

    // Cabeça do cliente, onde a comida é entregue
    public const uint Customer = 1 << 3;
}
