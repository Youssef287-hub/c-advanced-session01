// Q11: Base class constraint
//
// T must be the base class or a class derived from it.

namespace Assignment.Q11;

public class Animal
{
    public virtual string Speak() => "...";
}

public class Dog : Animal
{
    public override string Speak() => "Woof";
}

public class Shelter<T> where T : Animal
{
    public void MakeSpeak(T animal) => Console.WriteLine(animal.Speak());
}

public static class Demo
{
    public static void Run()
    {
        Console.WriteLine("--- Q11 ---");
        new Shelter<Dog>().MakeSpeak(new Dog());
    }
}
