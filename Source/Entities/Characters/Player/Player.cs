using LearningRPG.Interfaces;
using LearningRPG.Components.Animation;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;

namespace LearningRPG.Entities.Characters.Player;

public class Player(int maxLevel, IPhysicalParent parent, int startingLevel = 1) : Character(maxLevel, parent, startingLevel), IAnimated
{
    public Dictionary<string, Animation> AnimationDictionary { get; } = [];
    public float AnimationTimer { get; private set; } = 0;
    public string Name { get; private set; } = "John";
    public int Mana { get; private set; }
    public int MaxMana => Level * 10;
    public readonly Inventory.Inventory Inventory;

    public void SetName(string newName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(newName);

        Name = newName;
    }

    public bool TrySpendMana(int amount)
    {
        if (amount < 0 || amount > Mana) return false;

        Mana -= amount;
        
        return true;
    }

    public bool TryGainMana(int amount)
    {
        if (amount < 0 || amount > MaxMana) return false;

        Mana = Math.Min(MaxMana, Mana + amount);

        return true;
    }

    public override void OnDraw(GameTime gameTime, SpriteBatch spriteBatch, Rectangle? visibleTileArea = null)
    {
        AnimationTimer++;

        Animation idleAnimation = AnimationDictionary["idle"];

        if (AnimationTimer * gameTime.ElapsedGameTime.TotalSeconds >= idleAnimation.AnimationFrames[(int)idleAnimation.currentFrameIndex].DurationInSeconds)
        {
            idleAnimation.currentFrameIndex++;

            if (idleAnimation.currentFrameIndex >= idleAnimation.FrameCount) idleAnimation.currentFrameIndex = 0;

            AnimationTimer = 0;
        }

        spriteBatch.Draw(
            idleAnimation.SourceTexture,
            GlobalFrame.Position,
            sourceRectangle: idleAnimation.FrameMap[(int)idleAnimation.currentFrameIndex],
            idleAnimation.DrawProperties.Color,
            idleAnimation.DrawProperties.Rotation,
            idleAnimation.DrawProperties.Origin,
            idleAnimation.DrawProperties.Scale,
            idleAnimation.DrawProperties.Effects,
            idleAnimation.DrawProperties.LayerDepth
            );
    }

    public override void OnUpdate(GameTime gameTime)
    {
        int teclasPressionadas = 0;
        Vector2 direcao = Vector2.Zero;

        if (InputSystem.IsKeyDown(Keys.W))
        {
            teclasPressionadas++;
            direcao = -Vector2.UnitY;
        }

        if (InputSystem.IsKeyDown(Keys.S))
        {
            teclasPressionadas++;
            direcao = Vector2.UnitY;
        }

        if (InputSystem.IsKeyDown(Keys.A))
        {
            teclasPressionadas++;
            direcao = -Vector2.UnitX;
        }

        if (InputSystem.IsKeyDown(Keys.D))
        {
            teclasPressionadas++;
            direcao = Vector2.UnitX;
        }

        if (teclasPressionadas != 1)
            return;

        if (LocalFrame.Orientation != direcao)
        {
            LocalFrame.Orientation = direcao;
            return;
        }

        float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;
        MoveTowardOrientation(deltaTime);
    }

    private void MoveTowardOrientation(float deltaTime)
    {
        if (LocalFrame.Orientation != Vector2.Zero)
        {
            LocalFrame.Position += LocalFrame.Orientation * Velocity * deltaTime;
        }
    }

    public void RegisterAnimation(string name, Animation animation)
    {
        AnimationDictionary.Add(name, animation);
    }
}