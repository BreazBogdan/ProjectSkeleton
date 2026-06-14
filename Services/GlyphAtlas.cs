namespace TheAdventure.Services;

// Maps a character to its slot in the font atlas (Assets/font.png). The atlas is
// a single horizontal strip of square cells, one per glyph, in the order below.
// So a character's source rect is just (column * Cell, 0, Cell, Cell).
public static class GlyphAtlas
{
    public const int Cell = 64; // pixel size of one glyph cell

    private const string Chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";

    // Atlas column for a character, or -1 if there's no glyph for it (e.g. space,
    // which the text drawer just skips).
    public static int ColumnOf(char c) => Chars.IndexOf(char.ToUpperInvariant(c));
}
