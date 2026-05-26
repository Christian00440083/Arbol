using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Caso2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Cola c = new Cola();
            int op = 0;
            do
            {
                Console.WriteLine("Ingrese opcion");
                Console.WriteLine("1. Encolar");
                Console.WriteLine("2. Desencolar");
                Console.WriteLine("3. Listar");
                Console.WriteLine("4.Cantidad");
                Console.WriteLine("5. Modificar");
                Console.WriteLine("6. Salir");
                op = int.Parse(Console.ReadLine());

                switch(op)
                {
                    case 1: Console.Write("Ingrese dato: ");
                        string text = Console.ReadLine();
                        double valor = double.Parse(text);
                        if (text.Contains(".") || text.Contains(",")) c.Encolar(valor); 
                        else Console.WriteLine("El valor necesita decimales");
                        break;
                    case 2: c.Desencolar();    break;
                    case 3: c.Listar();    break;
                    case 4:int cant = c.Cantidad();
                        Console.WriteLine($"En la cola hay {cant} de pesos"); break;
                    case 5: Console.WriteLine("Ingrese dato a modificar");
                        double mod1 = double.Parse(Console.ReadLine());
                        Console.WriteLine("Ingrese dato nuevo");
                        string text1 = Console.ReadLine();
                        double mod2 = double.Parse(text1);

                        if (text1.Contains(".") || text1.Contains(",")) c.Modificar(mod1, mod2);
                        else Console.WriteLine("El valor necesita decimales");
                        break;
                    case 6: Console.WriteLine("Saliendo del sw");   break;
                    default: Console.WriteLine("Digite una opcion valida"); break;
                }
            } while (op != 6);
        }
    }
}
