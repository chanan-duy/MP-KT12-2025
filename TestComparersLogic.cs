namespace MP_KT12_2025;

public static partial class MainLogic
{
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

    private static void TestSortComparer<T>(T[] array, IComparer<T> comparer)
    {
        Console.WriteLine("before sort:");
        PrettyPrintList(array);

        Array.Sort(array, comparer.Compare);

        Console.WriteLine("after sort:");
        PrettyPrintList(array);
    }

    private static void TestComparers()
    {
        TestStringComparer();
        PrintNewLine();
        TestBookComparer();
        PrintNewLine();
        TestSortComparer(["1", "1234", "12", "1", "123", "1234567", "12345", "123456"], new StringComparer());
    }
}
