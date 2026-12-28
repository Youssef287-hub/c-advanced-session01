// Q18: Static members in generic types
//
// Each closed type has its own copy of the static members.

namespace Assignment.Q18;

public class Counter<T>
{
    public static int Count;
}

public static class Demo
{
    public static void Run()
    {
        Console.WriteLine("--- Q18 ---");
        Counter<int>.Count++;
        Counter<int>.Count++;
        Counter<string>.Count++;
        Console.WriteLine($"{Counter<int>.Count}, {Counter<string>.Count}");
    }
}
