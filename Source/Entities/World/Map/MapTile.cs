using Microsoft.Xna.Framework;

using Microsoft.Xna.Framework.Graphics;

namespace LearningRPG.Entities.World.Map;

public class MapTile(WorldMap parent, Vector2 index, int height, int width) : Entity(parent)
{
    private readonly int _height = height;
    private readonly int _width = width;
    private readonly Vector2 _index = index;
    public Vector2 GlobalPosition => new(_index.X * _width, _index.Y * _height);

    public override void OnDraw(GameTime gameTime, SpriteBatch spriteBatch, Rectangle? visibleTileArea = null)
    {
        WorldMap localParent = (WorldMap)Parent;

        Texture2D texture = localParent.Textures["GridTexture"];

        spriteBatch.Draw(texture, GlobalPosition, Color.White);
    }
}