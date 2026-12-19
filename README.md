# ShaRPN
Reverse Polish Notation calculator written in C# as a Console App

## What is this project about?
I was a little bored and decided to play around with RPN calculators.

I saw a video online of a physical RPN calculator by HP, and I found it really cool.

But when I looked at the price I realized I wouldn't get one anytime soon.

So I just made my own approximation as software!

## Cloning & Building
```bash
git clone https://github.com/shawarma10/ShaRPN
cd ShaRPN/src/ShaRPN
dotnet publish -p:PublishAot=true
```

The path to the built executable will be printed by `dotnet` and depends on your OS.

You can also simply run it right now like this:
```bash
dotnet run
```

## Usage
This is not an ordinary calculator, it uses RPN notation, although it can also use prefix notation through the `prefix` command.

So an infix expression such as `10 + 20 * 3` would be written as `10 20 3 * +` in RPN or `+ 10 * 20 3` in prefix notation.

## Command-Line Flags
You can also evaluate a single expression directly by passing it as an argument with `-e` / `--expression` and exit afterwards:

```bash
dotnet run -- -e "10 20 3 * +"
```

Use `-p` / `--prefix` to evaluate the expression in prefix notation instead of RPN:

```bash
dotnet run -- -p -e "+ 10 * 20 3"
```

| Flag | Description |
| --- | --- |
| `-e`, `--expression <expression>` | Evaluate the given expression and exit |
| `-p`, `--prefix` | Use prefix notation instead of RPN |

Quote the expression so the shell passes it as a single argument. If no `-e` flag is given, ShaRPN starts in interactive mode. Flags can be given in any order.

## Operators
Here's a full list of operators. `x` and `y` are operands taken from the stack.

### Arithmetic
- `+ x y` — addition
- `- x y` — subtraction (`x - y`)
- `* x y` — multiplication
- `/ x y` — division (`x / y`)
- `^ x y` — exponentiation (`x` raised to `y`)
- `% x y` — modulo
- `max x y` — larger of `x` and `y`
- `min x y` — smaller of `x` and `y`

### Mathematical functions
- `abs x` — absolute value
- `sqrt x` — square root
- `square x` — square (`x * x`)
- `log x` — natural logarithm
- `log10 x` — base-10 logarithm
- `exp x` — `e` raised to `x`
- `floor x` — round down
- `ceiling x` — round up
- `round x` — round to the nearest integer
- `truncate x` — drop the fractional part
- `sin x` — sine
- `asin x` — arcsine
- `cos x` — cosine
- `acos x` — arccosine
- `tan x` — tangent
- `atan x` — arctangent
- `random x y` — random integer in the range `[x, y)`

### Constants
- `pi` — pushes π
- `e` — pushes Euler's number
- `epsilon` — pushes `double.Epsilon`

### Stack and mode commands
- `print` — prints the top of the stack
- `show` — prints the entire stack
- `clear` — clears the stack
- `prefix` — switches to prefix notation
- `postfix` — switches to postfix (RPN) notation
- `rpn` — switches to postfix (RPN) notation

Any token that isn't a command is parsed as a number and pushed onto the stack.
