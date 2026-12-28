// Q8: 'class' constraint
//
// where T : class means T must be a reference type.

namespace Assignment.Q08;

public class RefHolder<T> where T : class
{
    public T? Item { get; set; }
    public bool IsEmpty => Item is null;
}

public static class Demo
{
    public static void Run()
    {
        Console.WriteLine("--- Q8 ---");
        var h = new RefHolder<string>();
        Console.WriteLine(h.IsEmpty);
    }
}
