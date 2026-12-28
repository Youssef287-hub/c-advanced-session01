// Q15: Covariance and 'out'
//
// Covariance: use a more derived type where a base type is expected.
// out means T is only returned. Works with reference types only.

namespace Assignment.Q15;

public interface IProducer<out T>
{
    T Produce();
}

public class StringProducer : IProducer<string>
{
    public string Produce() => "Hello";
}

public static class Demo
{
    public static void Run()
    {
        Console.WriteLine("--- Q15 ---");
        IProducer<object> producer = new StringProducer();
        Console.WriteLine(producer.Produce());
    }
}
