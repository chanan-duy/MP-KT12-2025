namespace MP_KT12_2025;

public class StringComparer : IComparer<string>
{
    public int Compare(string x, string y)
    {
        return x.Length.CompareTo(y.Length);
    }

    public string CompareToString(string x, string y)
    {
        return Compare(x, y) switch
        {
            0 => "==",
            < 0 => "<",
            > 0 => ">",
        };
    }
}
