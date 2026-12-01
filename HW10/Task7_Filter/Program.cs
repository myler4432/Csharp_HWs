namespace Homework10.Filtering;

internal static class Program
{
    private static void Main()
    {
        var numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

        List<int> evenNumbers = Filter(numbers, number => number % 2 == 0);
        Console.WriteLine(string.Join(", ", evenNumbers));

        List<int> greaterThanFive = Filter(numbers, number => number > 5);
        Console.WriteLine(string.Join(", ", greaterThanFive));
    }

    private static List<int> Filter(List<int> numbers, Predicate<int> condition)
    {
        var result = new List<int>();
        foreach (int number in numbers)
        {
            if (condition(number))
            {
                result.Add(number);
            }
        }

        return result;
    }
}
