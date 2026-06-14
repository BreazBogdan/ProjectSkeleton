namespace TheAdventure.Exceptions;

// Thrown when the word list can't be loaded (missing file, empty, or no usable
// words). The game can't run without words, so this is genuinely unrecoverable,
// unlike the player just typing an unknown word, which is normal feedback.
public sealed class WordListException : Exception
{
    public WordListException(string message)
        : base(message) { }

    public WordListException(string message, Exception innerException)
        : base(message, innerException) { }
}
