using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;
using System;

namespace LearningRPG.Components.Animation;

public class Animation(Texture2D texture, SpriteSheetFrameOrder SpriteSheetFrameOrder, int frameCount, int rows, int columns, AnimationDrawProperties drawProperties)
{
    public List<AnimationFrame> AnimationFrames { get; } = [];
    public List<Rectangle> FrameMap { get; } = [];
    public Texture2D SourceTexture { get; set; } = texture;
    public int FrameCount { get; private set; } = frameCount;
    public AnimationDrawProperties DrawProperties { get; private set; } = drawProperties;
    public SpriteSheetFrameOrder FrameOrder { get; private set; } = SpriteSheetFrameOrder;
    private int Rows { get; set; } = rows;
    private int Columns { get; set; } = columns;
    public float currentFrameIndex;

    private Rectangle FindFrame(int index)
    {
        AnimationFrame frame = AnimationFrames[index];
        Point size = new(frame.Width, frame.Height);

        int column = 0;
        int row = 0;

        switch (FrameOrder)
        {
            case SpriteSheetFrameOrder.VerticalFirst:
                column = index / Rows;
                row = index % Rows;

                break;
            case SpriteSheetFrameOrder.HorizontalFirst:
                column = index % Columns;
                row = index / Columns;

                break;
        }

        Point position = new(column * size.X, row * size.Y);

        if (column >= Columns || row >= Rows ||
            position.X + size.X > SourceTexture.Width ||
            position.Y + size.Y > SourceTexture.Height)
            throw new IndexOutOfRangeException("Frame out of texture bounds");

        return new Rectangle(position, size);
    }

    public void PopulateFrameMap()
    {
        if (FrameMap.Count > 0) return;

        foreach (AnimationFrame frame in AnimationFrames)
        {
            Rectangle frameArea = FindFrame(frame.Index);

            FrameMap.Add(frameArea);
        }
    }

    public void AddAnimationFrame(AnimationFrame animationFrame)
    {
        AnimationFrames.Add(animationFrame);
    }
}

public enum SpriteSheetFrameOrder
{
    VerticalFirst,
    HorizontalFirst
}
