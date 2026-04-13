/**
 * [LAYER: INFRASTRUCTURE]
 */

namespace Domain;

public abstract class EnemyAircraft : Entity, ICollidable
{
    public Hitbox Hitbox { get; protected set; }
    public int CollisionLayer => CollisionLayers.Enemy;
    public int Health { get; protected set; }
    public int ScoreValue { get; protected set; }
    
    protected Velocity _velocity;
    protected Rectangle _bounds;
    protected float _spawnTime;
    protected Action<Projectile> _onFireBullet;
    protected Action<PowerUp> _onSpawnPowerUp;
    
    public EnemyAircraft(
        Position startPosition,
        Action<Projectile> onFireBullet,
        Action<PowerUp> onSpawnPowerUp,
        Rectangle bounds) : base(startPosition)
    {
        _onFireBullet = onFireBullet;
        _onSpawnPowerUp = onSpawnPowerUp;
        _bounds = bounds;
        _spawnTime = 0;
    }
    
    public virtual void TakeDamage(int damage)
    {
        Health -= damage;
        if (Health <= 0)
        {
            IsActive = false;
            OnDestroyed();
        }
    }
    
    protected virtual void OnDestroyed()
    {
        // Chance to drop power-up
        var rand = new Random((int)Id.GetHashCode());
        if (rand.NextDouble() < 0.15) // 15% drop rate
        {
            var types = Enum.GetValues<PowerUpType>();
            var type = types[rand.Next(types.Length)];
            _onSpawnPowerUp(new PowerUp(Position, type));
        }
    }
    
    public bool CanCollideWith(ICollidable other) =>
        other.CollisionLayer == CollisionLayers.Player ||
        other.CollisionLayer == CollisionLayers.PlayerProjectile;
    
    public void OnCollision(ICollidable other)
    {
        // Destroyed on contact with player (classic 1942 behavior)
        if (other.CollisionLayer == CollisionLayers.Player)
        {
            IsActive = false;
        }
    }
}

// Small fast fighter - dives at player
public class EnemyFighter : EnemyAircraft
{
    private const float Speed = 120f;
    private float _diveTimer;
    private bool _diving;
    private Vector2 _diveTarget;
    
    public EnemyFighter(
        Position startPosition,
        Vector2 targetPosition,
        Action<Projectile> onFireBullet,
        Action<PowerUp> onSpawnPowerUp,
        Rectangle bounds) 
        : base(startPosition, onFireBullet, onSpawnPowerUp, bounds)
    {
        Hitbox = new Hitbox(10f);
        Health = 1;
        ScoreValue = 100;
        
        // Start with horizontal movement
        var dir = targetPosition.X < startPosition.X ? new Vector2(-1, 0) : new Vector2(1, 0);
        _velocity = new Velocity(dir, Speed);
        _diveTimer = 1.5f;
        _diveTarget = targetPosition;
    }
    
    public override void Update(float deltaTime)
    {
        if (!IsActive) return;
        
        _spawnTime += deltaTime;
        _diveTimer -= deltaTime;
        
        if (!_diving && _diveTimer <= 0)
        {
            _diving = true;
            // Dive at player's position when timer started
            var diveDir = (_diveTarget - new Vector2(Position.X, Position.Y)).Normalized();
            diveDir = new Vector2(diveDir.X, MathF.Max(diveDir.Y, 0.3f)).Normalized(); // Ensure downward
            _velocity = new Velocity(diveDir, Speed * 1.8f);
        }
        
        Position += _velocity.ToVector2() * deltaTime;
        Rotation = MathF.Atan2(_velocity.Direction.Y, _velocity.Direction.X) + MathF.PI / 2;
        
        // Determine facing direction for sprite
        if (_velocity.Direction.X < 0)
        {
            // Would flip sprite in renderer
        }
        
        // Cull if off screen
        if (Position.Y > _bounds.Bottom + 50 || Position.X < _bounds.Left - 50 || Position.X > _bounds.Right + 50)
        {
            IsActive = false;
        }
    }
}

// Medium bomber - flies straight, fires at player
public class EnemyBomber : EnemyAircraft
{
    private const float Speed = 60f;
    private float _fireTimer;
    
    private Position _playerPosition;
    
    public EnemyBomber(
        Position startPosition,
        Action<Projectile> onFireBullet,
        Action<PowerUp> onSpawnPowerUp,
        Rectangle bounds) 
        : base(startPosition, onFireBullet, onSpawnPowerUp, bounds)
    {
        Hitbox = new Hitbox(16f);
        Health = 3;
        ScoreValue = 400;
        _velocity = new Velocity(new Vector2(0, 1), Speed);
        _fireTimer = 1.5f;
    }
    
    public void TrackPlayer(Position playerPosition)
    {
        _playerPosition = playerPosition;
    }
    
    public override void Update(float deltaTime)
    {
        if (!IsActive) return;
        
        _spawnTime += deltaTime;
        _fireTimer -= deltaTime;
        
        Position += _velocity.ToVector2() * deltaTime;
        Rotation = 0; // Upright
        
        // Fire at player
        if (_fireTimer <= 0)
        {
            _fireTimer = 2f;
            FireAtPlayer();
        }
        
        if (Position.Y > _bounds.Bottom + 50)
        {
            IsActive = false;
        }
    }
    
    private void FireAtPlayer()
    {
        if (!_playerPosition.Equals(default))
        {
            var dir = (_playerPosition - Position).Normalized();
            _onFireBullet(new Projectile(Position, dir, 200f, CollisionLayers.EnemyProjectile, 1));
        }
    }
}

// Heavy zero fighter - swoops in arcs
public class EnemyZero : EnemyAircraft
{
    private const float Speed = 80f;
    private float _swoopTime;
    private Vector2 _startX;
    private float _direction;
    
    public EnemyZero(
        Position startPosition,
        int direction, // -1 = left to right, 1 = right to left
        Action<Projectile> onFireBullet,
        Action<PowerUp> onSpawnPowerUp,
        Rectangle bounds) 
        : base(startPosition, onFireBullet, onSpawnPowerUp, bounds)
    {
        Hitbox = new Hitbox(14f);
        Health = 2;
        ScoreValue = 300;
        _startX = new Vector2(startPosition.X, startPosition.Y);
        _direction = direction;
    }
    
    public override void Update(float deltaTime)
    {
        if (!IsActive) return;
        
        _swoopTime += deltaTime * 2f;
        
        // Sine wave swoop pattern
        var x = _startX.X + _direction * _swoopTime * 60f;
        var y = _startX.Y + MathF.Sin(_swoopTime) * 80f + _swoopTime * 20f;
        
        Position = new Position(x, y);
        
        // Calculate rotation from velocity approximation
        var dx = 60f * _direction;
        var dy = MathF.Cos(_swoopTime) * 160f + 20f;
        Rotation = MathF.Atan2(dy, dx) + MathF.PI / 2;
        
        if (Position.Y > _bounds.Bottom + 100 || Position.X < _bounds.Left - 100 || Position.X > _bounds.Right + 100)
        {
            IsActive = false;
        }
    }
}