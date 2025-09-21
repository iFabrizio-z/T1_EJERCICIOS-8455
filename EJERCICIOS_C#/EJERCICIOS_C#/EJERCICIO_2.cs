using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using System.Text;
using System.Threading.Tasks;

namespace EJERCICIOS_C_
{
    internal class EJERCICIO_2
    {

        static void Main(string[] args)
        {


            Console.WriteLine("\nBienvenido");
            Console.Write("Ingrese su nota (0-20): ");
            int nota = int.Parse(Console.ReadLine());

            if(nota >= 0 && nota <= 20)
            {

                switch (nota)
                {
                    case 1:
                    case 2:
                    case 3:
                    case 4:
                    case 5:
                    case 6:
                    case 7:
                    case 8:
                    case 9:
                    case 10:

                        Console.WriteLine("\nDesaprobado");
                        break;

                    case 11:
                    case 12:
                    case 13:

                        Console.WriteLine("\nRegular");
                        break;

                    case 14:
                    case 15:
                    case 16:
                    case 17:

                        Console.WriteLine("\nBueno");
                        break;

                    case 18:
                    case 19:
                    case 20:

                        Console.WriteLine("\nExcelente");
                        break;
                    
                }

            }

            else
            {
                Console.WriteLine("Error, ingrese nuevamente");
                return;

            }

            if (nota >= 14 && nota % 2 == 0)
            {
                Console.WriteLine("\nBuen desempeño con nota par");
            }

            if (nota < 11 || nota % 2 != 0)
            {
                Console.WriteLine("\nNecesita reforzar");
            }


            double raiz_cuad = Math.Round(Math.Sqrt(nota),1);
            double pot_cubo = Math.Pow(nota, 3);

            Console.WriteLine("\nLa raiz cuadrada de la nota es: " + raiz_cuad);
            Console.WriteLine("La potencia al cubo de la nota es: " + pot_cubo);


            Console.ReadKey();
  




        }


    }
}
