// Q4: Generic method, Swap<T>
//
// A generic method has its own type parameter.
// The compiler can usually guess T from the arguments.

namespace Assignment.Q04;

public static class Helper
{
    public static void Swap<T>(ref T a, ref T b)
    {
        T temp = a;
        a = b;
        b = temp;
    }
}

public static class Demo
{
    public static void Run()
    {
        Console.WriteLine("--- Q4 ---");
        int x = 1, y = 2;
        Helper.Swap(ref x, ref y);
        Console.WriteLine($"x = {x}, y = {y}");
    }
}
