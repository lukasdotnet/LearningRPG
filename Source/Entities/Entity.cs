#nullable enable

using System;
using Microsoft.Xna.Framework;

using LearningRPG.Interfaces;
using Microsoft.Xna.Framework.Graphics;

namespace LearningRPG.Entities;

public abstract class Entity(Texture2D? texture = null, Entity? parent = null) : IGameUpdateable
{
    public Guid EntityId = Guid.NewGuid();
    public Entity? Parent = parent;
    protected Texture2D? _texture = texture;

    public void Update(GameTime gameTime)
    {
        PreUpdate(gameTime);
        OnUpdate(gameTime);
        PostUpdate(gameTime);
    }

    public virtual void PreUpdate(GameTime gameTime) { }

    public virtual void OnUpdate(GameTime gameTime) { }

    public virtual void PostUpdate(GameTime gameTime) { }
}