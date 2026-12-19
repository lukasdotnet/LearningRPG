using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;
using System;

namespace LearningRPG.Components.Animation;

public class Animation(Texture2D texture, SpriteSheetFrameOrder SpriteSheetFrameOrder, int frameCount, int rows, int columns, AnimationDrawProperties drawProperties, bool shouldAutoUpdate)
{
    public List<AnimationFrame> AnimationFrames { get; } = [];
    public List<Rectangle> FrameMap { get; } = [];
    public Texture2D SourceTexture { get; set; } = texture;
    public int FrameCount { get; private set; } = frameCount;
    public AnimationDrawProperties DrawProperties { get; private set; } = drawProperties;
    public bool AutoUpdate = shouldAutoUpdate;
    public SpriteSheetFrameOrder FrameOrder { get; private set; } = SpriteSheetFrameOrder;
    private int Rows { get; set; } = rows;
    private int Columns { get; set; } = columns;
    public float currentFrameIndex;

    private Rectangle FindFrame(int index)
    {
        AnimationFrame frame = AnimationFrames[index];
        Point size = new(frame.Width, frame.Height);
        const int spacing = 0;

        int column;
        int row;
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
            default:
                throw new ArgumentOutOfRangeException(nameof(FrameOrder));
        }

        Point position = new(column * (size.X + spacing), row * (size.Y + spacing));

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
