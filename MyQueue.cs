namespace MyApp; 

public class MyQueue
{
    private int[] items;
    private int count;

    public MyQueue()
    {
        items = new int[10];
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
            throw new InvalidOperationException("queue is empty.");
        }                  
        int item = items[0];  
        Resort();
        return item;
    }

    public int Peek()
    {
        if (IsEmpty())
        {
            throw new InvalidOperationException("queue is empty.");
        }
        return items[0];
    }

    private void Resort()
    {
        for (int i = 0; i < count - 1; i++)
        {
            items[i] = items[i + 1];
        }
        count--;
    }

    private void Resize()
    {
        int[] bigger = new int[items.Length * 2];
        Array.Copy(items, bigger, count);
        items = bigger;
    }
}