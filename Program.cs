using System;

class Program
{

    static void Main()
    {
        double saldo=1000;
        int opcion;

        do
        {
            MostrarMenu();
            opcion = int.Parse(Console.ReadLine()!);
            switch (opcion)
            {
                case 1:
                    Console.WriteLine($"Su saldo es: ${saldo:F2}");
                    Console.WriteLine();
                    break;

                case 2:
                    saldo = Depositar(saldo);
                    Console.WriteLine($"Saldo actual: ${saldo:F2}");
                    Console.WriteLine();
                    break;

                case 3:
                    saldo = Retirar(saldo);
                    Console.WriteLine($"Saldo actual: {saldo:F2}");
                    Console.WriteLine();
                    break;

                case 4:
                    Console.WriteLine("Historial disponible en una proxima version. ");
                    Console.WriteLine();
                    break;

                case 5:
                    Console.WriteLine("Gracias por usar el cajero.");
                    break;

                default:
                    Console.WriteLine("Opción no válida.");
                    Console.WriteLine();
                    break;
            }

        } while (opcion != 5);
    }

    static void MostrarMenu()
    {
        Console.WriteLine("===========================");
        Console.WriteLine("     CAJERO AUTOMÁTICO");
        Console.WriteLine("===========================");
        Console.WriteLine("1. Consultar saldo");
        Console.WriteLine("2. Depositar dinero");
        Console.WriteLine("3. Retirar dinero");
        Console.WriteLine("4. Mostrar historial");
        Console.WriteLine("5. Salir");
        Console.Write("Seleccione una opción: ");
    }

    static double Depositar(double saldo)
    {
        Console.Write("Ingrese el monto a depositar: ");
        double deposito = double.Parse(Console.ReadLine()!);
        if (deposito <= 0)
        {
            Console.WriteLine("El monto debe ser mayor a 0. ");
        }
        else
        {
            saldo += deposito;
            Console.WriteLine("Depósito realizado con éxito.");

        }
        return saldo;

    }

    static double Retirar(double saldo)
    {
        Console.Write("Ingrese el monto a retirar: ");
        double retiro = double.Parse(Console.ReadLine()!);
        if (retiro <=0)
        {
            Console.WriteLine("Ingrese valores mayores a 0. ");
           
        }
        else if (retiro > saldo)
        {
            Console.WriteLine("Fondos insuficientes. ");
        }
        else
        {
            saldo -= retiro;
            Console.WriteLine("Retiro realizado con éxito.");
        }



        
        return saldo;

       }
}
