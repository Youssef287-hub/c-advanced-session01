// Q7: 'struct' constraint
//
// where T : struct means T must be a non-nullable value type.

namespace Assignment.Q07;

public class ValueHolder<T> where T : struct
{
    public T? Value { get; set; }
}

public static class Demo
{
    public static void Run()
    {
        Console.WriteLine("--- Q7 ---");
        var h = new ValueHolder<int>();
        Console.WriteLine(h.Value.HasValue);
        h.Value = 7;
        Console.WriteLine(h.Value);
    }
}
