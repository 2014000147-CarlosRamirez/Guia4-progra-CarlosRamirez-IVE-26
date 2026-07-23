internal class Program
{
    private static void Main(string[] args)
    {
        // Recibimos las medidas de los tres lados
        Console.Write("Ingrese la medida del lado 1: ");
        double lado1 = double.Parse(Console.ReadLine());

        Console.Write("Ingrese la medida del lado 2: ");
        double lado2 = double.Parse(Console.ReadLine());

        Console.Write("Ingrese la medida del lado 3: ");
        double lado3 = double.Parse(Console.ReadLine());

        // Determinamos el tipo de triángulo
        if (lado1 == lado2 && lado2 == lado3)
        {
            // Los tres lados son iguales
            Console.WriteLine("Es un triángulo Equilátero.");
        }
        else if (lado1 == lado2 || lado2 == lado3 || lado1 == lado3)
        {
            // Solo dos lados son iguales
            Console.WriteLine("Es un triángulo Isósceles.");
        }
        else
        {
            // Los tres lados son diferentes
            Console.WriteLine("Es un triángulo Escaleno.");
        }
    }
}