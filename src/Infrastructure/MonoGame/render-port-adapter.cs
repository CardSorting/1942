using Domain;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Infrastructure;

/**
 * [LAYER: INFRASTRUCTURE]
 */

/// <summary>
/// MonoGame adapter for IRenderPort - handles all rendering through Direct2D/SpriteBatch
/// </summary>
public class RenderPortAdapter : GraphicsDevice, IRenderPort
{
    private readonly GraphicsDevice _device;
    private readonly SpriteBatch _spriteBatch;
    private readonly Dictionary<string, Texture2D> _spriteCache;
    private readonly Dictionary<string, Font> _fontCache;
    
    public RenderPortAdapter(GraphicsDevice device)
        : base(device)
    {
        _device = device;
        _spriteBatch = new SpriteBatch(device);
        _spriteCache = new Dictionary<string, Texture2D>();
        _fontCache = new Dictionary<string, Font>();
    }
    
    public override void Present()
    {
        base.Present();
    }
    
    public override void Dispose()
    {
        _spriteBatch.Dispose();
        base.Dispose();
    }
    
    public void ClearScreen(Color backgroundColor)
    {
        _device.Clear(new Color(backgroundColor.R, backgroundColor.G, backgroundColor.B, backgroundColor.A));
    }
    
    public void LoadSprite(string filename, string name)
    {
        if (_spriteCache.ContainsKey(name)) return;
        
        var texture = LoadTexture(filename);
        if (texture != null)
            _spriteCache[name] = texture;
    }
    
    public void LoadFont(string filename, string name, int size)
    {
        if (_fontCache.ContainsKey(name)) return;
        
        var font = LoadFont(filename, size);
        if (font != null)
            _fontCache[name] = font;
    }
    
    public SpriteFont GetSpriteFont(string name)
    {
        if (_fontCache.TryGetValue(name, out var font))
            return font;
        return null;
    }
    
    private SpriteFont LoadFont(string filename, int size)
    {
        try
        {
            var font = new Font(filename, size);
            _fontCache[filename] = font;
            return font;
        }
        catch
        {
            return null;
        }
    }
    
    private Texture2D LoadTexture(string filename)
    {
        try
        {
            var texture = Texture2D.FromFile(_device, filename);
            _spriteCache[filename] = texture;
            return texture;
        }
        catch
        {
            return null;
        }
    }
    
    public Texture2D GetSpriteTexture(SpriteId sprite)
    {
        // Create procedural placeholder sprites if content doesn't exist
        var key = core.SpriteId(sprite);
        if (_spriteCache.TryGetValue(key, out var texture))
            return texture;
        
        return CreatePlaceholderTexture(sprite);
    }
    
    private Texture2D CreatePlaceholderTexture(SpriteId sprite)
    {
        var w = 32;
        var h = 32;
        var tex = new Texture2D(_device, w, h);
        var data = new Color[w * h];
        
        Color color;
        switch (sprite.Name.ToLower())
        {
            case "player":
                color = new Color(0, 255, 0); break;
            case "enemy1":
                color = new Color(255, 0, 0); break;
            case "enemy2":
                color = new Color(255, 165, 0); break;
            case "enemy3":
                color = new Color(0, 255, 255); break;
            case "bullet":
                color = new Color(255, 255, 0); break;
            case "powerup":
                color = new Color(255, 0, 255); break;
            case "explosions":
                color = new Color(255, 100, 0); break;
            case "explosions0": color = new Color(0, 0, 255); break;
            case "explosions1": color = new Color(0, 255, 0); break;
            default:
                color = Color.White;
        }
        
        for (int i = 0; i < data.Length; i++)
            data[i] = color;
        
        tex.SetData(data);
        _spriteCache[core.SpriteId(sprite)] = tex;
        return tex;
    }
    
    public void DrawSprite(SpriteId sprite, Position position, float rotation, Color? tint = null, int frame = 0)
    {
        if (tint.HasValue && tint.Value.A == 0) return;
        
        _spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.NonPremultiplied);
        
        var scale = new Vector2(2f, 2f);
        var color = tint ?? Color.White;
        
        _spriteBatch.Draw(
            GetSpriteTexture(sprite),
            new Vector2(position.X, position.Y),
            null,
            color,
            rotation,
            new Vector2(16, 16),
            scale,
            SpriteEffects.None,
            0);
        
        _spriteBatch.End();
    }
    
    public void DrawText(string text, Position position, Color color, float scale = 1f)
    {
        var font = GetSpriteFont("default");
        if (font == null) font = new Font("Arial", 12);
        
        var fontSize = 12 * scale;
        _spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend);
        _spriteBatch.DrawString(font, text, new Vector2(position.X, position.Y), color, 0f, 
            new Vector2(0, fontSize), scale, SpriteEffects.None, 0);
        _spriteBatch.End();
    }
}

// Simplified Font wrapper around SpriteFont
public class Font
{
    private readonly SpriteFont _spriteFont;
    private readonly int _size;
    
    public Font(string filename, int size)
    {
        var content = new Content.ContentManager(new DefaultContentManager.FileSystem(), "Content");
        try
        {
            _spriteFont = content.Load<SpriteFont>(filename);
            _size = size;
        }
        catch
        {
            // Fallback: Create missing font
            _spriteFont = new FallbackSpriteFont(size);
            _size = size;
        }
    }
    
    public class FallbackSpriteFont : SpriteFont
    {
        public FallbackSpriteFont(int size) : base(null)
        {
            // Abstract constructor - fill in with cancellation token
        }
        
        public override Vector2 MeasureString(string text)
        {
            return new Vector2(text.Length * 12 * (size / 12f), 14 * (size / 12f));
        }
    }
}

public static class core
{
    public static string SpriteId(SpriteId sprite)
    {
        return sprite.Frame > 0 ? $"{sprite.Name}{sprite.Frame}" : sprite.Name;
    }
}