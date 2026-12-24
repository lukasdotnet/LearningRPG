using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;
using System;

namespace LearningRPG.Components.Animation;

public class Animation(Texture2D texture, SpriteSheetFrameOrder SpriteSheetFrameOrder, int rows, int columns, bool isLooping)
{
    public List<AnimationFrame> AnimationFrames { get; } = [];
    public List<Rectangle> FrameMap { get; } = [];
    public List<FrameEvent> FrameEvents { get; } = [];
    public Texture2D SourceTexture { get; set; } = texture;
    public SpriteSheetFrameOrder FrameOrder { get; private set; } = SpriteSheetFrameOrder;
    private int Rows { get; set; } = rows;
    private int Columns { get; set; } = columns;
    public bool IsLooping { get; } = isLooping;

    private Rectangle FindFrame(int index, int startingRow = 0, int startingColumn = 0)
    {
        Point size = new(SourceTexture.Width / Columns, SourceTexture.Height / Rows);

        int column = 0;
        int row = 0;

        switch (FrameOrder)
        {
            case SpriteSheetFrameOrder.VerticalFirst:
                column = (index + startingColumn) / Rows;
                row = (index + startingRow) % Rows;

                break;
            case SpriteSheetFrameOrder.HorizontalFirst:
                column = (index + startingColumn) % Columns;
                row = (index + startingRow) / Columns;

                break;
        }

        Point position = new(column * size.X, row * size.Y);

        return new Rectangle(position, size);
    }

    public void PopulateFrameMap()
    {
        if (FrameMap.Count > 0) return;

        for (int i = 0; i < AnimationFrames.Count; i++)
        {
            Rectangle frameArea = FindFrame(i, startingRow: 1);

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
