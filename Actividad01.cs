using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace H5actividad1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Ingrese el nombre del producto: ");
            string nombreProducto = Console.ReadLine();

            Console.Write("Ingrese la cantidad adquirida: ");
            int cantidad = int.Parse(Console.ReadLine());

            Console.Write("Ingrese el costo unitario (Bs): ");
            double costoUnitario = double.Parse(Console.ReadLine());

            Console.Write("Ingrese el precio de venta (Bs): ");
            double precioVenta = double.Parse(Console.ReadLine());

            if (cantidad <= 0)
            {
                Console.WriteLine("Error: La cantidad adquirida debe ser mayor a cero.");
            }
            else if (costoUnitario <= 0)
            {
                Console.WriteLine("Error: El costo unitario debe ser mayor a cero.");
            }
            else if (precioVenta < 0)
            {
                Console.WriteLine("Error: El precio de venta no puede ser negativo.");
            }
            else
            {
                double inversion = cantidad * costoUnitario;
                double ingresoPotencial = cantidad * precioVenta;
                double gananciaBruta = ingresoPotencial - inversion;
                double rentabilidad = (gananciaBruta / inversion) * 100;

                Console.WriteLine("\nRESULTADOS");
                Console.WriteLine("Producto: " + nombreProducto);
                Console.WriteLine("Inversión: Bs " + inversion);
                Console.WriteLine("Ingreso potencial: Bs " + ingresoPotencial);
                Console.WriteLine("Ganancia bruta potencial: Bs " + gananciaBruta);
                Console.WriteLine("Rentabilidad sobre el costo: " + rentabilidad + "%");
            }
        }
    }
}