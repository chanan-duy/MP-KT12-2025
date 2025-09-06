namespace MP_KT12_2025;

public interface IList<T>
{
    public int Count { get; }
    public void Add(T item);
    public void Remove(T item);
    public T Get(int index);
    public void Set(int index, T item);
}
