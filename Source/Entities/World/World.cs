using LearningRPG.Entities.World.Map;
using LearningRPG.Interfaces;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;

namespace LearningRPG.Entities.World;

public sealed class World : Entity, IGameDrawable
{
    private static World s_instance;
    public WorldMap WorldMap = new(s_instance, 64, 64);

    public static World GetInstance()
    {
        s_instance ??= new();

        return s_instance;
    }

    public void Draw(SpriteBatch spriteBatch, Rectangle? visibleTileArea = null)
    {
        WorldMap.Draw(spriteBatch, visibleTileArea);
    }
}