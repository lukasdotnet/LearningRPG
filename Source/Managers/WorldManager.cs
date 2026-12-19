using LearningRPG.Entities.World;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using LearningRPG.Interfaces;

namespace LearningRPG.Managers;

public class WorldManager : IGameUpdateable, IGameDrawable
{
    private static WorldManager s_instance;
    private readonly World _world = World.GetInstance();

    public static WorldManager GetInstance()
    {
        s_instance ??= new();

        return s_instance;
    }

    public void Update(GameTime gameTime)
    {
        _world.Update(gameTime);
    }

    public void Draw(GameTime gameTime, SpriteBatch spriteBatch, Rectangle? visibleTileArea = null)
    {
        _world.Draw(gameTime, spriteBatch, visibleTileArea);
    }
}