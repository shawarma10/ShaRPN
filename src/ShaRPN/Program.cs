var stack = new CalcStack();
Flags flags;
try
{
    flags = new Flags(args);
}
catch (FlagParseException e)
{
    Console.WriteLine($"Error while parsing flags: {e.Message}");
    Environment.ExitCode = 1;
    return;
}

stack.Prefix = flags.Prefix;
if (flags.Expression is string expr)
{
    try
    {
        stack.InterpretLine(expr);
        if (stack.Count() > 0) stack.Print();
    }
    catch (StackUnderflowException)
    {
        Console.WriteLine("Stack underflowed");
        Environment.ExitCode = 1;
    }
    catch (Exception e)
    {
        Console.WriteLine(e.Message);
        Environment.ExitCode = 1;
    }
    return;
}

while (true)
{
    Console.Write("ShaRPN> ");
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
