// Q20: Cache<TKey, TValue> with expiration
//
// Add replaces an existing key. Expired items are removed when accessed.

namespace Assignment.Q20;

public class Cache<TKey, TValue> where TKey : notnull
{
    private readonly Dictionary<TKey, (TValue Value, DateTime ExpiresAt)> items = new();

    public void Add(TKey key, TValue value, TimeSpan lifetime)
    {
        items[key] = (value, DateTime.UtcNow + lifetime);
    }

    public bool Contains(TKey key)
    {
        if (!items.TryGetValue(key, out var item))
            return false;

        if (DateTime.UtcNow >= item.ExpiresAt)
        {
            items.Remove(key);
            return false;
        }
        return true;
    }

    public TValue Get(TKey key)
    {
        if (!Contains(key))
            throw new KeyNotFoundException("Key not found or expired");
        return items[key].Value;
    }

    public bool Remove(TKey key) => Contains(key) && items.Remove(key);
}

public static class Demo
{
    public static void Run()
    {
        Console.WriteLine("--- Q20 ---");
        var cache = new Cache<string, int>();
        cache.Add("a", 1, TimeSpan.FromSeconds(1));
        cache.Add("b", 2, TimeSpan.FromMinutes(1));
        Console.WriteLine(cache.Get("a"));
        Thread.Sleep(1500);
        Console.WriteLine(cache.Contains("a"));
        Console.WriteLine(cache.Remove("b"));
    }
}
