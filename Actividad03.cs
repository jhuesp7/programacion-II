using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace H5actividad3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int cantidad = 0;
            double total = 0;
            double mayor = 0;
            double menor = 0;
            bool hayVentas = false;

            while (true)
            {
                Console.Write("Ingrese importe de venta (0 para terminar): ");
                double venta = double.Parse(Console.ReadLine());

                if (venta == 0)
                {
                    break;
                }

                if (venta < 0)
                {
                    Console.WriteLine("Error: No se permiten ventas negativas.");
                }
                else
                {
                    cantidad = cantidad + 1;
                    total = total + venta;

                    if (!hayVentas)
                    {
                        mayor = venta;
                        menor = venta;
                        hayVentas = true;
                    }
                    else
                    {
                        if (venta > mayor)
                        {
                            mayor = venta;
                        }
                        if (venta < menor)
                        {
                            menor = venta;
                        }
                    }
                }
            }

            Console.WriteLine("\nRESULTADOS");
            if (!hayVentas)
            {
                Console.WriteLine("No se registraron ventas.");
            }
            else
            {
                double promedio = total / cantidad;
                Console.WriteLine("Cantidad de ventas: " + cantidad);
                Console.WriteLine("Total de ventas: Bs " + total);
                Console.WriteLine("Promedio de ventas: Bs " + promedio);
                Console.WriteLine("Mayor venta: Bs " + mayor);
                Console.WriteLine("Menor venta: Bs " + menor);
            }
        }
    }
}