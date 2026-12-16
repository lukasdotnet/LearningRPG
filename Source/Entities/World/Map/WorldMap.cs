using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;

using LearningRPG.Components;

namespace LearningRPG.Entities.World.Map;

public class WorldMap(Entity parent, int height, int width) : Entity(parent: parent)
{
    private Dictionary<string, Texture2D> _textures = [];
    public Grid<MapTile> Map = new(width, height);
    private readonly int _tileHeight = 16;
    private readonly int _tileWidth = 16;

    public void InitializeMap()
    {
        for (int i = 0; i < height; i++)
        {
            for (int j = 0; j < width; j++)
            {
                Map.SetTile(j, i, new MapTile(_textures["GridTexture"], this, new Vector2(j, i), _tileHeight, _tileWidth));
            }
        }
    }

    public void RegisterTexture(string name, Texture2D texture)
    {
        if (_textures.ContainsKey(name)) return;
    
        _textures.Add(name, texture);
    }

    public void UnregisterTexture(string name)
    {
        if (!_textures.ContainsKey(name)) return;
    
        _textures.Remove(name);
    }

    public void Draw(SpriteBatch spriteBatch, Rectangle? visibleTileArea = null)
    {
        Rectangle area = visibleTileArea ?? new Rectangle(0, 0, Map.Width, Map.Height);

        int startX = Math.Clamp(area.Left, 0, Map.Width);
        int startY = Math.Clamp(area.Top, 0, Map.Height);
        int endX = Math.Clamp(area.Right, 0, Map.Width);
        int endY = Math.Clamp(area.Bottom, 0, Map.Height);

        for (int y = startY; y < endY; y++)
        {
            for (int x = startX; x < endX; x++)
            {
                MapTile tile = Map.GetTile(x, y);

                tile.Draw(spriteBatch);
            }
        }
    }
}

