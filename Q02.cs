// Q2: Container<T> with Add and Get
//
// Items are stored in a list. Get checks the index first.

namespace Assignment.Q02;

public class Container<T>
{
    private readonly List<T> items = new();

    public void Add(T item) => items.Add(item);

    public T Get(int index)
    {
        if (index < 0 || index >= items.Count)
            throw new ArgumentOutOfRangeException(nameof(index));
        return items[index];
    }
}

public static class Demo
{
    public static void Run()
    {
        Console.WriteLine("--- Q2 ---");
        var c = new Container<int>();
        c.Add(10);
        Console.WriteLine(c.Get(0));
    }
}
