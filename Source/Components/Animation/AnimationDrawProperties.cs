using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace LearningRPG.Components.Animation;

public class AnimationDrawProperties(Color color, float rotation, Vector2 origin, float scale, SpriteEffects effects, float layerDepth)
{
    public Color Color = color;
    public float Rotation = rotation;
    public Vector2 Origin = origin;
    public float Scale = scale;
    public SpriteEffects Effects = effects;
    public float LayerDepth = layerDepth;
}