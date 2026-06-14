using TheAdventure.Models;
using TheAdventure.Services;

namespace TheAdventure;

// The game itself: holds the round state, turns key events into state changes,
// scores guesses, and draws the board, keyboard, messages and stats each frame.
// It wires itself to the Input events in the constructor, so the main loop only
// pumps input and calls Render.
public sealed class WordleEngine
{
    // Layout constants, all in pixels.
    public const int WindowWidth = 600;
    public const int WindowHeight = 800;

    private const int Columns = WordRepository.WordLength;       // 5
    private const int Rows = GameStatistics.WinDistributionSize; // 6

    private const int TileSize = 62;
    private const int TileGap = 8;
    private const int BoardLeft = (WindowWidth - (Columns * TileSize + (Columns - 1) * TileGap)) / 2;
    private const int BoardTop = 86;
    private const int CellStride = TileSize + TileGap;

    private const int TitleY = 34;
    private const int MessageY = 524;
    private const int KeyboardTop = 548;
    private const int KeyWidth = 46;
    private const int KeyHeight = 56;
    private const int KeyGap = 6;
    private const int KeyboardRowStride = KeyHeight + KeyGap;
    private const int NewGameY = 752;
    private const int StatsY = 776;

    private static readonly string[] KeyboardRows =
    {
        "QWERTYUIOP",
        "ASDFGHJKL",
        "ZXCVBNM",
    };

    private readonly GameRenderer _renderer;
    private readonly WordRepository _words;
    private readonly GameStatistics _statistics;
    private readonly Random _random = new();

    private readonly List<LetterTile[]> _guesses = new(); // committed, scored rows
    private readonly List<char> _buffer = new();          // row being typed

    private string _target = string.Empty;
    private string _message = string.Empty;
    private GameStatus _status = GameStatus.Playing;

    private int _fontTexture;

    public WordleEngine(GameRenderer renderer, Input input, WordRepository words, GameStatistics statistics)
    {
        _renderer = renderer;
        _words = words;
        _statistics = statistics;

        input.LetterTyped += HandleLetter;
        input.SubmitPressed += HandleSubmit;
        input.DeletePressed += HandleDelete;
    }

    public void Initialize()
    {
        _fontTexture = _renderer.LoadTexture(Path.Combine("Assets", "font.png"), out _, out _);
        StartNewGame();
    }

    private void StartNewGame()
    {
        _target = _words.PickRandomAnswer(_random);
        _guesses.Clear();
        _buffer.Clear();
        _message = string.Empty;
        _status = GameStatus.Playing;
    }

    private void HandleLetter(char letter)
    {
        if (_status != GameStatus.Playing || _buffer.Count >= Columns)
            return;

        _buffer.Add(char.ToUpperInvariant(letter));
        _message = string.Empty;
    }

    private void HandleDelete()
    {
        if (_status != GameStatus.Playing)
            return;

        if (_buffer.Count > 0)
            _buffer.RemoveAt(_buffer.Count - 1);

        _message = string.Empty;
    }

    private void HandleSubmit()
    {
        // Once a round is over, Enter just starts the next one.
        if (_status != GameStatus.Playing)
        {
            StartNewGame();
            return;
        }

        if (_buffer.Count < Columns)
        {
            _message = "NOT ENOUGH LETTERS";
            return;
        }

        string guess = new string(_buffer.ToArray());
        if (!_words.IsValidWord(guess))
        {
            _message = "NOT IN WORD LIST";
            return;
        }

        LetterTile[] scored = Score(guess);
        _guesses.Add(scored);
        _buffer.Clear();
        _message = string.Empty;

        if (scored.All(tile => tile.State == LetterState.Correct))
        {
            _status = GameStatus.Won;
            _statistics.RecordWin(_guesses.Count);
            _message = "YOU WIN";
        }
        else if (_guesses.Count >= Rows)
        {
            _status = GameStatus.Lost;
            _statistics.RecordLoss();
            _message = _target;
        }
    }

    // Standard two-pass scoring, which is what makes duplicate letters behave:
    // pass 1 takes the exact (green) matches and uses up those target letters,
    // pass 2 marks the rest yellow only while a spare copy is left, else grey.
    private LetterTile[] Score(string guess)
    {
        var result = new LetterTile[Columns];

        var remaining = new Dictionary<char, int>();
        foreach (char c in _target)
            remaining[c] = remaining.GetValueOrDefault(c) + 1;

        for (int i = 0; i < Columns; i++)
        {
            char g = guess[i];
            if (g == _target[i])
            {
                result[i] = new LetterTile(g, LetterState.Correct);
                remaining[g]--;
            }
        }

        for (int i = 0; i < Columns; i++)
        {
            if (result[i].State == LetterState.Correct)
                continue;

            char g = guess[i];
            if (remaining.GetValueOrDefault(g) > 0)
            {
                result[i] = new LetterTile(g, LetterState.Present);
                remaining[g]--;
            }
            else
            {
                result[i] = new LetterTile(g, LetterState.Absent);
            }
        }

        return result;
    }

