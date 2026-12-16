using Microsoft.Xna.Framework;

namespace LearningRPG.Components;

public struct CoordinateFrame2D(Vector2 position, Vector2 orientation)
{
    public Vector2 Position = position;
    public Vector2 Orientation = orientation;

    public readonly Vector2 LookVector2D =>
        Orientation == Vector2.Zero
            ? Vector2.UnitX
            : Vector2.Normalize(Orientation);

    public readonly Vector2 RightVector2D
    {
        get
        {
            Vector2 look = LookVector2D;
            return new Vector2(-look.Y, look.X);
        }
    }

    public readonly Vector2 TransformPoint(Vector2 localPoint)
    {
        return Position + TransformDirection(localPoint);
    }

    public readonly Vector2 InverseTransformPoint(Vector2 point)
    {
        return InverseTransformDirection(point - Position);
    }

    public readonly Vector2 TransformDirection(Vector2 direction)
    {
        Vector2 look = LookVector2D;
        Vector2 right = new(-look.Y, look.X);

        return direction.X * look + direction.Y * right;
    }

    public readonly Vector2 InverseTransformDirection(Vector2 direction)
    {
        Vector2 look = LookVector2D;
        Vector2 right = new(-look.Y, look.X);

        return new Vector2(
            Vector2.Dot(direction, look),
            Vector2.Dot(direction, right)
        );
    }

    public static CoordinateFrame2D Identity =>
        new(Vector2.Zero, Vector2.UnitX);
}