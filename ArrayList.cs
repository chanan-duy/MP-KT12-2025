namespace MP_KT12_2025;

public class ArrayList<T> : IList<T> where T : notnull
{
    private T[] _array;
    private int _capacity;

    public int Count { get; private set; }

    private const int CapacityModifier = 2;
    private const int InitialCapacity = 2;

    public ArrayList()
    {
        _capacity = InitialCapacity;
        _array = new T[_capacity];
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
            _array[index] = _array[index + 1];
        }

        Count -= 1;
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
        if (Count + addition > _capacity)
        {
            ResizeInternalArray();
        }
    }

    private void ResizeInternalArray()
    {
        _capacity *= CapacityModifier;
        Array.Resize(ref _array, _capacity);
    }
}
