namespace Yield;

internal class Program
{
    static void Main(string[] args)
    {
        var numbers = GetNumbers();

        foreach (var item in numbers)
        {
            Console.WriteLine(item);
        }
    }

    public static IEnumerable<int> GetNumbers()
    {
        return new List<int>() { 1, 2, 3, 4, 5, 6, 7, 8, 9 };
    }
}
