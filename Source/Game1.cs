using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

using LearningRPG.Managers;

using LearningRPG.Entities.World;

namespace LearningRPG;

public class Game1 : Game
{
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;
    private Texture2D _mapTileTexture;
    private World _world;
    private WorldManager _worldManager;
    private Camera _camera;

    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
    }

    protected override void Initialize()
    {
        _world = World.GetInstance();
        _worldManager = new();
        _camera = new(GraphicsDevice.Viewport);

        base.Initialize();
    }

    protected override void LoadContent()
    {
        // TODO: use this.Content to load your game content here
        
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        _mapTileTexture = Content.Load<Texture2D>("World/MapTile");

        _world.WorldMap.RegisterTexture("GridTexture", _mapTileTexture);
        _world.WorldMap.InitializeMap();
    }

    protected override void Update(GameTime gameTime)
    {
#if !__IOS__
        // Exit the game if the Back button (GamePad) or Escape key (Keyboard) is pressed.
        // (iOS does not allow programmatically closing an app.)
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();
#endif  

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.White);

        Vector2 camTopLeft = _camera.Position; 

        int tileSize = 16;
        int padding = 1;

        int startX = (int)Math.Floor(camTopLeft.X / tileSize) - padding;
        int startY = (int)Math.Floor(camTopLeft.Y / tileSize) - padding;
        int endX = (int)Math.Ceiling((camTopLeft.X + GraphicsDevice.Viewport.Width) / tileSize) + padding;
        int endY = (int)Math.Ceiling((camTopLeft.Y + GraphicsDevice.Viewport.Height) / tileSize) + padding;

        Rectangle visibleTileArea = new(startX, startY, endX - startX, endY - startY);

        _spriteBatch.Begin(transformMatrix: _camera.Transform);
        _worldManager.Draw(_spriteBatch, visibleTileArea);
        _spriteBatch.End();

        base.Draw(gameTime);
    }
}