namespace TheAdventure.Exceptions;

// Thrown when a graphical asset (the font atlas) can't be turned into a usable
// texture. Like WordListException, it means a broken install, not player error.
public sealed class AssetLoadException : Exception
{
    public AssetLoadException(string message)
        : base(message) { }

    public AssetLoadException(string message, Exception innerException)
        : base(message, innerException) { }
}
