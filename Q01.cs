// Q1: What is a generic class? Why use generics?
//
// A generic class is a class with a type parameter like T.
// We choose the real type when we use it.
// Why: type safety, code reuse, no casting, and no boxing for value types.

namespace Assignment.Q01;

public class Box<T>
{
    public T Value { get; set; }
    public Box(T value) => Value = value;
}

public static class Demo
{
    public static void Run()
    {
        Console.WriteLine("--- Q1 ---");
        var a = new Box<int>(5);
        var b = new Box<string>("five");
        Console.WriteLine($"{a.Value}, {b.Value}");
    }
}
