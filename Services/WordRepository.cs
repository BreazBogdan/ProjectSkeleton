using TheAdventure.Exceptions;

namespace TheAdventure.Services;

// Loads the valid five-letter words and gives the game two things: a random
// answer and a "is this a real word" check. Everything is stored upper-cased
// so comparisons are case-insensitive.
public sealed class WordRepository
{
    public const int WordLength = 5;

    private readonly List<string> _words = new();        // ordered, for random pick
    private readonly HashSet<string> _validWords = new(); // O(1) membership

    public int Count => _words.Count;

    // Reads the file and keeps only the well-formed entries (exactly five
    // letters, alphabetic). Throws if the file is missing or has no usable words.
    public async Task LoadAsync(string path)
    {
        if (!File.Exists(path))
            throw new WordListException($"Word list file was not found at '{path}'.");

        string[] lines;
        try
        {
            lines = await File.ReadAllLinesAsync(path);
        }
        catch (IOException ex)
        {
            throw new WordListException($"Could not read the word list at '{path}'.", ex);
        }

        foreach (string line in lines)
        {
            string word = line.Trim().ToUpperInvariant();
            if (word.Length == WordLength && word.All(char.IsLetter) && _validWords.Add(word))
                _words.Add(word);
        }

        if (_words.Count == 0)
            throw new WordListException($"The word list at '{path}' contained no valid {WordLength}-letter words.");
    }

    public bool IsValidWord(string word) => _validWords.Contains(word.ToUpperInvariant());

    public string PickRandomAnswer(Random random) => _words[random.Next(_words.Count)];
}
