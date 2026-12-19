using System.Text;

public class Stack<T>
{
    private List<T> Values { get; set; } = [];
    public bool Prefix { get; set; } = false;

    public void Push(T value) => Values.Add(value);
    public T Pop()
    {
        if (Values.Count == 0)
            throw new StackUnderflowException("Stack is empty");

        var value = Values.Last();
        Values.RemoveAt(Values.Count - 1);
        return value;
    }

    public T Peek()
    {
        if (Values.Count == 0)
            throw new StackUnderflowException("Stack is empty");

        return Values.Last();
    }
    public int Count() => Values.Count;
    public void Clear() => Values.Clear();
    public bool IsEmpty() => Values.Count == 0;
    public override string ToString()
    {
        var builder = new StringBuilder("[");
        var count = 0;

        foreach (var value in Values)
        {
            if (count != Values.Count - 1)
                builder.Append($"{value}, ");
            else
                builder.Append($"{value}");

            count++;
        }

        return builder.ToString() + "]";
    }
}
