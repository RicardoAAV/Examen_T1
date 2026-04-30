using System;

class Program
{
    static void Main()
    {
        double saldo = 9999;// saldo del usuario 
        int opcion = 0;// variable 
        
        for (;;)// hacer que el porgrama se quede en espera hasta que se ejecute una seleccion
        {
            Console.WriteLine("===== CAJERO =====");
            Console.WriteLine("1. Consultar saldo");
            Console.WriteLine("2. Depositar dinero");
            Console.WriteLine("3. Retirar dinero");
            Console.WriteLine("4. Salir");   

            opcion = Convert.ToInt32(Console.ReadLine());

            if (opcion == 1)
            {
                Console.WriteLine("Saliendo actual; " + saldo);
            }
            else if (opcion == 4)
            {
                break;
            }
        }
    }
}