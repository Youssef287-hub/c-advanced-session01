// Q6: Generic interface, IRepository<T>
//
// A generic interface is a contract that works with any type T.

namespace Assignment.Q06;

public interface IRepository<T>
{
    void Add(T item);
    T? Get(int index);
    IEnumerable<T> GetAll();
    bool Remove(T item);
}

public class Repository<T> : IRepository<T>
{
    private readonly List<T> items = new();

    public void Add(T item) => items.Add(item);
    public T? Get(int index) => index >= 0 && index < items.Count ? items[index] : default;
    public IEnumerable<T> GetAll() => items;
    public bool Remove(T item) => items.Remove(item);
}

public static class Demo
{
    public static void Run()
    {
        Console.WriteLine("--- Q6 ---");
        IRepository<string> repo = new Repository<string>();
        repo.Add("Sara");
        repo.Add("Omar");
        repo.Remove("Sara");
        Console.WriteLine(string.Join(", ", repo.GetAll()));
    }
}
