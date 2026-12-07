using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace H5actividad7
{
    internal class Program
    {
        static double CalcularSubtotal(double precioUnitario, int cantidad)
        {
            return precioUnitario * cantidad;
        }

        static double CalcularDescuento(double subtotal, double porcentajeDescuento)
        {
            return subtotal * (porcentajeDescuento / 100);
        }

        static double CalcularTotal(double subtotal, double descuento)
        {
            return subtotal - descuento;
        }

        static void Main(string[] args)
        {
            Console.Write("Ingrese el nombre del producto: ");
            string producto = Console.ReadLine();

            Console.Write("Ingrese el precio unitario (Bs): ");
            double precioUnitario = double.Parse(Console.ReadLine());

            Console.Write("Ingrese la cantidad: ");
            int cantidad = int.Parse(Console.ReadLine());

            Console.Write("Ingrese el porcentaje de descuento (0 a 100): ");
            double porcentajeDescuento = double.Parse(Console.ReadLine());

            if (precioUnitario <= 0)
            {
                Console.WriteLine("Error: El precio unitario debe ser mayor a cero.");
            }
            else if (cantidad <= 0)
            {
                Console.WriteLine("Error: La cantidad debe ser mayor a cero.");
            }
            else if (porcentajeDescuento < 0 || porcentajeDescuento > 100)
            {
                Console.WriteLine("Error: El porcentaje de descuento debe estar entre 0 y 100.");
            }
            else
            {
                double subtotal = CalcularSubtotal(precioUnitario, cantidad);
                double descuento = CalcularDescuento(subtotal, porcentajeDescuento);
                double total = CalcularTotal(subtotal, descuento);

                Console.WriteLine("\nRESULTADOS");
                Console.WriteLine("Producto: " + producto);
                Console.WriteLine("Subtotal: Bs " + subtotal);
                Console.WriteLine("Descuento: Bs " + descuento);
                Console.WriteLine("Total a pagar: Bs " + total);
            }
        }
    }
}