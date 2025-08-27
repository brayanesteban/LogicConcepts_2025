var numberString = string.Empty;
do
{
    Console.WriteLine("Ingrese un numero entero o la palabra 'Salir' para salir: ");
    numberString = Console.ReadLine();

    if (numberString.ToLower() == "salir")
    {
        break;
    }

    int NumberInt = 0;
    if (int.TryParse(numberString, out NumberInt))
    {
        if (NumberInt % 2 == 0)
        {
            Console.WriteLine($"El numero {NumberInt} es par");
        }
        else
        {
            Console.WriteLine($"El numero {NumberInt} es impar");
        }
    }
    else
    {
        Console.WriteLine($"Lo que ingresaste: {numberString}, no es un numero entero.");
    }

} while (numberString.ToLower() != "salir");

Console.WriteLine("Game over");