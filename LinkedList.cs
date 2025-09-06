namespace MP_KT12_2025;

public class LinkedListNode<T> where T : notnull
{
    public T Value { get; set; }
    public LinkedListNode<T>? Next { get; set; }
    public LinkedListNode<T>? Prev { get; set; }

    public LinkedListNode(T value)
    {
        Value = value;
    }
}

public class LinkedList<T> : IList<T> where T : notnull
{
    public LinkedListNode<T>? First { get; private set; }
    public LinkedListNode<T>? Last { get; private set; }

    public int Count { get; private set; }

    public void Add(T item)
    {
        var newNode = new LinkedListNode<T>(item);
        if (Last != null)
        {
            newNode.Prev = Last;
            Last.Next = newNode;
        }
        else
        {
            First = newNode;
        }

        Last = newNode;
        Count += 1;
    }

    public void Remove(T item)
    {
        var node = FindNode(item);
        if (node == null)
        {
            return;
        }

        if (node.Prev != null)
        {
            node.Prev.Next = node.Next;
        }
        else
        {
            First = node.Next;
        }

        if (node.Next != null)
        {
            node.Next.Prev = node.Prev;
        }
        else
        {
            Last = node.Prev;
        }

        Count -= 1;
    }

    public T Get(int index)
    {
        var node = FindNodeByIndex(index);

        return node.Value;
    }

    public void Set(int index, T item)
    {
        var node = FindNodeByIndex(index);

        node.Value = item;
    }

    private LinkedListNode<T>? FindNode(T item)
    {
        var node = First;
        while (node != null)
        {
            if (node.Value.Equals(item))
            {
                return node;
            }

            node = node.Next;
        }

        return null;
    }

    private LinkedListNode<T> FindNodeByIndex(int index)
    {
        if (index < 0 || index >= Count)
        {
            throw new IndexOutOfRangeException();
        }

        var currentIndex = 0;

        var node = First!;

        while (currentIndex != index)
        {
            node = node!.Next;
            currentIndex += 1;
        }

        return node!;
    }
}
