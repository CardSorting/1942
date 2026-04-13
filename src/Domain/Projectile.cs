/**
 * [LAYER: INFRASTRUCTURE]
 */

namespace Domain;

public class Projectile : Entity, ICollidable
{
    public Hitbox Hitbox { get; }
    public int CollisionLayer { get; }
    public int Damage { get; }
    
    private Velocity _velocity;
    private readonly Rectangle _bounds;
    
    public Projectile(Position position, Vector2 direction, float speed, int collisionLayer, int damage)
        : base(position)
    {
        _velocity = new Velocity(direction.Normalized(), speed);
        CollisionLayer = collisionLayer;
        Damage = damage;
        Hitbox = new Hitbox(4f);
        Rotation = MathF.Atan2(direction.Y, direction.X);
        
        // Screen bounds for culling
        _bounds = new Rectangle(-50, -50, 420, 660);
    }
    
    public override void Update(float deltaTime)
    {
        if (!IsActive) return;
        
        Position += _velocity.ToVector2() * deltaTime;
        
        // Deactivate if out of bounds
        if (!_bounds.Contains(Position))
        {
            IsActive = false;
        }
    }
    
    public bool CanCollideWith(ICollidable other)
    {
        // Player bullets hit enemies and enemy bullets
        if (CollisionLayer == CollisionLayers.PlayerProjectile)
        {
            return other.CollisionLayer == CollisionLayers.Enemy ||
                   other.CollisionLayer == CollisionLayers.EnemyProjectile;
        }
        // Enemy bullets hit players
        if (CollisionLayer == CollisionLayers.EnemyProjectile)
        {
            return other.CollisionLayer == CollisionLayers.Player;
        }
        return false;
    }
    
    public void OnCollision(ICollidable other)
    {
        IsActive = false;
    }
}