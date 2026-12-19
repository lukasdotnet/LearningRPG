using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

using LearningRPG.Managers;
using LearningRPG.Entities.Characters.Player;

using LearningRPG.Entities.World;
using LearningRPG.Components.Animation;

namespace LearningRPG;

public class Game1 : Game
{
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;
    private Texture2D _mapTileTexture;
    private Texture2D _playerIdleTexture;
    private World _world;
    private WorldManager _worldManager;
    private Camera _camera;
    private Player _player;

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
        _playerIdleTexture = Content.Load<Texture2D>("Player/idle");

        AnimationFrame idleFrame1 = new(0, 48, 48, false);
        AnimationFrame idleFrame2 = new(1, 48, 48, false);
        AnimationFrame idleFrame3 = new(2, 48, 48, false);
        AnimationFrame idleFrame4 = new(3, 48, 48, false);

        idleFrame1.SetAnimationDuration(0.5f);
        idleFrame2.SetAnimationDuration(0.5f);
        idleFrame3.SetAnimationDuration(0.5f);
        idleFrame4.SetAnimationDuration(0.5f);

        AnimationDrawProperties drawProperties = new(Color.White, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0f);
        Animation playerIdleFull = new(_playerIdleTexture, SpriteSheetFrameOrder.HorizontalFirst, 4, 1, 4, drawProperties, true);

        playerIdleFull.AddAnimationFrame(idleFrame1);
        playerIdleFull.AddAnimationFrame(idleFrame2);
        playerIdleFull.AddAnimationFrame(idleFrame3);
        playerIdleFull.AddAnimationFrame(idleFrame4);

        playerIdleFull.PopulateFrameMap();

        _world.WorldMap.RegisterTexture("GridTexture", _mapTileTexture);
        _world.WorldMap.InitializeMap();

        _player = new(80, _world);
        PlayerManager.Register(_player);
        PlayerManager.RegisterAnimation(_player, "idle", playerIdleFull);
    }

    protected override void Update(GameTime gameTime)
    {
#if !__IOS__
        // Exit the game if the Back button (GamePad) or Escape key (Keyboard) is pressed.
        // (iOS does not allow programmatically closing an app.)
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();
#endif  

    InputSystem.Update();

    PlayerManager.Update(gameTime);
    _camera.Follow(_player.GlobalFrame.Position);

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
        PlayerManager.Draw(_spriteBatch);
        _spriteBatch.End();

        base.Draw(gameTime);
    }
}