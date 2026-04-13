/**
 * [LAYER: INFRASTRUCTURE]
 */

using Domain;

namespace Core;

public class ParticleEffect
{
    public Position Position { get; private set; }
    public float Scale { get; private set; }
    public float Alpha { get; private set; }
    public int Frame { get; private set; }
    public bool IsActive { get; private set; }
    
    private Velocity _velocity;
    private float _lifetime;
    private const float MaxLifetime = 0.6f;
    
    public void Reset(Position pos, Vector2 dir, float speed, float scale)
    {
        Position = pos;
        _velocity = new Velocity(dir, speed);
        Scale = scale;
        Alpha = 1f;
        Frame = 0;
        IsActive = true;
        _lifetime = 0;
    }
    
    public void Update(float deltaTime)
    {
        if (!IsActive) return;
        
        _lifetime += deltaTime;
        Position += _velocity.ToVector2() * deltaTime;
        Alpha = 1f - (_lifetime / MaxLifetime);
        Frame = (int)((_lifetime / MaxLifetime) * 8);
        
        if (_lifetime >= MaxLifetime)
        {
            IsActive = false;
        }
    }
}