// Q3: Multiple type parameters, Pair<TKey, TValue>
//
// A class can have more than one type parameter, separated by commas.

namespace Assignment.Q03;

public class Pair<TKey, TValue>
{
    public TKey Key { get; }
    public TValue Value { get; }

    public Pair(TKey key, TValue value)
    {
        Key = key;
        Value = value;
    }
}

public static class Demo
{
    public static void Run()
    {
        Console.WriteLine("--- Q3 ---");
        var p = new Pair<string, int>("Ali", 22);
        Console.WriteLine($"{p.Key}: {p.Value}");
    }
}
