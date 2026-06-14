namespace TheAdventure.Models;

// Plain 8-bit-per-channel colour, just so the renderer can take
// DrawTile(rect, Palette.Green) instead of three loose bytes.
public readonly record struct Rgb(byte R, byte G, byte B);

// All the game colours in one place so the board's look can be tweaked here
// instead of digging through the drawing code.
public static class Palette
{
    public static readonly Rgb Background = new(18, 18, 19);
    public static readonly Rgb EmptyOutline = new(58, 58, 60);
    public static readonly Rgb TypingOutline = new(135, 138, 140);

    public static readonly Rgb Correct = new(83, 141, 78);
    public static readonly Rgb Present = new(181, 159, 59);
    public static readonly Rgb Absent = new(58, 58, 60);

    public static readonly Rgb TextBright = new(255, 255, 255);
    public static readonly Rgb TextDim = new(215, 218, 220);

    public static readonly Rgb KeyIdle = new(75, 77, 80);
    public static readonly Rgb KeyAbsent = new(40, 40, 41);
    public static readonly Rgb KeyAbsentText = new(110, 110, 112);
}
