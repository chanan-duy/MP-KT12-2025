namespace MP_KT12_2025;

public static partial class MainLogic
{
    private static void GenerateFromFactory<T>(ICollection<T> list, IFactory<T> factory, int count)
    {
        for (var i = 0; i < count; i++)
        {
            var item = factory.Create();
            list.Add(item);
        }
    }

    private static void TestIntFactory()
    {
        var list = new List<int>();
        var factory = new RandomNumberFactory();

        GenerateFromFactory(list, factory, 20);
        PrettyPrintList(list);
    }

    private static void TestPersonFactory()
    {
        var list = new List<Person>();
        var factory = new PersonFactory();

        GenerateFromFactory(list, factory, 2);
        PrettyPrintList(list);
    }

    private static void TestFactories()
    {
        TestIntFactory();
        PrintNewLine();

        TestPersonFactory();
    }
}
