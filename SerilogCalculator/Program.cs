using Serilog;

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .WriteTo.File("logs/calculator.log", rollingInterval: RollingInterval.Day)
    .CreateLogger();

try
{
    Log.Information("Calculator started");

    Console.Write("Enter first number: ");
    double num1 = Convert.ToDouble(Console.ReadLine());

    Console.Write("Enter operator (+, -, *, /): ");
    string op = Console.ReadLine();

    Console.Write("Enter second number: ");
    double num2 = Convert.ToDouble(Console.ReadLine());

    double result = op switch
    {
        "+" => num1 + num2,
        "-" => num1 - num2,
        "*" => num1 * num2,
        "/" => num2 != 0 ? num1 / num2 : throw new DivideByZeroException(),
        _ => throw new InvalidOperationException("Invalid operator")
    };

    Console.WriteLine($"Result: {result}");
    Log.Information("Operation: {Num1} {Op} {Num2} = {Result}", num1, op, num2, result);
}
catch (Exception ex)
{
    Log.Error(ex, "An error occurred during calculation.");
    Console.WriteLine($"Error: {ex.Message}");
}
finally
{
    Log.CloseAndFlush();
}
