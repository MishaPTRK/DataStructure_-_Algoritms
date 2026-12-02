namespace MyApp;

public class Node
{
    public int Value { get; set; }
    public Node Next { get; set; }

    public Node(int value)
    {
        Value = value;
        Next = null;
    }
}


public class LinkedList
{
    private Node head;
    private Node tail;
    private int count;

    public int Count => count;

    public void AddLast(int value)
    {
        Node newNode = new Node(value);
        if (head == null)
        {
            head = newNode;
            tail = newNode;
        }
        else
        {
            tail.Next = newNode;
            tail = newNode;
        }
        count++;
    }

    public void RemoveFirst()
    {
        if (head == null)
        {
            throw new InvalidOperationException("List is empty.");
        }
        head = head.Next;
        if (head == null)
        {
            tail = null;
        }
        count--;
    }

    public int GetFirst()
    {
        if (head == null)
        {
            throw new InvalidOperationException("List is empty.");
        }
        return head.Value;
    }
}