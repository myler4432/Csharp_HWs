namespace Homework10.Timer;

internal static class Program
{
    private static void Main()
    {
        var timer = new GameTimer(3);
        timer.TimeUp += PrintTimeUp;

        timer.Tick();
        timer.Tick();
        timer.Tick();
    }

    private static void PrintTimeUp()
    {
        Console.WriteLine("Время вышло!");
    }
}
