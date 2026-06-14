using Silk.NET.SDL;
using TheAdventure.Exceptions;
using TheAdventure.Models;
using TheAdventure.Services;

namespace TheAdventure;

public static class Program
{
    public static async Task Main()
    {
        // Load the things that touch the disk first, while there's no SDL
        // object around yet, so awaiting here is safe.
        var wordRepository = new WordRepository();
        try
        {
            await wordRepository.LoadAsync(Path.Combine("Assets", "words.txt"));
        }
        catch (WordListException ex)
        {
            Console.Error.WriteLine($"Cannot start Wordle: {ex.Message}");
            return;
        }

        var statisticsStore = new StatisticsStore();
        GameStatistics statistics = await statisticsStore.LoadAsync();

        var sdl = new Sdl(new SdlContext());
        if (sdl.Init(Sdl.InitVideo | Sdl.InitEvents) < 0)
        {
            Console.Error.WriteLine("Failed to initialize SDL.");
            return;
        }

        var window = new GameWindow(sdl, "Wordle", WordleEngine.WindowWidth, WordleEngine.WindowHeight);
        var renderer = new GameRenderer(sdl, window);
        var input = new Input(sdl);
        var engine = new WordleEngine(renderer, input, wordRepository, statistics);
        engine.Initialize();

        try
        {
            bool quit = false;
            while (!quit)
            {
                quit = input.ProcessInput();
                engine.Render();
                System.Threading.Thread.Sleep(16); // ~60 fps
            }
        }
        finally
        {
            renderer.Dispose();
            window.Dispose();
            sdl.Quit();
        }

        await statisticsStore.SaveAsync(statistics);
    }
}
