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

    public static void RunLogic()
    {
        TestArrayList();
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
