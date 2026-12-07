using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace H5actividad2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Ingrese el nombre del producto: ");
            string nombreProducto = Console.ReadLine();

            Console.Write("Ingrese el costo unitario (Bs): ");
            double costo = double.Parse(Console.ReadLine());

            Console.Write("Ingrese el precio de venta (Bs): ");
            double precioVenta = double.Parse(Console.ReadLine());

            if (costo <= 0)
            {
                Console.WriteLine("Error: El costo debe ser mayor a cero.");
            }
            else if (precioVenta < 0)
            {
                Console.WriteLine("Error: El precio de venta no puede ser negativo.");
            }
            else
            {
                double ganancia = precioVenta - costo;
                double rentabilidad = (ganancia / costo) * 100;
                string clasificacion = "";

                if (rentabilidad < 0)
                {
                    clasificacion = "Pérdida";
                }
                else if (rentabilidad < 15)
                {
                    clasificacion = "Baja";
                }
                else if (rentabilidad < 30)
                {
                    clasificacion = "Media";
                }
                else
                {
                    clasificacion = "Alta";
                }

                Console.WriteLine("\nRESULTADOS");
                Console.WriteLine("Producto: " + nombreProducto);
                Console.WriteLine("Rentabilidad: " + rentabilidad + "%");
                Console.WriteLine("Clasificación: " + clasificacion);
            }
        }
    }
}