namespace MP_KT12_2025;

public class ArrayList<T> : IList<T> where T : notnull
{
    private T[] _array;

    public int Count { get; private set; }

    private const int CapacityModifier = 2;
    private const int InitialCapacity = 2;

    public ArrayList()
    {
        _array = new T[InitialCapacity];
    }

    public void Add(T item)
    {
        CheckForResize(1);
        _array[Count] = item;
        Count += 1;
    }

    public void Remove(T item)
    {
        var index = FindIndex(item);
        if (index == -1)
        {
            return;
        }

        for (var i = index; i < Count - 1; i++)
        {
            _array[i] = _array[i + 1];
        }

        Count -= 1;
    }

    public T Get(int index)
    {
        if (index < 0 || index >= Count)
        {
            throw new IndexOutOfRangeException();
        }

        return _array[index];
    }

    public void Set(int index, T item)
    {
        if (index < 0 || index >= Count)
        {
            throw new IndexOutOfRangeException();
        }

        _array[index] = item;
    }

    public int FindIndex(T item)
    {
        for (var i = 0; i < Count; i++)
        {
            var current = _array[i];
            if (current.Equals(item))
            {
                return i;
            }
        }

        return -1;
    }

    private void CheckForResize(int addition)
    {
        if (Count + addition > _array.Length)
        {
            ResizeInternalArray();
        }
    }

    private void ResizeInternalArray()
    {
        Array.Resize(ref _array, _array.Length * CapacityModifier);
    }
}
