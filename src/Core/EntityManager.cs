/**
 * [LAYER: INFRASTRUCTURE]
 */

using Domain;
using Plumbing;

namespace Core;

public class EntityManager
{
    // Entity collections
    private readonly List<EnemyAircraft> _enemies = new();
    private readonly List<Projectile> _projectiles = new();
    private readonly List<PowerUp> _powerUps = new();
    private readonly List<ParticleEffect> _particles = new();
    
    // Object pools
    private readonly GenericPool<Projectile> _bulletPool;
    private readonly GenericPool<ParticleEffect> _particlePool;
    
    // Events
    public event Action<EnemyAircraft>? EnemyDestroyed;
    public event Action? PlayerHit;
    public event Action<PowerUp>? PowerUpCollected;
    
    public IReadOnlyList<EnemyAircraft> Enemies => _enemies;
    public IReadOnlyList<Projectile> Projectiles => _projectiles;
    public IReadOnlyList<PowerUp> PowerUps => _powerUps;
    public IReadOnlyList<ParticleEffect> Particles => _particles;
    public GenericPool<ParticleEffect> ParticlePool => _particlePool;
    
    public EntityManager()
    {
        _bulletPool = new GenericPool<Projectile>(64, 256, p => p.IsActive = false);
        _particlePool = new GenericPool<ParticleEffect>(64, 256);
    }
    
    public void AddEnemy(EnemyAircraft enemy) => _enemies.Add(enemy);
    public void AddPowerUp(PowerUp powerUp) => _powerUps.Add(powerUp);
    
    public void SpawnPlayerBullet(Projectile bullet) => _projectiles.Add(bullet);
    public void SpawnEnemyBullet(Action<Projectile> callback) => 
        callback(new Projectile(default, default, 0, 0, 0)); // Factory pattern in caller
    
    public Projectile CreateBullet(Func<Projectile> factory) => _bulletPool.Acquire();
    
    public void SpawnParticle(Position pos, Vector2 dir, float speed, float scale)
    {
        var particle = _particlePool.Acquire();
        particle.Reset(pos, dir, speed, scale);
        _particles.Add(particle);
    }
    
    public void UpdateEntities(float deltaTime, PlayerPlane player, Position playerPos)
    {
        // Update enemies
        foreach (var enemy in _enemies)
        {
            enemy.Update(deltaTime);
            if (enemy is EnemyBomber bomber)
            {
                bomber.TrackPlayer(playerPos);
            }
        }
        
        // Update projectiles
        foreach (var proj in _projectiles) proj.Update(deltaTime);
        
        // Update powerups
        foreach (var pup in _powerUps) pup.Update(deltaTime);
        
        // Update particles
        for (int i = _particles.Count - 1; i >= 0; i--)
        {
            _particles[i].Update(deltaTime);
            if (!_particles[i].IsActive)
            {
                _particlePool.Release(_particles[i]);
                _particles.RemoveAt(i);
            }
        }
    }
    
    public void ProcessCollisions(PlayerPlane player, Action<SoundId> playSound)
    {
        var collidables = new List<ICollidable>();
        if (player.IsActive) collidables.Add(player);
        collidables.AddRange(_enemies);
        collidables.AddRange(_projectiles);
        collidables.AddRange(_powerUps);
        
        for (int i = 0; i < collidables.Count; i++)
        {
            for (int j = i + 1; j < collidables.Count; j++)
            {
                var a = collidables[i];
                var b = collidables[j];
                
                if (!a.CanCollideWith(b) && !b.CanCollideWith(a)) continue;
                
                var posA = (a as Entity)?.Position ?? default;
                var posB = (b as Entity)?.Position ?? default;
                
                if (a.Hitbox.Intersects(posA, posB))
                {
                    ResolveCollision(a, b, player, playSound);
                }
            }
        }
    }
    
    private void ResolveCollision(ICollidable a, ICollidable b, PlayerPlane player, Action<SoundId> playSound)
    {
        a.OnCollision(b);
        b.OnCollision(a);
        
        // Projectile vs Enemy
        if (IsBulletEnemyCollision(a, b, out var bullet, out var enemy) ||
            IsBulletEnemyCollision(b, a, out bullet, out enemy))
        {
            if (bullet.CollisionLayer == CollisionLayers.PlayerProjectile)
            {
                enemy.TakeDamage(bullet.Damage);
                if (!enemy.IsActive)
                {
                    EnemyDestroyed?.Invoke(enemy);
                    SpawnExplosion(enemy.Position, 1f);
                    playSound(new SoundId("explosion"));
                }
            }
        }
        
        // Player vs PowerUp
        if (IsPowerUpCollision(a, b, out var powerUp) ||
            IsPowerUpCollision(b, a, out powerUp))
        {
            if (player.IsActive)
            {
                player.CollectPowerUp(powerUp.Type);
                powerUp.IsActive = false;
                PowerUpCollected?.Invoke(powerUp);
                playSound(new SoundId("powerup"));
            }
        }
        
        // Player hit
        if (IsPlayerHit(a, b) || IsPlayerHit(b, a))
        {
            playSound(new SoundId("explosion"));
            SpawnExplosion(player.Position, 1.5f);
            PlayerHit?.Invoke();
        }
    }
    
    private bool IsBulletEnemyCollision(ICollidable a, ICollidable b, out Projectile bullet, out EnemyAircraft enemy)
    {
        bullet = a as Projectile;
        enemy = b as EnemyAircraft;
        return bullet != null && enemy != null;
    }
    
    private bool IsPowerUpCollision(ICollidable a, ICollidable b, out PowerUp powerUp)
    {
        powerUp = a as PowerUp;
        return powerUp != null && b.CollisionLayer == CollisionLayers.Player;
    }
    
    private bool IsPlayerHit(ICollidable a, ICollidable b)
    {
        return a.CollisionLayer == CollisionLayers.Player &&
               (b.CollisionLayer == CollisionLayers.EnemyProjectile || 
                b.CollisionLayer == CollisionLayers.Enemy);
    }
    
    public void SpawnExplosion(Position pos, float scale)
    {
        for (int i = 0; i < 8; i++)
        {
            var angle = (MathF.PI * 2 / 8) * i;
            SpawnParticle(pos, new Vector2(MathF.Cos(angle), MathF.Sin(angle)), 100f, scale);
        }
    }
    
    public void Cleanup()
    {
        _enemies.RemoveAll(e => !e.IsActive);
        _projectiles.RemoveAll(p => !p.IsActive);
        _powerUps.RemoveAll(p => !p.IsActive);
    }
    
    public void Clear()
    {
        _enemies.Clear();
        _projectiles.Clear();
        _powerUps.Clear();
        _particles.Clear();
    }
}