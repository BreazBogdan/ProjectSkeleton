using Silk.NET.SDL;

namespace TheAdventure;

// Owns the native SDL window. All the raw handle work (create window, create
// renderer, destroy) lives here so nothing else has to deal with SDL pointers.
// IDisposable + finalizer because the window is unmanaged memory.
public sealed unsafe class GameWindow : IDisposable
{
    private readonly Sdl _sdl;
    private Window* _window;
    private bool _disposed;

    public GameWindow(Sdl sdl, string title, int width, int height)
    {
        _sdl = sdl;

        _window = _sdl.CreateWindow(
            title,
            Sdl.WindowposCentered,
            Sdl.WindowposCentered,
            width,
            height,
            (uint)WindowFlags.Shown);

        if (_window is null)
        {
            Exception? ex = _sdl.GetErrorAsException();
            throw ex ?? new Exception("Failed to create the SDL window.");
        }
    }

    // Returns the renderer as an IntPtr so callers don't need pointer types.
    public IntPtr CreateRenderer()
    {
        Renderer* renderer = _sdl.CreateRenderer(_window, -1, (uint)RendererFlags.Accelerated);
        if (renderer is null)
        {
            Exception? ex = _sdl.GetErrorAsException();
            throw ex ?? new Exception("Failed to create the SDL renderer.");
        }

        _sdl.RenderSetVSync(renderer, 1);
        return (IntPtr)renderer;
    }

    private void ReleaseUnmanagedResources()
    {
        if (_window is not null)
        {
            _sdl.DestroyWindow(_window);
            _window = null;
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

    ~GameWindow() => ReleaseUnmanagedResources();
}
