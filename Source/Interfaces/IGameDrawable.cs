using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;

namespace LearningRPG.Interfaces;

public interface IGameDrawable
{
    public void Draw(SpriteBatch spriteBatch, Rectangle? visibleTileArea = null);
}