namespace Yield;

internal class Program
{
    static void Main(string[] args)
    {
        //var numbers = GetNumbers();
        //IEnumerator<int> enumerator = numbers.GetEnumerator();

        //while (enumerator.MoveNext())
        //{
        //    var item = enumerator.Current;
        //    Console.WriteLine(item);
        //}

        foreach (var item in GetNumYield().Take(2))
        {
            Console.WriteLine(item);
        }
    }

    private static IEnumerable<int> GetNumbers()
    {
        yield return 1;
        yield return 2;
        yield return 3;


        //return new List<int>() { 1, 2, 3, 4, 5, 6, 7, 8, 9 };
        // return new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9 };
        //return new Stack<int>();
        //return new Queue<int>();
    }

    private static IEnumerable<int> GetNumOrdinary()
    {
        var i = 0;
        var res = new List<int>();

        while (i < 10000000)
        {
            res.Add(i++);
        }

        return res;
    }

    private static IEnumerable<int> GetNumYield()
    {
        var i = 0;

        while (i < 10000000)
        {
           yield return i++;
        }

    }
}
