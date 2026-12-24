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
    public bool CurrentlyLoopingAnimation => CurrentAnimation.IsLooping;
    public bool isFinished = false;

    public void Play(string name)
    {
        Animation animation = AnimationDictionary[name];

        if (CurrentAnimation == animation)
            return;

        CurrentAnimation = animation;
        CurrentFrameIndex = 0;
        AnimationTimer = 0;
    }

    public void Update(GameTime gameTime)
    {
        AnimationTimer += gameTime.ElapsedGameTime.TotalSeconds;

        var currentFrame = CurrentAnimation.AnimationFrames[CurrentFrameIndex];

        while (AnimationTimer >= currentFrame.DurationInSeconds && !isFinished)
        {
            AnimationTimer -= currentFrame.DurationInSeconds;

            CurrentFrameIndex++;

            if (CurrentFrameIndex >= CurrentAnimation.AnimationFrames.Count)
            {
                CurrentFrameIndex = 0;
                isFinished = !CurrentlyLoopingAnimation;
            }

            currentFrame = CurrentAnimation.AnimationFrames[CurrentFrameIndex];
        }
    }

    public void Draw(SpriteBatch spriteBatch, Vector2 position)
    {
        AnimationFrame currentFrame = CurrentAnimation.AnimationFrames[CurrentFrameIndex];
        Rectangle currentFrameRectangle = CurrentAnimation.FrameMap[CurrentFrameIndex];

        spriteBatch.Draw(
            CurrentAnimation.SourceTexture,
            position,
            sourceRectangle: currentFrameRectangle,
            currentFrame.Color,
            currentFrame.Rotation,
            currentFrame.Origin,
            currentFrame.Scale,
            currentFrame.Effects,
            currentFrame.LayerDepth
        );
    }

    public void RegisterAnimation(string name, Animation animation)
    {
        AnimationDictionary.Add(name, animation);
    }
}