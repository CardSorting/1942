/**
 * [LAYER: INFRASTRUCTURE]
 */

using Domain;

namespace Core;

// Input Port - Domain defines what it needs
public interface IInputPort
{
    Vector2 GetMovementInput();
    bool IsFirePressed();
    bool IsLoopDeLoopPressed();
    bool IsPausePressed();
    bool IsRestartPressed();
}

// Output Ports - Infrastructure implements these
public interface IRenderPort
{
    void ClearScreen(Color backgroundColor);
    void DrawSprite(SpriteId sprite, Position position, float rotation, Color? tint = null, int frame = 0);
    void DrawText(string text, Position position, Color color, float scale = 1f);
    void Present();
}

public interface IAudioPort
{
    void PlaySound(SoundId sound);
    void PlayMusic(MusicId music, bool loop = true);
    void StopMusic();
    void SetMasterVolume(float volume);
    void SetSfxVolume(float volume);
    void SetMusicVolume(float volume);
}

public interface IStoragePort
{
    Task SaveHighScores(List<HighScoreEntry> scores);
    Task<List<HighScoreEntry>> LoadHighScores();
}

// View Models for UI
public record SpriteId(string Name, int FrameCount = 1);

public record Color(byte R, byte G, byte B, byte A = 255)
{
    public static readonly Color White = new(255, 255, 255);
    public static readonly Color Black = new(0, 0, 0);
    public static readonly Color Red = new(255, 0, 0);
    public static readonly Color Green = new(0, 255, 0);
    public static readonly Color Blue = new(0, 0, 255);
    public static readonly Color Yellow = new(255, 255, 0);
    public static readonly Color Cyan = new(0, 255, 255);
    public static readonly Color Magenta = new(255, 0, 255);
    public static readonly Color Transparent = new(0, 0, 0, 0);
}

public record EntityViewModel(
    Guid Id,
    SpriteId Sprite,
    Position Position,
    float Rotation,
    Color Tint
);

public record ParticleViewModel(
    Position Position,
    float Scale,
    Color Color,
    float Alpha,
    int Frame
);

public record SoundId(string Name);
public record MusicId(string Name);

public record HighScoreEntry(string Initials, int Score, DateTime Date);

// Game State View Model for UI
public record GameSessionState(
    int Score,
    int HighScore,
    int Lives,
    int Bombs,
    int Stage,
    float StageProgress,
    bool IsPaused,
    bool IsGameOver,
    float TimeScale
);