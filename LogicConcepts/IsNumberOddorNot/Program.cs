
using Shared;

var response = string.Empty;

do
{
    try
    {
        var number = ConsoleExtensions.GetInt("ingrese numero entero: ");

        if (number % 2 == 0)
        {
            Console.WriteLine($"El numero {number} es par");
        }
        else
        {
            Console.WriteLine($"El numero {number} es impar");
        }
        
    }
    catch (Exception ex)
    {
        Console.WriteLine(ex.Message);
    }

    Console.Write("desea continuar? (S/N): ");

    response = Console.ReadLine()!.ToUpper();

} while (response == "S");

