# AI Usage Disclosure

This file documents how AI tools were used while building this project, as
required by the assignment.

## Tools and models

- **Tool:** Claude (claude.ai chat interface)
- **Model:** Claude Opus 4.8

## How AI was used

I gave Claude the assignment brief, the course lab write-ups, and the
`dotNETUVT/ProjectSkeleton` source as context. Claude suggested a roadmap of
the files I needed to implement and produced a first draft for some of them.

Most of the files were written by me. The table below lists which ones, and
which ones are still AI-generated or were refined with AI help.

The asset files were generated programmatically, not hand-authored:

- `Assets/words.txt` — a curated list of common five-letter words.
- `Assets/font.png` — a white glyph atlas (A–Z, 0–9) rendered from the DejaVu
  Sans Bold font, used for all on-screen text.

## File-by-file status

| File | How it was written |
| --- | --- |
| `Program.cs` | Written by me |
| `GameWindow.cs` | Written by me, with AI help to fix build errors |
| `GameRenderer.cs` | AI-generated, then modified by me |
| `Input.cs` | AI-generated |
| `WordleEngine.cs` | Written by me |
| `Models/LetterState.cs` | Written by me, AI helped refine it |
| `Models/LetterTile.cs` | Written by me, AI helped refine it |
| `Models/GameStatus.cs` | Written by me, AI helped refine it |
| `Models/Rgb.cs` | Written by me |
| `Models/GameStatistics.cs` | AI-generated |
| `Services/WordRepository.cs` | Written by me |
| `Services/StatisticsStore.cs` | Written by me |
| `Services/GlyphAtlas.cs` | Written by me |
| `Exceptions/WordListException.cs` | AI-generated |
| `Exceptions/AssetLoadException.cs` | AI-generated |

Carried over **unchanged from the skeleton** (not written for this
assignment, AI or otherwise): `SdlContext.cs`, `KeyCodes.cs`,
`MouseButton.cs`, `TheAdventure.csproj`, `.gitignore`.

## AI-content limit

The assignment caps verbatim AI-written code at roughly 50% of the total. The
five files still marked AI-generated above (`Input.cs`, `GameRenderer.cs`,
`Models/GameStatistics.cs`, `Exceptions/WordListException.cs`,
`Exceptions/AssetLoadException.cs`) add up to about 262 lines out of the
~900 lines that make up the game (excluding the unchanged skeleton files),
roughly 29%. That's within the limit, and I can explain and modify any line
in the project, including those five files.
