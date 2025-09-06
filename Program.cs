namespace MP_KT12_2025;

public static class MainLogic
{
    private static void PrintNewLine()
    {
        Console.Write(Environment.NewLine);
    }

    private static void TestArrayList()
    {
        var arrayList = new ArrayList<int>();

        arrayList.Add(123);
        arrayList.Add(323);
        arrayList.Add(565364);
        arrayList.Remove(565364);
        arrayList.Set(1, 1111);
        arrayList.Add(567);
        arrayList.Remove(123);
        Console.WriteLine(arrayList.Count);
        Console.WriteLine("arraylist content:");
        for (var i = 0; i < arrayList.Count; i++)
        {
            Console.WriteLine($"{i}. {arrayList.Get(i)}");
        }
    }

    private static void TestLinkedList()
    {
        Console.WriteLine("testing linked list strings");
        var list = new LinkedList<string>();
        list.Add("a");
        list.Add("b");
        list.Add("c");

        Console.WriteLine(list.Get(1));
        list.Set(1, "d");
        Console.WriteLine(list.Get(1));
        PrintNewLine();

        list.Remove("d");
        Console.WriteLine(list.First?.Value);
        Console.WriteLine(list.Last?.Value);
        PrintNewLine();

        list.Remove("a");
        Console.WriteLine(list.First?.Value);
        PrintNewLine();

        list.Remove("c");
        Console.WriteLine(list.First == null);
        Console.WriteLine(list.Last == null);
    }

    private static void TestStringComparer()
    {
        var comparer = new StringComparer();
        const string s1 = "123456";
        const string s2 = "12345678";

        Console.WriteLine($"{s1} {comparer.CompareToString(s1, s2)} {s2}");
    }

    private static void TestBookComparer()
    {
        var comparer = new BookComparer();
        var book1 = new Book("b1", 123);
        var book2 = new Book("b2", 312);

        Console.WriteLine($"{book1} {comparer.CompareToString(book1, book2)} {book2}");
    }

    private static void TestComparers()
    {
        TestStringComparer();
        PrintNewLine();
        TestBookComparer();
    }

    public static void RunLogic()
    {
        TestArrayList();
        PrintNewLine();
        TestLinkedList();
        PrintNewLine();
        TestComparers();
        PrintNewLine();
    }
}

public static class Program
{
    public static void Main(string[] _)
    {
        MainLogic.RunLogic();
    }
}
