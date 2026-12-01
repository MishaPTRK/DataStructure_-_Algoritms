namespace MyApp; 

public class MyStack
{
    private int[] items;
    private int count;

    public MyStack()
    {
        items = new int[4];
    }

    public int Count => count;

    public bool IsEmpty()
    {
        return count == 0;
    }

    public void Push(int item)
    {
        if (count == items.Length)
        {
            Resize();
        }
        items[count++] = item;
    }

    public int Pop()
    {
        if (IsEmpty())
        {
            throw new InvalidOperationException("Stack is empty.");
        }
        count--;                  
        int item = items[count];  
        items[count] = 0;
        return item;
    }

    public int Peek()
    {
        if (IsEmpty())
        {
            throw new InvalidOperationException("Stack is empty.");
        }
        return items[count - 1];
    }

    private void Resize()
    {
        int[] bigger = new int[items.Length * 2];
        Array.Copy(items, bigger, count);
        items = bigger;
    }
}