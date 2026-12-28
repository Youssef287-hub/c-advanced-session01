// Q16: Contravariance and 'in'
//
// Contravariance: use a base type where a more derived type is expected.
// in means T is only taken as input.

namespace Assignment.Q16;

public interface IConsumer<in T>
{
    void Consume(T item);
}

public class ObjectPrinter : IConsumer<object>
{
    public void Consume(object item) => Console.WriteLine(item);
}

public static class Demo
{
    public static void Run()
    {
        Console.WriteLine("--- Q16 ---");
        IConsumer<string> consumer = new ObjectPrinter();
        consumer.Consume("Hi");
    }
}
