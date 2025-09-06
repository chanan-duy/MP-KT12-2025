namespace MP_KT12_2025;

public class BookComparer : IComparer<Book>
{
    public int Compare(Book x, Book y)
    {
        return x.Price.CompareTo(y.Price);
    }

    public string CompareToString(Book x, Book y)
    {
        return Compare(x, y) switch
        {
            0 => "==",
            < 0 => "<",
            > 0 => ">",
        };
    }
}
