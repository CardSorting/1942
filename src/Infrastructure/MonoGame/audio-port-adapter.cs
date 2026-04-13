using Domain;
using Microsoft.Xna.Framework;

namespace Infrastructure;

/**
 * [LAYER: INFRASTRUCTURE]
 */

/// <summary>
/// MonoGame adapter for IAudioPort - handles audio playback
/// </summary>
public class AudioPortAdapter : IAudioPort
{
    private readonly SoundEffect[] _sounds;
    private Song? _music;
    private Song? _currentMusic;
    private float _masterVolume = 1f;
    private float _sfxVolume = 1f;
    private float _musicVolume = 1f;
    
    public AudioPortAdapter(string contentPath)
    {
        _sounds = new SoundEffect[8];
    }
    
    public static AudioPortAdapter CreateInstance(string contentPath)
    {
        return new AudioPortAdapter(contentPath);
    }
    
    public void PlaySound(SoundId sound)
    {
        if (_sounds.Length == 0) return;
        
        try
        {
            var index = sound.Name.ToLower() switch
            {
                "shoot" => 0,
                "explosion" => 1,
                "powerup" => 2,
                "bomb" => 3,
                "hit" => 4,
                "score" => 5,
                "ui" => 6,
                "gameover" => 7,
                _ => 0
            };
            
            _sounds[index]?.Play(_sfxVolume);
        }
        catch (Exception)
        {
            // Silently fail if sound doesn't exist
        }
    }
    
    public void PlayMusic(MusicId music, bool loop = true)
    {
        try
        {
            if (_currentMusic?.Name == music.Name)
                return;
            
            _currentMusic?.Stop();
            _currentMusic = null;
            
            // For now, play placeholder music
            // In production, use content manager to load actual music
            
            _currentMusic = new PlaceholderSong(music.Name, loop);
            _currentMusic.Play();
        }
        catch (Exception)
        {
            // Silently fail
        }
    }
    
    public void StopMusic()
    {
        _currentMusic?.Stop();
        _currentMusic = null;
    }
    
    public void SetMasterVolume(float volume)
    {
        _masterVolume = Math.Clamp(volume, 0f, 1f);
    }
    
    public void SetSfxVolume(float volume)
    {
        _sfxVolume = volume * 0.5f;
    }
    
    public void SetMusicVolume(float volume)
    {
        _musicVolume = volume;
    }
}

/// Simple placeholder for music
public class PlaceholderSong : Song
{
    private float _volume = 0.3f;
    private float _pitch = 0f;
    private float _pan = 0f;
    private bool _isLooped = true;
    
    public string Name { get; }
    
    public PlaceholderSong(string name, bool loop)
        : base(null, null)
    {
        Name = name;
        _isLooped = loop;
    }
    
    public override void Play()
    {
        // In production, this would play actual audio
        // For now, do nothing as we're using placeholder
    }
    
    public override void Pause()
    {
        // Placeholder
    }
    
    public override void Resume()
    {
        // Placeholder
    }
    
    public override void Stop()
    {
        // Placeholder
    }
    
    public override float Volume
    {
        get => _volume;
        set => _volume = Math.Clamp(value, 0f, 1f);
    }
    
    public override float Pitch
    {
        get => _pitch;
        set => _pitch = value;
    }
    
    public override float Pan
    {
        get => _pan;
        set => _pan = value;
    }
    
    public override bool IsLooped
    {
        get => _isLooped;
        set => _isLooped = value;
    }
}