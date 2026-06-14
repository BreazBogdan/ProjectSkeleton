# Wordle (SDL / Silk.NET)

A playable Wordle clone built in C# on top of the `dotNETUVT/ProjectSkeleton`
starter repository. Guess the hidden five-letter word in six tries; each
submitted guess colours its letters green (right letter, right spot), yellow
(right letter, wrong spot) or grey (not in the word), and an on-screen keyboard
tracks what you have learned. Win/loss statistics (games played, wins, and the
current streak) are saved to disk and shown after each round.

## How to build and run

Requires the **.NET 10 SDK**. From a clean clone:

```
dotnet run
```
That restores the NuGet packages (Silk.NET SDL bindings + SixLabors.ImageSharp),
copies the assets, builds, and launches the game window.

### Controls

- **A–Z** — type a letter
- **Enter** — submit the current guess (and, after a round ends, start a new game)
- **Backspace** — delete the last letter
- **Escape** or closing the window — quit

## Required elements

- **Game loop** — `Program.Main` pumps input and renders every frame.
- **Own input handling** — `Input.cs` reads SDL key events directly (no engine).
- **Win/lose condition** — guess the word to win; run out of six rows to lose.
- **State beyond a single variable** — the board (`List<LetterTile[]>`), the
  current typing buffer, the target word, the keyboard state, and the statistics.
- **Score / save-load** — `GameStatistics` is serialised to JSON under the
  per-user local application-data folder and reloaded on the next run.

## Language / framework features demonstrated

1. **Generics** — `List<T>`, `Dictionary<char, LetterState>`, `HashSet<string>`.
2. **LINQ** — guess validation, win detection, and keyboard-state aggregation
   (`SelectMany` / `GroupBy` / `ToDictionary`).
3. **Pattern matching** — relational patterns on scancodes and `switch`
   expressions selecting tile/key colours and message colours.
4. **async / await** — the word list and statistics are loaded asynchronously at
   startup, and statistics are saved asynchronously on exit.
5. **IDisposable** — `GameWindow` and `GameRenderer` own native SDL resources and
   release them deterministically (with finalizer fallbacks).
6. **Custom exceptions** — `WordListException` and `AssetLoadException` for
   missing or unreadable game data.


## Screenshot

![alt text](image.png)
![alt text](image-1.png)

## Suggested PR title

```
[<your-username>] Wordle
```