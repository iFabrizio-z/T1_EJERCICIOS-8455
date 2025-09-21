using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EJERCICIOS_C_
{
    internal class EJERCICIO_1
    {

        static void Main(string[] args)
        {

            double desc_codigo;
            double desc_produc;
            double produc_prec_final;
            double desc_final;

            Console.WriteLine("Bienvenido");
            Console.Write("\nIngrese el precio del producto: ");
            double produc_prec = double.Parse(Console.ReadLine());
            Console.WriteLine("Ingrese el código de descuento");
            Console.WriteLine("1. Estudiante");
            Console.WriteLine("2. Empleado");
            Console.WriteLine("3. Cliente frecuente");
            Console.Write("Opción seleccionada: ");
            int codigo_desc = int.Parse(Console.ReadLine());

            switch (codigo_desc)
            {

                case 1:

                    Console.WriteLine("\nObtuvo un descuento del 10%");
                    desc_codigo = 0.10;
                    break;

                case 2:

                    Console.WriteLine("\nObtuvo un descuento del 15%");
                    desc_codigo = 0.15;
                    break;

                case 3:

                    Console.WriteLine("\nObtuvo un descuento del 20%");
                    desc_codigo = 0.20;
                    break;

                default:

                    desc_codigo = 0;
                    Console.WriteLine("\nOpción incorrecta, vuelve a ingresar una opción válida");
                    return;


            }

            if(produc_prec > 500)
            {
                Console.WriteLine("Además, obtendrá un 5% de descuento adicional por compras mayores a S/.500");
                desc_produc = 0.05;
            }

            else
            {
                desc_produc = 0;
            }

            desc_final = produc_prec * (desc_codigo + desc_produc);
            produc_prec_final = Math.Round((produc_prec - desc_final),2);

            Console.WriteLine($"\nEl precio final es: S/.{produc_prec_final}");


            Console.ReadKey();

        }

    }
}
