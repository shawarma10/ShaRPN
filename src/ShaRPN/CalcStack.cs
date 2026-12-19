public class CalcStack : Stack<double>
{
    private static double Square(double x) => x * x;

    private (double Left, double Right) PopOperands()
    {
        var first = Pop();
        var second = Pop();
        return Prefix ? (first, second) : (second, first);
    }

    public void Add()
    {
        var (left, right) = PopOperands();
        Push(left + right);
    }

    public void Subtract()
    {
        var (left, right) = PopOperands();
        Push(left - right);
    }

    public void Multiply()
    {
        var (left, right) = PopOperands();
        Push(left * right);
    }

    public void Divide()
    {
        var (left, right) = PopOperands();
        Push(left / right);
    }

    public void Exponent()
    {
        var (left, right) = PopOperands();
        Push(Math.Pow(left, right));
    }

    public void Modulo()
    {
        var (left, right) = PopOperands();
        Push(left % right);
    }

    public void Print() => Console.WriteLine(Peek());
    public void Sqrt() => Push(Math.Sqrt(Pop()));
    public void Square() => Push(Square(Pop()));
    public void Sin() => Push(Math.Sin(Pop()));
    public void Cos() => Push(Math.Cos(Pop()));
    public void Tan() => Push(Math.Tan(Pop()));
    public void Asin() => Push(Math.Asin(Pop()));
    public void Acos() => Push(Math.Acos(Pop()));
    public void Atan() => Push(Math.Atan(Pop()));
    public void Log() => Push(Math.Log(Pop()));
    public void Log10() => Push(Math.Log10(Pop()));
    public void Exp() => Push(Math.Exp(Pop()));
    public void Abs() => Push(Math.Abs(Pop()));
    public void Floor() => Push(Math.Floor(Pop()));
    public void Ceiling() => Push(Math.Ceiling(Pop()));
    public void Round() => Push(Math.Round(Pop()));
    public void Truncate() => Push(Math.Truncate(Pop()));

    public void Random()
    {
        var (left, right) = PopOperands();
        Push(new Random().NextInt64((int)left, (int)right));
    }

    public void Pi() => Push(Math.PI);
    public void E() => Push(Math.E);
    public void Epsilon() => Push(double.Epsilon);

    public void Max()
    {
        var (left, right) = PopOperands();
        Push(Math.Max(left, right));
    }

    public void Min()
    {
        var (left, right) = PopOperands();
        Push(Math.Min(left, right));
    }

    public void InterpretLine(string line)
    {
        List<string> parts;
        if (Prefix) parts = [.. line.Split().Reverse()];
        else parts = [.. line.Split()];
        
        foreach (var part in parts)
        {
            Action action = part switch
            {
                "+" => Add,
                "-" => Subtract,
                "*" => Multiply,
                "/" => Divide,
                "^" => Exponent,
                "%" => Modulo,
                "abs" => Abs,
                "floor" => Floor,
                "log" => Log,
                "sqrt" => Sqrt,
                "log10" => Log10,
                "ceiling" => Ceiling,
                "round" => Round,
                "truncate" => Truncate,
                "sin" => Sin,
                "asin" => Asin,
                "cos" => Cos,
                "acos" => Acos,
                "tan" => Tan,
                "atan" => Atan,
                "random" => Random,
                "square" => Square,
                "pi" => Pi,
                "e" => E,
                "epsilon" => Epsilon,
                "max" => Max,
                "min" => Min,

                "print" => Print,
                "prefix" => () => Prefix = true,
                "postfix" => () => Prefix = false,
                "rpn" => () => Prefix = false,
                "show" => () => Console.WriteLine(this),
                "clear" => Clear,
                _ => () =>
                {
                    try
                    {
                        Push(double.Parse(part));
                    }
                    catch (FormatException)
                    {
                        throw new InvalidWordException($"{part} is not a valid word or number");
                    }
                }
            };

            action();
        }
    }
}
