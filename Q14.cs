// Q14: SafeList<T>
//
// Returns default instead of throwing when the index is wrong.

namespace Assignment.Q14;

public class SafeList<T>
{
    private readonly List<T> items = new();

    public void Add(T item) => items.Add(item);

    public T? Get(int index) =>
        index >= 0 && index < items.Count ? items[index] : default;
}

public static class Demo
{
    public static void Run()
    {
        Console.WriteLine("--- Q14 ---");
        var list = new SafeList<int>();
        list.Add(5);
        Console.WriteLine(list.Get(0));
        Console.WriteLine(list.Get(10));
    }
}
