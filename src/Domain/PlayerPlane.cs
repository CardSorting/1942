/**
 * [LAYER: INFRASTRUCTURE]
 */

namespace Domain;

public class PlayerPlane : Entity, ICollidable
{
    private const float DefaultSpeed = 200f;
    private const float FireCooldown = 0.15f;
    private const float LoopDuration = 1.5f;
    private const float InvincibilityDuration = 2f;
    
    public int MaxHealth { get; } = 3;
    public int Health { get; private set; }
    public int Bombs { get; private set; } = 2;
    public int PowerLevel { get; private set; } = 1;
    public Hitbox Hitbox { get; } = new(12f);
    
    public int CollisionLayer => CollisionLayers.Player;
    public bool IsLooping => _loopTimer > 0;
    public bool IsInvincible => _invincibilityTimer > 0 || IsLooping;
    
    private float _fireTimer;
    private float _loopTimer;
    private float _invincibilityTimer;
    private Velocity _velocity;
    private readonly Rectangle _bounds;
    private readonly Action<Projectile> _onFireBullet;
    
    public PlayerPlane(Position startPosition, Rectangle bounds, Action<Projectile> onFireBullet) 
        : base(startPosition)
    {
        Health = MaxHealth;
        _bounds = bounds;
        _onFireBullet = onFireBullet;
    }
    
    public override void Update(float deltaTime)
    {
        if (!IsActive) return;
        
        UpdateTimers(deltaTime);
        
        if (!IsLooping)
        {
            ApplyMovement(deltaTime);
        }
        
        ClampToBounds();
    }
    
    public void SetMovementInput(Vector2 inputVector)
    {
        if (IsLooping) return;
        
        var direction = inputVector.Normalized();
        var speed = DefaultSpeed * MathF.Min(inputVector.Length, 1f);
        _velocity = new Velocity(direction, speed);
    }
    
    public bool TryFire()
    {
        if (!IsActive || IsLooping || _fireTimer > 0) return false;
        
        _fireTimer = FireCooldown;
        FireProjectiles();
        return true;
    }
    
    public void StartLoopDeLoop()
    {
        if (Bombs <= 0 || IsLooping || IsInvincible) return;
        
        Bombs--;
        _loopTimer = LoopDuration;
    }
    
    public void TakeDamage()
    {
        if (!IsActive || IsInvincible) return;
        
        Health--;
        _invincibilityTimer = InvincibilityDuration;
        
        if (Health <= 0)
        {
            IsActive = false;
        }
        else
        {
            // Downgrade power on hit
            PowerLevel = Math.Max(1, PowerLevel - 1);
        }
    }
    
    public void CollectPowerUp(PowerUpType type)
    {
        switch (type)
        {
            case PowerUpType.DoubleShot:
                PowerLevel = Math.Min(3, PowerLevel + 1);
                break;
            case PowerUpType.ExtraLife:
                Health = Math.Min(MaxHealth, Health + 1);
                break;
            case PowerUpType.ExtraBomb:
                Bombs = Math.Min(5, Bombs + 1);
                break;
        }
    }
    
    public bool CanCollideWith(ICollidable other) => 
        other.CollisionLayer == CollisionLayers.EnemyProjectile ||
        other.CollisionLayer == CollisionLayers.Enemy ||
        other.CollisionLayer == CollisionLayers.PowerUp;
    
    public void OnCollision(ICollidable other)
    {
        if (other.CollisionLayer == CollisionLayers.PowerUp)
        {
            // Handled by power-up collision
        }
        else if (!IsInvincible)
        {
            TakeDamage();
        }
    }
    
    private void UpdateTimers(float deltaTime)
    {
        if (_fireTimer > 0) _fireTimer -= deltaTime;
        if (_loopTimer > 0) _loopTimer -= deltaTime;
        if (_invincibilityTimer > 0) _invincibilityTimer -= deltaTime;
    }
    
    private void ApplyMovement(float deltaTime)
    {
        Position += _velocity.ToVector2() * deltaTime;
        _velocity = new Velocity(Vector2.Zero, 0);
    }
    
    private void ClampToBounds()
    {
        var x = Math.Clamp(Position.X, _bounds.Left + Hitbox.Radius, _bounds.Right - Hitbox.Radius);
        var y = Math.Clamp(Position.Y, _bounds.Top + Hitbox.Radius, _bounds.Bottom - Hitbox.Radius);
        Position = new Position(x, y);
    }
    
    private void FireProjectiles()
    {
        var forward = new Vector2(0, -1);
        
        // Single shot
        if (PowerLevel == 1)
        {
            SpawnBullet(Position, forward);
        }
        // Double shot
        else if (PowerLevel == 2)
        {
            SpawnBullet(new Position(Position.X - 10, Position.Y), forward);
            SpawnBullet(new Position(Position.X + 10, Position.Y), forward);
        }
        // Triple shot
        else
        {
            SpawnBullet(new Position(Position.X - 15, Position.Y), forward);
            SpawnBullet(Position, forward);
            SpawnBullet(new Position(Position.X + 15, Position.Y), forward);
        }
    }
    
    private void SpawnBullet(Position pos, Vector2 dir)
    {
        var bullet = new Projectile(pos, dir, 600f, CollisionLayers.PlayerProjectile, 1);
        _onFireBullet(bullet);
    }
}

public enum PowerUpType { DoubleShot, ExtraLife, ExtraBomb }