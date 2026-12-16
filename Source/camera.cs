using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace LearningRPG;

public class Camera
{
    public Vector2 Position { get; private set; }
    public Matrix Transform { get; private set; } = Matrix.Identity;

    private readonly Viewport _viewport;

    public Camera(Viewport viewport)
    {
        _viewport = viewport;
    }

    public void Follow(Vector2 targetPosition)
    {
        Position = new Vector2(
            targetPosition.X - (_viewport.Width / 2f),
            targetPosition.Y - (_viewport.Height / 2f)
        );

        Transform = Matrix.CreateTranslation(
            (int)-Position.X,
            (int)-Position.Y,
            0f
        );
    }
}