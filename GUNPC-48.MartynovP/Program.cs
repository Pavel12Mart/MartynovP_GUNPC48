// See https://aka.ms/new-console-template for more information

Console.WriteLine("Enter a number");//first commit
if (int.TryParse(Console.ReadLine(), out int a))
{
    Console.WriteLine("Enter a second number");
    if (int.TryParse(Console.ReadLine(), out int b))
    {
        Console.WriteLine("Choose & | or ^");
        string op = Console.ReadLine();

        int result;

        switch (op)
        {
            case "&":
                result = a & b;
                break;
            case "|":
                result = a | b;
                break;
            case "^":
                result = a ^ b;
                break;
            default:
                Console.WriteLine("Error! Unknown operation");
                return;
        }

        Console.WriteLine($"Result (10): {result}");
        Console.WriteLine($"Result (2):  {Convert.ToString(result, 2)}");
        Console.WriteLine($"Result (16): {Convert.ToString(result, 16).ToUpper()}");
    }
    else
    {
        Console.WriteLine("Error!");
        return;
    }
}
else
{
    Console.WriteLine("Error!"); // Ваш текст
    return;
}