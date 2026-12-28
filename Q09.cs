// Q9: 'new()' constraint
//
// where T : new() means T has a public parameterless constructor.

namespace Assignment.Q09;

public class Student
{
    public string Name { get; set; } = "Unknown";
}

public class Factory<T> where T : new()
{
    public T Create() => new T();
}

public static class Demo
{
    public static void Run()
    {
        Console.WriteLine("--- Q9 ---");
        Console.WriteLine(new Factory<Student>().Create().Name);
    }
}
