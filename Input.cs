using Silk.NET.SDL;

namespace TheAdventure;

// Reads SDL input and raises game-level events. The engine subscribes to these
// instead of polling, so key handling stays in one place. Reacting only to the
// initial key-down also means auto-repeat is ignored for free.
public sealed unsafe class Input
{
    private readonly Sdl _sdl;

    public event Action<char>? LetterTyped;
    public event Action? SubmitPressed;
    public event Action? DeletePressed;

    public Input(Sdl sdl) => _sdl = sdl;

    // Drains the SDL event queue. Returns true when the player wants to quit.
    public bool ProcessInput()
    {
        var ev = new Event();
        while (_sdl.PollEvent(ref ev) != 0)
        {
            switch ((EventType)ev.Type)
            {
                case EventType.Quit:
                    return true;

                case EventType.Keydown:
                    if (HandleKeyDown(ev.Key.Keysym.Scancode))
                        return true;
                    break;
            }
        }

        return false;
    }

    // Turns a physical key into a game event. Returns true only for "quit".
    private bool HandleKeyDown(Scancode scancode)
    {
        if (scancode is >= Scancode.ScancodeA and <= Scancode.ScancodeZ)
        {
            // A..Z scancodes are contiguous, so the offset from A gives the letter.
            char letter = (char)('A' + (scancode - Scancode.ScancodeA));
            LetterTyped?.Invoke(letter);
            return false;
        }

        switch (scancode)
        {
            case Scancode.ScancodeReturn:
                SubmitPressed?.Invoke();
                return false;

            case Scancode.ScancodeBackspace:
                DeletePressed?.Invoke();
                return false;

            case Scancode.ScancodeEscape:
                return true;

            default:
                return false;
        }
    }
}
