var stack = new CalcStack();
while (true)
{
    Console.Write("SharpRPN> ");
    var line = Console.ReadLine();
    if (line == "exit" || line is null) break;
    if (string.IsNullOrWhiteSpace(line)) continue;

    try
    {
        stack.InterpretLine(line);
        if (stack.Count() > 0) stack.Print();
    }
    catch (StackUnderflowException)
    {
        Console.WriteLine("Stack underflowed");
    }
    catch (Exception e)
    {
        Console.WriteLine(e.Message);
    }
}
