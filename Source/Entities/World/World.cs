using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;

using LearningRPG.Components;
using LearningRPG.Entities.World.Map;
using LearningRPG.Interfaces;

namespace LearningRPG.Entities.World;

public sealed class World : Entity, IGameDrawable, IPhysicalParent
{
    public CoordinateFrame2D GlobalFrame =>
        CoordinateFrame2D.Identity;
    private static World s_instance;
    public WorldMap WorldMap = new(s_instance, 64, 64);

    public static World GetInstance()
    {
        s_instance ??= new();

        return s_instance;
    }

    public override void OnDraw(GameTime gameTime, SpriteBatch spriteBatch, Rectangle? visibleTileArea = null)
    {
        WorldMap.Draw(gameTime, spriteBatch, visibleTileArea);
    }
}