// Q5: FindMax<T>
//
// IComparable<T> lets us compare the values.

namespace Assignment.Q05;

public static class Helper
{
    public static T FindMax<T>(params T[] items) where T : IComparable<T>
    {
        if (items.Length == 0)
            throw new ArgumentException("No items");

        T max = items[0];
        foreach (T item in items)
        {
            if (item.CompareTo(max) > 0)
                max = item;
        }
        return max;
    }
}

public static class Demo
{
    public static void Run()
    {
        Console.WriteLine("--- Q5 ---");
        Console.WriteLine(Helper.FindMax(3, 9, 4));
        Console.WriteLine(Helper.FindMax("a", "c", "b"));
    }
}
