namespace MP_KT12_2025;

public static partial class MainLogic
{
    private static void PrintNewLine()
    {
        Console.Write(Environment.NewLine);
    }

    private static void PrettyPrintList<T>(IEnumerable<T> list)
    {
        foreach (var x in list)
        {
            Console.Write($"{x} ");
        }

        PrintNewLine();
    }

    public static void RunLogic()
    {
        TestArrayList();
        PrintNewLine();

        TestLinkedList();
        PrintNewLine();

        TestComparers();
        PrintNewLine();

        TestFactories();
    }
}
