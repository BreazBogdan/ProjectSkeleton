namespace TheAdventure.Models;

// State of a single letter after a guess is scored. The numeric order matters:
// when colouring a keyboard key we keep the highest state a letter ever reached
// (Correct > Present > Absent). See WordleEngine.BuildKeyboardStates.
public enum LetterState
{
    Empty = 0,
    Absent = 1,
    Present = 2,
    Correct = 3,
}
