// Q19: Inheriting from a generic class
//
// The child can fix the type, or stay generic (and repeat the constraints),
// or fix the type and add a new type parameter.

namespace Assignment.Q19;

public class Base<T> where T : class
{
    public T? Value { get; set; }
}

public class StringChild : Base<string> { }

public class GenericChild<T> : Base<T> where T : class { }

public class MixedChild<TExtra> : Base<string>
{
    public TExtra? Extra { get; set; }
}

public static class Demo
{
    public static void Run()
    {
        Console.WriteLine("--- Q19 ---");
        var child = new MixedChild<int> { Value = "text", Extra = 3 };
        Console.WriteLine($"{child.Value} {child.Extra}");
    }
}
