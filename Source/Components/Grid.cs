using System;
using System.Collections;

namespace LearningRPG.Components;

public class Grid<T>
{
    public T[,] Tiles { get; private set; }

    public int Width { get; }
    public int Height { get; }
    public int Size => Width * Height;

    public Grid(int width, int height)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(width);

        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(height);

        Width = width;
        Height = height;

        Tiles = new T[width, height];
    }

    public bool IsInBounds(int x, int y)
    {
        return x >= 0 && x < Width &&
               y >= 0 && y < Height;
    }

    public T GetTile(int x, int y)
    {
        return Tiles[x, y];
    }

    public void SetTile(int x, int y, T content)
    {
        Tiles[x, y] = content;
    }

    public void GetNextAvailableTileIndex(out int? x, out int? y)
    {
        x = null; y = null;

        for (int i = 0; i < Width; i++)
        {
            for (int j = 0; j < Height; j++)
            {   
                T tile = GetTile(i, j);

                if (tile != null)
                {
                    x = i; y = j;
                }
            }
        }
    }
}