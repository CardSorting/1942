/**
 * [LAYER: INFRASTRUCTURE]
 */

namespace Domain;

public class PowerUp : Entity, ICollidable
{
    public Hitbox Hitbox { get; } = new(10f);
    public int CollisionLayer => CollisionLayers.PowerUp;
    public PowerUpType Type { get; }
    
    private Velocity _velocity;
    private float _oscillationOffset;
    
    public PowerUp(Position position, PowerUpType type) 
        : base(position)
    {
        Type = type;
        _velocity = new Velocity(new Vector2(0, 1), 60f);
        _oscillationOffset = 0;
    }
    
    public override void Update(float deltaTime)
    {
        if (!IsActive) return;
        
        _oscillationOffset += deltaTime * 3f;
        var xOffset = MathF.Sin(_oscillationOffset) * 30f * deltaTime;
        
        Position += _velocity.ToVector2() * deltaTime;
        Position = new Position(Position.X + xOffset, Position.Y);
        
        Rotation = MathF.Sin(_oscillationOffset) * 0.2f;
        
        // Remove if off screen
        if (Position.Y > 700)
        {
            IsActive = false;
        }
    }
    
    public bool CanCollideWith(ICollidable other) =>
        other.CollisionLayer == CollisionLayers.Player;
    
    public void OnCollision(ICollidable other)
    {
        if (other.CollisionLayer == CollisionLayers.Player)
        {
            IsActive = false;
        }
    }
}