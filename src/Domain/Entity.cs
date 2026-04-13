/**
 * [LAYER: INFRASTRUCTURE]
 */

namespace Domain;

public abstract class Entity
{
    public Guid Id { get; } = Guid.NewGuid();
    public Position Position { get; set; }
    public float Rotation { get; set; }
    public bool IsActive { get; set; } = true;
    
    protected Entity(Position position)
    {
        Position = position;
    }
    
    public abstract void Update(float deltaTime);
}

public interface ICollidable
{
    Hitbox Hitbox { get; }
    int CollisionLayer { get; }
    bool CanCollideWith(ICollidable other);
    void OnCollision(ICollidable other);
}

public static class CollisionLayers
{
    public const int Player = 1;
    public const int Enemy = 2;
    public const int PlayerProjectile = 4;
    public const int EnemyProjectile = 8;
    public const int PowerUp = 16;
}