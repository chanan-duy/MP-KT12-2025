namespace MP_KT12_2025;

public class Person
{
    public Guid Id { get; set; }
    public string Name { get; set; }

    public Person(Guid id, string name)
    {
        Id = id;
        Name = name;
    }

    public override string ToString()
    {
        return $"person - {Name} ({Id})";
    }
}
