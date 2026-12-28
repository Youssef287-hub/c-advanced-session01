// Q13: 'default' keyword in generics
//
// default gives the default value of T:
// null for reference types, 0 for numbers, false for bool,
// and a struct with all fields set to their defaults.

namespace Assignment.Q13;

public static class Helper
{
    public static T? GetDefault<T>() => default;
}

public static class Demo
{
    public static void Run()
    {
        Console.WriteLine("--- Q13 ---");
        Console.WriteLine(Helper.GetDefault<int>());
        Console.WriteLine(Helper.GetDefault<bool>());
        Console.WriteLine(Helper.GetDefault<string>() is null);
    }
}
