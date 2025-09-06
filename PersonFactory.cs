namespace MP_KT12_2025;

public class PersonFactory : IFactory<Person>
{
    public Person Create()
    {
        Console.WriteLine("Введите имя:");

        var name = Console.ReadLine()!;

        var person = new Person(Guid.CreateVersion7(), name);
        return person;
    }
}
