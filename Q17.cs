// Q17: Covariance vs contravariance
//
// Covariance:     out, T is output, X<Derived> -> X<Base>   (IEnumerable<T>, Func<T>)
// Contravariance: in,  T is input,  X<Base> -> X<Derived>   (IComparer<T>, Action<T>)
// Both work only on generic interfaces and delegates.

namespace Assignment.Q17;



public static class Demo
{
    public static void Run()
    {
        Console.WriteLine("--- Q17 ---");
        IEnumerable<object> items = new List<string> { "covariant" };
        Action<object> print = o => Console.WriteLine(o);
        Action<string> printText = print;
        foreach (var item in items) Console.WriteLine(item);
        printText("contravariant");
    }
}
