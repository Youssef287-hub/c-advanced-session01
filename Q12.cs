// Q12: Multiple constraints
//
// Separate them with commas. Order: class/struct/base class, then interfaces, then new().
// Each type parameter has its own where.

namespace Assignment.Q12;

public class BaseEntity
{
    public int Id { get; set; } = 1;
}

public interface IValidatable
{
    bool IsValid();
}

public class User : BaseEntity, IValidatable
{
    public bool IsValid() => Id > 0;
}

public class Service<TEntity, TKey>
    where TEntity : BaseEntity, IValidatable, new()
    where TKey : struct
{
    public TEntity Create() => new TEntity();
}

public static class Demo
{
    public static void Run()
    {
        Console.WriteLine("--- Q12 ---");
        var service = new Service<User, int>();
        Console.WriteLine(service.Create().IsValid());
    }
}
