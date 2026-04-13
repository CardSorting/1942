/**
 * [LAYER: INFRASTRUCTURE]
 */

namespace Domain;

public readonly record struct Vector2(float X, float Y)
{
    public static readonly Vector2 Zero = new(0, 0);
    public static readonly Vector2 UnitX = new(1, 0);
    public static readonly Vector2 UnitY = new(0, 1);
    
    public float Length => MathF.Sqrt(X * X + Y * Y);
    
    public Vector2 Normalized()
    {
        var len = Length;
        return len > 0 ? new Vector2(X / len, Y / len) : Zero;
    }
    
    public static Vector2 operator +(Vector2 a, Vector2 b) => new(a.X + b.X, a.Y + b.Y);
    public static Vector2 operator -(Vector2 a, Vector2 b) => new(a.X - b.X, a.Y - b.Y);
    public static Vector2 operator *(Vector2 v, float scalar) => new(v.X * scalar, v.Y * scalar);
    public static Vector2 operator *(float scalar, Vector2 v) => v * scalar;
}

public readonly record struct Position(float X, float Y)
{
    public static readonly Position Zero = new(0, 0);
    
    public static Position operator +(Position p, Vector2 v) => new(p.X + v.X, p.Y + v.Y);
    public static Vector2 operator -(Position a, Position b) => new(a.X - b.X, a.Y - b.Y);
}

public readonly record struct Velocity(Vector2 Direction, float Speed)
{
    public Vector2 ToVector2() => Direction * Speed;
}

public readonly record struct Hitbox(float Radius)
{
    public bool Intersects(Position a, Position b) => (a - b).Length < Radius * 2;
}

public readonly record struct Rectangle(float X, float Y, float Width, float Height)
{
    public float Left => X;
    public float Right => X + Width;
    public float Top => Y;
    public float Bottom => Y + Height;
    
    public bool Contains(Position p) => 
        p.X >= Left && p.X <= Right && p.Y >= Top && p.Y <= Bottom;
    
    public bool Intersects(Rectangle other) =>
        Left < other.Right && Right > other.Left &&
        Top < other.Bottom && Bottom > other.Top;
}