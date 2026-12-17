using Godot;

public partial class CafeBackground : Node2D
{
    public override void _Draw()
    {
        DrawRect(new Rect2(0, 0, 360, 220), new Color("f6dcc0"));
        DrawSetTransform(new Vector2(180, 150), 0, new Vector2(1, 0.4f));
        DrawCircle(Vector2.Zero, 175, new Color("8d8078"));
        DrawCircle(Vector2.Zero, 163, new Color("7fc8d0"));
    }
}
