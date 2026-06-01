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

        foreach (var item in GetNumbers())
        {
            Console.WriteLine(item);
        }
    }

    private static IEnumerable<int> GetNumbers()
    {
         return new List<int>() { 1, 2, 3, 4, 5, 6, 7, 8, 9 };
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
}
