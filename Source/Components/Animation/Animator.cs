using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace LearningRPG.Components.Animation;

public class Animator
{
    public Dictionary<string, Animation> AnimationDictionary = [];
    public double AnimationTimer = 0;
    public int CurrentFrameIndex = 0;
    public Animation CurrentAnimation;

    public void Play(string name)
    {
        CurrentAnimation = AnimationDictionary[name];
    }

    public void Update(GameTime gameTime)
    {
        AnimationTimer += gameTime.ElapsedGameTime.TotalSeconds;

        var currentFrame = CurrentAnimation.AnimationFrames[CurrentFrameIndex];

        while (AnimationTimer >= currentFrame.DurationInSeconds)
        {
            AnimationTimer -= currentFrame.DurationInSeconds;

            CurrentFrameIndex++;

            if (CurrentFrameIndex >= CurrentAnimation.FrameCount)
                CurrentFrameIndex = 0;

            currentFrame = CurrentAnimation.AnimationFrames[CurrentFrameIndex];
        }

    }

    public void Draw(SpriteBatch spriteBatch, Vector2 position)
    {
        var drawProperties = CurrentAnimation.DrawProperties;

        spriteBatch.Draw(
            CurrentAnimation.SourceTexture,
            position,
            sourceRectangle: CurrentAnimation.FrameMap[CurrentFrameIndex],
            drawProperties.Color,
            drawProperties.Rotation,
            drawProperties.Origin,
            drawProperties.Scale,
            drawProperties.Effects,
            drawProperties.LayerDepth
        );
    }

    public void RegisterAnimation(string name, Animation animation)
    {
        AnimationDictionary.Add(name, animation);
    }
}