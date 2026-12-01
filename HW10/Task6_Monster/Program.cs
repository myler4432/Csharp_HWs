namespace Homework10.Monsters;

internal static class Program
{
    private static void Main()
    {
        var goblin = new Monster("Гоблин", 30);
        goblin.Died += LogDeath;
        goblin.Died += GiveExperience;

        goblin.TakeDamage(15);
        goblin.TakeDamage(20);
    }

    private static void LogDeath(string name)
    {
        Console.WriteLine($"[Лог] Монстр {name} убит");
    }

    private static void GiveExperience(string name)
    {
        Console.WriteLine($"[Опыт] +50 за {name}");
    }
}
