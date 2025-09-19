using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_C_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ejer2();
            Console.ReadKey();
        }

        static void ejer1()
        {
            double Desc;
            Console.Write("Ingrese el precio del producto: ");
            double PrecioProducto = double.Parse(Console.ReadLine());
            Console.Write("Que tipo de cliente es usted?");
            Console.Write("\n1. Estudiante \n2. Empleado \n3. Cliente Frecuente");
            string Codigo = Console.ReadLine().ToUpper();

            switch (Codigo)
            {
                case "ESTUDIANTE":
                    Desc = PrecioProducto * 0.1;
                    break;
                case "EMPLEADO":
                    Desc = PrecioProducto * 0.15;
                    break;
                case "CLIENTE FRECUENTE":
                    Desc = PrecioProducto * 0.2;
                    break;
                default:
                    Console.WriteLine("Condigo invalido.");
                    return;
            }
            double Total = PrecioProducto - Desc;

            if (PrecioProducto > 500)
            {
                double DescTotal = Total * 0.05;
                double TotalDesc = Total - DescTotal;
                Console.WriteLine("/RESUMEN:");
                Console.WriteLine("\nPrecio del producto: " + PrecioProducto);
                Console.WriteLine("Descuento total: " + Math.Round((DescTotal + Desc), 1));
                Console.WriteLine("Precio final: " + Math.Round(TotalDesc, 2));
            }
            else
            {
                Console.WriteLine("/RESUMEN:");
                Console.WriteLine("\nPrecio del producto: " + PrecioProducto);
                Console.WriteLine("Descuento total: " + Desc);
                Console.WriteLine("Precio final: " + Math.Round(Total, 2));
            }
        }

        static void ejer2()
        {
            Console.Write("Ingresar nota (0-20): ");
            double nota = double.Parse(Console.ReadLine());
            switch (nota)
            {
                case 0:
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
                    Console.WriteLine("Desaprobado");
                    break;
                case 11:
                case 12:
                case 13:
                    Console.WriteLine("Regular");
                    break;
                case 14:
                case 15:
                case 16:
                case 17:
                    Console.WriteLine("Bueno");
                    break;
                case 18:
                case 19:
                case 20:
                    Console.WriteLine("Excelente");
                    break;
                default:
                    Console.WriteLine("Nota no valida.");
                    return;
            }
            if (nota >= 14 && nota % 2 == 0)
            {
                Console.WriteLine("Buen desempeño con nota par.");
                Console.WriteLine("Raiz cuadrada: " + Math.Round(Math.Sqrt(nota), 1));
                Console.WriteLine("Potencia al cubo: " + Math.Pow(nota, 3));
            }
            else
                if (nota % 2 != 0 || nota < 11)
                Console.WriteLine("Necesita reforzar.");
            Console.WriteLine("Raiz cuadrada: " + Math.Round(Math.Sqrt(nota), 1));
            Console.WriteLine("Potencia al cubo: " + Math.Pow(nota, 3));
        }
    }
}