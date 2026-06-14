using Silk.NET.Maths;
using Silk.NET.SDL;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using TheAdventure.Exceptions;
using TheAdventure.Models;

namespace TheAdventure;

// Wraps the native SDL renderer and exposes a few drawing primitives (clear,
// filled rect, outline, textured quad) plus a PNG -> GPU texture loader. Owns
// unmanaged resources (the renderer and every texture), so it's IDisposable.
public sealed unsafe class GameRenderer : IDisposable
{
    private readonly Sdl _sdl;
    private Renderer* _renderer;

    private readonly Dictionary<int, IntPtr> _textures = new();
    private int _nextTextureId;
    private bool _disposed;

    public GameRenderer(Sdl sdl, GameWindow window)
    {
        _sdl = sdl;
        _renderer = (Renderer*)window.CreateRenderer();

        // Alpha blending so the font atlas's transparent background is kept
        // when glyphs are drawn over coloured tiles.
        _sdl.SetRenderDrawBlendMode(_renderer, BlendMode.Blend);
    }

    // Loads a PNG as a GPU texture and returns an int handle. Decode to RGBA,
    // build a surface, make a texture from it - the usual SDL + ImageSharp path.
    public int LoadTexture(string fileName, out int width, out int height)
    {
        if (!File.Exists(fileName))
            throw new AssetLoadException($"Texture file was not found at '{fileName}'.");

        using var stream = new FileStream(fileName, FileMode.Open, FileAccess.Read, FileShare.Read);
        using Image<Rgba32> image = Image.Load<Rgba32>(stream);

        width = image.Width;
        height = image.Height;

        var pixels = new byte[width * height * 4];
        image.CopyPixelDataTo(pixels.AsSpan());

        // Pin the array so the GC can't move it while SDL reads the pixels.
        fixed (byte* data = pixels)
        {
            Surface* surface = _sdl.CreateRGBSurfaceWithFormatFrom(
                data, width, height, 32, width * 4, (uint)PixelFormatEnum.Rgba32);
            if (surface is null)
                throw new AssetLoadException($"SDL failed to create a surface for '{fileName}'.");

            Texture* texture = _sdl.CreateTextureFromSurface(_renderer, surface);
            _sdl.FreeSurface(surface);
            if (texture is null)
                throw new AssetLoadException($"SDL failed to create a texture for '{fileName}'.");

            _sdl.SetTextureBlendMode(texture, BlendMode.Blend);
            _textures[_nextTextureId] = (IntPtr)texture;
        }

        return _nextTextureId++;
    }

    public void Clear(Rgb colour)
    {
        _sdl.SetRenderDrawColor(_renderer, colour.R, colour.G, colour.B, 255);
        _sdl.RenderClear(_renderer);
    }

    public void Present() => _sdl.RenderPresent(_renderer);

    public void FillRect(int x, int y, int width, int height, Rgb colour)
    {
        var rect = new Rectangle<int>(x, y, width, height);
        _sdl.SetRenderDrawColor(_renderer, colour.R, colour.G, colour.B, 255);
        _sdl.RenderFillRect(_renderer, in rect);
    }

    public void DrawOutline(int x, int y, int width, int height, Rgb colour)
    {
        var rect = new Rectangle<int>(x, y, width, height);
        _sdl.SetRenderDrawColor(_renderer, colour.R, colour.G, colour.B, 255);
        _sdl.RenderDrawRect(_renderer, in rect);
    }

    // Copies part of a texture onto the screen, tinted by colour. Tinting a
    // white glyph is how one white atlas gives us letters in any colour.
    public void DrawTexture(int textureId, int srcX, int srcY, int srcW, int srcH,
        int dstX, int dstY, int dstW, int dstH, Rgb tint)
    {
        if (!_textures.TryGetValue(textureId, out IntPtr handle))
            return;

        var texture = (Texture*)handle;
        var src = new Rectangle<int>(srcX, srcY, srcW, srcH);
        var dst = new Rectangle<int>(dstX, dstY, dstW, dstH);

        _sdl.SetTextureColorMod(texture, tint.R, tint.G, tint.B);
        _sdl.RenderCopy(_renderer, texture, &src, &dst);
    }

    private void ReleaseUnmanagedResources()
    {
        foreach (IntPtr handle in _textures.Values)
            _sdl.DestroyTexture((Texture*)handle);
        _textures.Clear();

        if (_renderer is not null)
        {
            _sdl.DestroyRenderer(_renderer);
            _renderer = null;
        }
    }

    public void Dispose()
    {
        if (_disposed)
            return;

        ReleaseUnmanagedResources();
        _disposed = true;
        GC.SuppressFinalize(this);
    }

    ~GameRenderer() => ReleaseUnmanagedResources();
}
