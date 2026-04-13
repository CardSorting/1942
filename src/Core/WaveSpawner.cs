/**
 * [LAYER: INFRASTRUCTURE]
 */

using Domain;

namespace Core;

public class WaveSpawner
{
    private readonly Rectangle _gameBounds;
    private readonly Action<EnemyAircraft> _onSpawnEnemy;
    private readonly Action<PowerUp> _onSpawnPowerUp;
    private readonly Action<Projectile> _onFireBullet;
    
    private float _spawnTimer;
    private float _stageTimer;
    private int _stage = 1;
    
    public const float StageDuration = 60f;
    public const float ScreenWidth = 320f;
    public const float ScreenHeight = 480f;
    
    public int Stage => _stage;
    public float StageProgress => _stageTimer / StageDuration;
    
    public event Action<int>? StageAdvanced;
    
    public WaveSpawner(
        Rectangle gameBounds,
        Action<EnemyAircraft> onSpawnEnemy,
        Action<PowerUp> onSpawnPowerUp,
        Action<Projectile> onFireBullet)
    {
        _gameBounds = gameBounds;
        _onSpawnEnemy = onSpawnEnemy;
        _onSpawnPowerUp = onSpawnPowerUp;
        _onFireBullet = onFireBullet;
    }
    
    public void Reset()
    {
        _stage = 1;
        _stageTimer = 0;
        _spawnTimer = 0;
    }
    
    public void Update(float deltaTime, Position playerPosition)
    {
        _stageTimer += deltaTime;
        _spawnTimer -= deltaTime;
        
        if (_spawnTimer <= 0)
        {
            SpawnEnemyWave(playerPosition);
            ScheduleNextSpawn();
        }
        
        if (_stageTimer >= StageDuration)
        {
            AdvanceStage();
        }
    }
    
    private void SpawnEnemyWave(Position playerPosition)
    {
        var rand = new Random();
        var spawnY = -30f;
        
        // Formation spawning or individual
        if (rand.NextDouble() < 0.3)
        {
            SpawnFormation(rand, playerPosition);
        }
        else
        {
            SpawnSingle(rand, spawnY, playerPosition);
        }
    }
    
    private void SpawnFormation(Random rand, Position playerPosition)
    {
        var formationType = rand.Next(3);
        var startX = 40 + rand.Next(240);
        
        switch (formationType)
        {
            case 0: // V formation of fighters
                for (int i = 0; i < 5; i++)
                {
                    var x = startX + (i - 2) * 30;
                    var y = -30 - Math.Abs(i - 2) * 20;
                    SpawnFighter(new Position(x, y), playerPosition);
                }
                break;
                
            case 1: // Line of bombers
                for (int i = 0; i < 3; i++)
                {
                    var x = 60 + i * 100;
                    SpawnBomber(new Position(x, -50 - i * 40));
                }
                break;
                
            case 2: // Crossing zeros
                SpawnZero(new Position(-20, 50), 1);
                SpawnZero(new Position(ScreenWidth + 20, 100), -1);
                break;
        }
    }
    
    private void SpawnSingle(Random rand, float spawnY, Position playerPosition)
    {
        var spawnX = rand.Next(50, 270);
        var spawnPos = new Position(spawnX, spawnY);
        
        var roll = rand.NextDouble();
        var fighterWeight = 0.5 + _stage * 0.05;
        var bomberWeight = 0.2 + _stage * 0.02;
        
        if (roll < fighterWeight)
        {
            SpawnFighter(spawnPos, playerPosition);
        }
        else if (roll < fighterWeight + bomberWeight)
        {
            SpawnBomber(spawnPos);
        }
        else
        {
            var direction = rand.Next(2) == 0 ? -1 : 1;
            var startX = direction == -1 ? ScreenWidth + 20 : -20;
            SpawnZero(new Position(startX, spawnY + 50), direction);
        }
    }
    
    private void SpawnFighter(Position pos, Position target)
    {
        var enemy = new EnemyFighter(
            pos,
            new Vector2(target.X, target.Y),
            _onFireBullet,
            _onSpawnPowerUp,
            _gameBounds);
        _onSpawnEnemy(enemy);
    }
    
    private void SpawnBomber(Position pos)
    {
        var enemy = new EnemyBomber(pos, _onFireBullet, _onSpawnPowerUp, _gameBounds);
        _onSpawnEnemy(enemy);
    }
    
    private void SpawnZero(Position pos, int direction)
    {
        var enemy = new EnemyZero(pos, direction, _onFireBullet, _onSpawnPowerUp, _gameBounds);
        _onSpawnEnemy(enemy);
    }
    
    private void ScheduleNextSpawn()
    {
        var rand = new Random();
        var baseInterval = Math.Max(0.3f, 2f - _stage * 0.15f);
        _spawnTimer = baseInterval + (float)(rand.NextDouble() * 0.5f);
    }
    
    private void AdvanceStage()
    {
        _stage++;
        _stageTimer = 0;
        StageAdvanced?.Invoke(_stage);
    }
}