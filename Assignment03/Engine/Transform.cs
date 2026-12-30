using Microsoft.Xna.Framework;

namespace Assignment03;

//where an object is, how it is rotated and how big it is
public class Transform
{
    public Vector2 Position { get; set; } = Vector2.Zero;

    //in degrees
    public float Rotation { get; set; } = 0f;

    public Vector2 Scale { get; set; } = Vector2.One;
}
