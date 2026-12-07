using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace H5actividad8
{
    internal class Program
    {
        static double CalcularTotalVenta(double precio, int cantidad, double descuentoPorcentaje)
        {
            double subtotal = precio * cantidad;
            double descuento = subtotal * (descuentoPorcentaje / 100);
            return subtotal - descuento;
        }

        static void Main(string[] args)
        {
            Console.Write("Ingrese el precio unitario (Bs): ");
            double precio = double.Parse(Console.ReadLine());

            Console.Write("Ingrese la cantidad: ");
            int cantidad = int.Parse(Console.ReadLine());

            Console.Write("Ingrese el porcentaje de descuento (0 a 100): ");
            double descuento = double.Parse(Console.ReadLine());

            if (precio <= 0 || cantidad <= 0 || descuento < 0 || descuento > 100)
            {
                Console.WriteLine("Error: Datos inválidos. Verifique precio, cantidad y descuento.");
            }
            else
            {
                double total = CalcularTotalVenta(precio, cantidad, descuento);
                Console.WriteLine("Total de la venta: Bs " + total);
            }
        }
    }
}