    // For each letter, the best state it reached across all guesses. Flatten the
    // guesses, group by letter, take the max state.
    private Dictionary<char, LetterState> BuildKeyboardStates()
    {
        return _guesses
            .SelectMany(row => row)
            .GroupBy(tile => tile.Letter)
            .ToDictionary(group => group.Key, group => (LetterState)group.Max(tile => (int)tile.State));
    }

    public void Render()
    {
        _renderer.Clear(Palette.Background);

        DrawTextCentered("WORDLE", WindowWidth / 2, TitleY, 40, Palette.TextDim);
        DrawBoard();
        DrawKeyboard();

        if (_message.Length > 0)
        {
            Rgb messageColour = _status switch
            {
                GameStatus.Won => Palette.Correct,
                GameStatus.Lost => Palette.Present,
                _ => Palette.TextDim,
            };
            DrawTextCentered(_message, WindowWidth / 2, MessageY, 24, messageColour);
        }

        if (_status != GameStatus.Playing)
        {
            DrawTextCentered("ENTER FOR NEW GAME", WindowWidth / 2, NewGameY, 18, Palette.TextDim);
            DrawStats();
        }

        _renderer.Present();
    }

    private void DrawBoard()
    {
        for (int row = 0; row < Rows; row++)
        {
            for (int col = 0; col < Columns; col++)
            {
                int x = BoardLeft + col * CellStride;
                int y = BoardTop + row * CellStride;

                char letter;
                LetterState state;

                if (row < _guesses.Count)
                {
                    LetterTile tile = _guesses[row][col];
                    letter = tile.Letter;
                    state = tile.State;
                }
                else if (row == _guesses.Count && _status == GameStatus.Playing && col < _buffer.Count)
                {
                    letter = _buffer[col];
                    state = LetterState.Empty;
                }
                else
                {
                    letter = '\0';
                    state = LetterState.Empty;
                }

                DrawTile(x, y, letter, state);
            }
        }
    }

    private void DrawTile(int x, int y, char letter, LetterState state)
    {
        Rgb fill = state switch
        {
            LetterState.Correct => Palette.Correct,
            LetterState.Present => Palette.Present,
            LetterState.Absent => Palette.Absent,
            _ => Palette.Background,
        };

        _renderer.FillRect(x, y, TileSize, TileSize, fill);

        if (state == LetterState.Empty)
        {
            Rgb outline = letter == '\0' ? Palette.EmptyOutline : Palette.TypingOutline;
            _renderer.DrawOutline(x, y, TileSize, TileSize, outline);
        }

        if (letter != '\0')
        {
            Rgb textColour = state == LetterState.Empty ? Palette.TextDim : Palette.TextBright;
            DrawGlyphCentered(letter, x + TileSize / 2, y + TileSize / 2, 38, textColour);
        }
    }

    private void DrawKeyboard()
    {
        Dictionary<char, LetterState> states = BuildKeyboardStates();

        for (int row = 0; row < KeyboardRows.Length; row++)
        {
            string keys = KeyboardRows[row];
            int rowWidth = keys.Length * KeyWidth + (keys.Length - 1) * KeyGap;
            int left = (WindowWidth - rowWidth) / 2;
            int y = KeyboardTop + row * KeyboardRowStride;

            for (int i = 0; i < keys.Length; i++)
            {
                char key = keys[i];
                int x = left + i * (KeyWidth + KeyGap);
                LetterState state = states.GetValueOrDefault(key, LetterState.Empty);

                Rgb keyFill = state switch
                {
                    LetterState.Correct => Palette.Correct,
                    LetterState.Present => Palette.Present,
                    LetterState.Absent => Palette.KeyAbsent,
                    _ => Palette.KeyIdle,
                };
                Rgb keyText = state == LetterState.Absent ? Palette.KeyAbsentText : Palette.TextDim;

                _renderer.FillRect(x, y, KeyWidth, KeyHeight, keyFill);
                DrawGlyphCentered(key, x + KeyWidth / 2, y + KeyHeight / 2, 24, keyText);
            }
        }
    }

    private void DrawStats()
    {
        string line = $"PLAYED {_statistics.GamesPlayed} WON {_statistics.GamesWon} STREAK {_statistics.CurrentStreak}";
        DrawTextCentered(line, WindowWidth / 2, StatsY, 18, Palette.TextDim);
    }

    private void DrawTextCentered(string text, int centerX, int centerY, int size, Rgb colour)
    {
        double advance = size * 0.62;
        double startX = centerX - text.Length * advance / 2.0;

        for (int i = 0; i < text.Length; i++)
        {
            if (text[i] == ' ')
                continue;

            int glyphCenterX = (int)(startX + advance * i + advance / 2.0);
            DrawGlyphCentered(text[i], glyphCenterX, centerY, size, colour);
        }
    }

    private void DrawGlyphCentered(char c, int centerX, int centerY, int size, Rgb colour)
    {
        int column = GlyphAtlas.ColumnOf(c);
        if (column < 0)
            return;

        int half = size / 2;
        _renderer.DrawTexture(
            _fontTexture,
            column * GlyphAtlas.Cell, 0, GlyphAtlas.Cell, GlyphAtlas.Cell,
            centerX - half, centerY - half, size, size,
            colour);
    }
}
