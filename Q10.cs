// Q10: Interface constraint
//
// T must implement the interface, so we can call its members.

namespace Assignment.Q10;

public interface IPrintable
{
    void Print();
}

public class Invoice : IPrintable
{
    public void Print() => Console.WriteLine("Invoice");
}

public class Printer<T> where T : IPrintable
{
    public void Print(T item) => item.Print();
}

public static class Demo
{
    public static void Run()
    {
        Console.WriteLine("--- Q10 ---");
        new Printer<Invoice>().Print(new Invoice());
    }
}
