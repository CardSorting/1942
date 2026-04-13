/**
 * [LAYER: INFRASTRUCTURE]
 */

using Domain;

namespace Core;

public class GameSession
{
    private readonly IInputPort _input;
    private readonly IRenderPort _renderer;
    private readonly IAudioPort _audio;
    private readonly IStoragePort _storage;
    
    private PlayerPlane _player = null!;
    private EntityManager _entities = null!;
    private WaveSpawner _spawner = null!;
    
    private int _score;
    private int _highScore;
    private float _timeScale = 1f;
    
    public bool IsGameOver { get; private set; }
    public bool IsPaused { get; private set; }
    public int Score => _score;
    
    private readonly Rectangle _gameBounds = new(0, 0, WaveSpawner.ScreenWidth, WaveSpawner.ScreenHeight);
    
    public GameSession(IInputPort input, IRenderPort renderer, IAudioPort audio, IStoragePort storage)
    {
        _input = input;
        _renderer = renderer;
        _audio = audio;
        _storage = storage;
    }
    
    public async Task InitializeAsync()
    {
        var scores = await _storage.LoadHighScores();
        _highScore = scores.FirstOrDefault()?.Score ?? 0;
        
        _entities = new EntityManager();
        _entities.EnemyDestroyed += OnEnemyDestroyed;
        _entities.PlayerHit += OnPlayerHit;
        
        _spawner = new WaveSpawner(
            _gameBounds,
            enemy => _entities.AddEnemy(enemy),
            pup => _entities.AddPowerUp(pup),
            bullet => _entities.SpawnPlayerBullet(bullet));
        
        _spawner.StageAdvanced += stage => _player?.CollectPowerUp(PowerUpType.ExtraLife);
        
        StartNewGame();
    }
    
    public void StartNewGame()
    {
        _score = 0;
        IsGameOver = false;
        IsPaused = false;
        _timeScale = 1f;
        
        _entities.Clear();
        _spawner.Reset();
        
        _player = new PlayerPlane(
            new Position(WaveSpawner.ScreenWidth / 2, WaveSpawner.ScreenHeight - 60),
            _gameBounds,
            bullet => _entities.SpawnPlayerBullet(bullet));
        
        _audio.PlayMusic(new MusicId("bgm"));
    }
    
    public void Update(float deltaTime)
    {
        if (IsGameOver) return;
        
        if (IsPaused)
        {
            UpdatePaused();
            return;
        }
        
        HandleInput();
        
        var scaledDelta = deltaTime * (1f + (_spawner.Stage - 1) * 0.1f);
        
        _player.Update(scaledDelta);
        _entities.UpdateEntities(scaledDelta, _player, _player.Position);
        _spawner.Update(scaledDelta, _player.Position);
        _entities.ProcessCollisions(_player, sound => _audio.PlaySound(sound));
        _entities.Cleanup();
        
        if (!_player.IsActive)
        {
            EndGame();
        }
    }
    
    private void HandleInput()
    {
        if (_input.IsPausePressed())
        {
            IsPaused = true;
            return;
        }
        
        _player.SetMovementInput(_input.GetMovementInput());
        
        if (_input.IsFirePressed() && _player.TryFire())
        {
            _audio.PlaySound(new SoundId("shoot"));
        }
        
        if (_input.IsLoopDeLoopPressed())
        {
            _player.StartLoopDeLoop();
        }
        
        if (_input.IsRestartPressed() && IsGameOver)
        {
            StartNewGame();
        }
    }
    
    private void UpdatePaused()
    {
        if (_input.IsPausePressed())
        {
            IsPaused = false;
        }
    }
    
    public void Render()
    {
        _renderer.ClearScreen(new Color(0, 0, 80));
        RenderEntities();
        RenderHUD();
        _renderer.Present();
    }
    
    private void RenderEntities()
    {
        // Player
        RenderEntity(_player, new SpriteId("player"));
        
        // Enemies
        foreach (var enemy in _entities.Enemies)
        {
            var sprite = enemy switch
            {
                EnemyFighter => new SpriteId("enemy1"),
                EnemyBomber => new SpriteId("enemy2"),
                EnemyZero => new SpriteId("enemy3"),
                _ => new SpriteId("enemy1")
            };
            RenderEntity(enemy, sprite);
        }
        
        // Projectiles
        foreach (var proj in _entities.Projectiles)
            RenderEntity(proj, new SpriteId("bullet"));
        
        // PowerUps
        foreach (var pup in _entities.PowerUps)
            RenderEntity(pup, new SpriteId("powerup"));
        
        // Particles
        foreach (var p in _entities.Particles)
            _renderer.DrawSprite(new SpriteId("explosions", 8), p.Position, 0, 
                new Color(255, 200, 50, (byte)(255 * p.Alpha)), p.Frame);
    }
    
    private void RenderEntity(Entity entity, SpriteId sprite)
    {
        if (!entity.IsActive) return;
        
        var tint = Color.White;
        if (entity is PlayerPlane p && p.IsInvincible)
        {
            var alpha = (byte)(200 + MathF.Sin(Environment.TickCount * 0.01f) * 55);
            tint = new Color(255, 255, 255, alpha);
        }
        
        _renderer.DrawSprite(sprite, entity.Position, entity.Rotation, tint);
    }
    
    private void RenderHUD()
    {
        _renderer.DrawText($"SCORE {_score:D6}", new Position(10, 10), Color.White);
        _renderer.DrawText($"HIGH {_highScore:D6}", new Position(180, 10), Color.Yellow);
        
        var lifeX = 10f;
        for (int i = 0; i < _player.Health; i++)
            _renderer.DrawSprite(new SpriteId("player"), new Position(lifeX + i * 16, 35), 0, 
                new Color(255, 255, 255, 150), 0);
        
        _renderer.DrawText($"BOMBS {_player.Bombs}", new Position(100, 32), Color.Cyan);
        _renderer.DrawText($"STAGE {_spawner.Stage}", new Position(260, 32), Color.Green);
        
        var progress = (int)((_spawner.StageProgress) * 300 / 6);
        _renderer.DrawText(new string('=', progress), new Position(10, 450), Color.Green);
        
        if (IsPaused)
            _renderer.DrawText("PAUSED", new Position(130, 240), Color.Yellow, 2f);
        
        if (IsGameOver)
        {
            _renderer.DrawText("GAME OVER", new Position(100, 220), Color.Red, 2f);
            _renderer.DrawText("PRESS ENTER TO RESTART", new Position(60, 260), Color.White);
        }
    }
    
    private void OnEnemyDestroyed(EnemyAircraft enemy)
    {
        _score += enemy.ScoreValue;
    }
    
    private void OnPlayerHit()
    {
        if (!_player.IsActive)
        {
            EndGame();
        }
    }
    
    private void EndGame()
    {
        IsGameOver = true;
        _audio.StopMusic();
        
        if (_score > _highScore)
        {
            _highScore = _score;
        }
    }
}
