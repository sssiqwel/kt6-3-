using System;
enum Operation
{
    Add,
    Subtract,
    Multiply,
    Divide
}

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine(Calculate(10, 5, Operation.Add));       
        Console.WriteLine(Calculate(10, 5, Operation.Subtract));  
        Console.WriteLine(Calculate(10, 5, Operation.Multiply));  
        Console.WriteLine(Calculate(10, 5, Operation.Divide));    
        Console.WriteLine(Calculate(10, 0, Operation.Divide));    
    }

    static string Calculate(double a, double b, Operation operation)
    {
        switch (operation)
        {
            case Operation.Add:
                return (a + b).ToString();

            case Operation.Subtract:
                return (a - b).ToString();

            case Operation.Multiply:
                return (a * b).ToString();

            case Operation.Divide:
                if (b == 0)
                {
                    return "Ошибка: Деление на ноль невозможно";
                }
                return (a / b).ToString();

            default:
                return "Неизвестная операция";
        }
    }
}
