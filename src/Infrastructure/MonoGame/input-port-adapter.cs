using Domain;
using Microsoft.Xna.Framework.Input;

namespace Infrastructure;

/**
 * [LAYER: INFRASTRUCTURE]
 */

/// <summary>
/// MonoGame adapter for IInputPort - handles keyboard input
/// </summary>
public class InputPortAdapter : IInputPort
{
    private GameState _lastState;
    
    public Vector2 GetMovementInput()
    {
        var x = 0f;
        var y = 0f;
        
        var kstate = Keyboard.GetState();
        
        if (kstate.IsKeyDown(Keys.Left) || kstate.IsKeyDown(Keys.A))
            x = -1f;
        if (kstate.IsKeyDown(Keys.Right) || kstate.IsKeyDown(Keys.D))
            x = 1f;
        if (kstate.IsKeyDown(Keys.Up) || kstate.IsKeyDown(Keys.W))
            y = -1f;
        if (kstate.IsKeyDown(Keys.Down) || kstate.IsKeyDown(Keys.S))
            y = 1f;
        
        if (x != 0 && y != 0)
        {
            x *= 0.707f;
            y *= 0.707f;
        }
        
        // Multi-button support for diagonals
        var touches = TouchPanel.GetState();
        if (touches.Count > 0)
        {
            var center = TouchPanel.DisplayBounds.Center;
            var touch = touches[0];
            var dx = touch.Position.X - center.X;
            var dy = touch.Position.Y - center.Y;
            
            x += dx / 1000f;
            y += dy / 1000f;
        }
        
        return new Vector2(x, y);
    }
    
    public bool IsFirePressed()
    {
        var kstate = Keyboard.GetState();
        return kstate.IsKeyDown(Keys.Z) || kstate.IsKeyDown(Keys.Space);
    }
    
    public bool IsLoopDeLoopPressed()
    {
        var kstate = Keyboard.GetState();
        return kstate.IsKeyDown(Keys.X) || kstate.IsKeyDown(Keys.Shift);
    }
    
    public bool IsPausePressed()
    {
        var kstate = Keyboard.GetState();
        return kstate.IsKeyDown(Keys.Escape) || kstate.IsKeyDown(Keys.Enter);
    }
    
    public bool IsRestartPressed()
    {
        var kstate = Keyboard.GetState();
        return kstate.IsKeyDown(Keys.Enter);
    }
    
    internal enum GameState
    {
        None,
        FirePressed,
        FireReleased
    }
}