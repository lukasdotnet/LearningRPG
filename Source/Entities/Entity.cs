#nullable enable

using System;
using Microsoft.Xna.Framework;

using LearningRPG.Interfaces;
using Microsoft.Xna.Framework.Graphics;

namespace LearningRPG.Entities;

public abstract class Entity(Entity? parent = null) : IGameUpdateable, IGameDrawable
{
    public Guid EntityId { get; } = Guid.NewGuid();
    public Entity? Parent { get; } = parent;
        public void Update(GameTime gameTime)
    {
        PreUpdate(gameTime);
        OnUpdate(gameTime);
        PostUpdate(gameTime);
    }

    public virtual void PreUpdate(GameTime gameTime) { }
    public virtual void OnUpdate(GameTime gameTime) { }
    public virtual void PostUpdate(GameTime gameTime) { }

    public void Draw(SpriteBatch spriteBatch, Rectangle? visibleTileArea = null)
    {
        if (PreDraw(spriteBatch))
            OnDraw(spriteBatch, visibleTileArea);

        PostDraw(spriteBatch);
    }

    public virtual bool PreDraw(SpriteBatch spriteBatch) => true;
    public virtual void OnDraw(SpriteBatch spriteBatch, Rectangle? visibleTileArea = null) { }
    public virtual void PostDraw(SpriteBatch spriteBatch) { }
}
