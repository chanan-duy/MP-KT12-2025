namespace MP_KT12_2025;

public interface IComparer<in T>
{
    public int Compare(T x, T y);
}
