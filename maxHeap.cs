namespace MyApp;

public class maxHeap
{
    private int[] items;
    private int count;

    public maxHeap()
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
        HeapifyUp(count - 1);
    }

    public int Pop()
    {
        if (IsEmpty())
        {
            throw new InvalidOperationException("Heap is empty.");
        }
        int item = items[0];
        items[0] = items[count - 1];
        count--;
        HeapifyDown(0);
        return item;
    }

    public int Peek()
    {
        if (IsEmpty())
        {
            throw new InvalidOperationException("Heap is empty.");
        }
        return items[0];
    }

    public void Resize()
    {
        int[] bigger = new int[items.Length * 2];
        Array.Copy(items, bigger, count);
        items = bigger;
    }

    private void HeapifyUp(int index)
    {
        while (index > 0)
        {
            int parentIndex = (index - 1) / 2;
            if (items[index] <= items[parentIndex])
            {
                break;
            }
            Swap(index, parentIndex);
            index = parentIndex;
        }
    }

    private void HeapifyDown(int index)
    {
        while (true)
        {
            int leftChildIndex = 2 * index + 1;
            int rightChildIndex = 2 * index + 2;
            int largestIndex = index;

            if (leftChildIndex < count && items[leftChildIndex] > items[largestIndex])
            {
                largestIndex = leftChildIndex;
            }

            if (rightChildIndex < count && items[rightChildIndex] > items[largestIndex])
            {
                largestIndex = rightChildIndex;
            }

            if (largestIndex == index)
            {
                break;
            }

            Swap(index, largestIndex);
            index = largestIndex;
        }
    }

    private void Swap(int i, int j)
    {
        int temp = items[i];
        items[i] = items[j];
        items[j] = temp;
    }
}