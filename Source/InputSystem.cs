using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace LearningRPG;

public static class InputSystem
{
    private static KeyboardState _currentKeyboard;
    private static KeyboardState _previousKeyboard;

    private static MouseState _currentMouse;
    private static MouseState _previousMouse;

    public static bool IsKeyDown(Keys key) => _currentKeyboard.IsKeyDown(key);
    public static bool WasKeyJustPressed(Keys key) =>
        _currentKeyboard.IsKeyDown(key) && _previousKeyboard.IsKeyUp(key);
    public static bool WasKeyJustReleased(Keys key) =>
        _currentKeyboard.IsKeyUp(key) && _previousKeyboard.IsKeyDown(key);

    public static Point MousePosition => _currentMouse.Position;
    public static int ScrollDelta => _currentMouse.ScrollWheelValue - _previousMouse.ScrollWheelValue;

    public static bool IsLeftDown => _currentMouse.LeftButton == ButtonState.Pressed;
    public static bool WasLeftJustPressed =>
        _currentMouse.LeftButton == ButtonState.Pressed &&
        _previousMouse.LeftButton == ButtonState.Released;
    public static bool WasLeftJustReleased =>
        _currentMouse.LeftButton == ButtonState.Released &&
        _previousMouse.LeftButton == ButtonState.Pressed;

    public static void Update()
    {
        _previousKeyboard = _currentKeyboard;
        _currentKeyboard = Keyboard.GetState();

        _previousMouse = _currentMouse;
        _currentMouse = Mouse.GetState();
    }
}

