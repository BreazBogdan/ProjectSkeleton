namespace TheAdventure.Models;

// One scored cell of a submitted guess: the letter and the colour it earned.
// A small immutable value, so a readonly record struct fits.
public readonly record struct LetterTile(char Letter, LetterState State);
