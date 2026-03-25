public class Block {
    public Rectangle Rect;
    public Color Color;
    public int Points;
    public bool IsDestroyed;

    public Block(int x, int y, int width, int height, Color color, int points) {
        Rect = new Rectangle(x, y, width, height);
        Color = color;
        Points = points;
        IsDestroyed = false;
    }
}