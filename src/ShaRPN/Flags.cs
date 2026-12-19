public class Flags
{
    public bool Prefix { get; init; } = false;
    public string? Expression { get; init; } = null;

    public Flags(string[] args)
    {
        for (var i = 0; i < args.Length; i++)
        {
            var arg = args[i];
            switch (arg)
            {
                case "-p":
                case "--prefix":
                    Prefix = true;
                    break;

                case "-e":
                case "--expression":
                    if (i + 1 >= args.Length)
                        throw new FlagParseException($"Expected value after {arg}");

                    Expression = args[++i];
                    break;

                default:
                    throw new FlagParseException($"Unknown flag: {arg}");
            }
        }
    }
}
