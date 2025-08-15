namespace CoreUtilities;

public class BinarySearchTree<T> where T : IComparable<T>
{
    private Node<T>? root = null;

    public void Add(T item)
    {
        if (root == null) root = new Node<T>(item);
        else root.Add(item);
    }

    public bool Contains(T item)
    {
        return root?.Contains(item) ?? false;
    }

    public List<T> ToList() => root?.ToList() ?? [];
}

public class Node<T> where T : IComparable<T>
{
    private T value;
    private Node<T>? left = null;
    private Node<T>? right = null;

    public Node(T item)
    {
        value = item;
    }

    public T Value => value;

    public bool Contains(T item)
    {
        int compare = item.CompareTo(value);
        if (compare == 0) return true;
        if (compare < 0) return left?.Contains(item) ?? false;
        return right?.Contains(item) ?? false;
    }

    public void Add(T item)
    {
        int compare = item.CompareTo(value);
        if (compare < 0)
        {
            if (left != null)
            {
                left.Add(item);
            }
            else
            {
                left = new Node<T>(item);
            }
        }
        else if (compare > 0)
        {
            if (right != null)
            {
                right.Add(item);
            }
            else
            {
                right = new Node<T>(item);
            }
        }
        // Do not add duplicates
    }

    public List<T> ToList()
    {
        return [..(left?.ToList()) ?? [], value, ..(right?.ToList()) ?? []];
    }

    public override string ToString() => $"{value}";
}
