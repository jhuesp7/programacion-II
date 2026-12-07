using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace H5actividad6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] productos = { "Poleras", "Pantalones", "Medias", "Chamarras", "Gorras" };
            string[] dias = { "Lunes", "Martes", "Miércoles", "Jueves", "Viernes", "Sábado", "Domingo" };

            int[,] unidades =
            {
                { 10, 12, 8, 15, 20, 25, 18 },
                { 5, 6, 4, 8, 10, 12, 7 },
                { 20, 15, 25, 18, 22, 30, 16 },
                { 2, 3, 1, 4, 5, 6, 3 },
                { 8, 10, 7, 12, 14, 15, 9 }
            };

            double[] precios = { 40, 90, 10, 150, 25 };

            Console.WriteLine("UNIDADES VENDIDAS POR PRODUCTO Y DÍA");
            for (int i = 0; i < 5; i++)
            {
                Console.Write(productos[i] + ": ");
                for (int j = 0; j < 7; j++)
                {
                    Console.Write(unidades[i, j] + " ");
                }
                Console.WriteLine();
            }

            Console.WriteLine("\nTOTAL DE UNIDADES Y RECAUDACIÓN POR PRODUCTO");
            double recaudacionTotal = 0;
            double mayorRecaudacion = -1;
            string productoMayorRecaudacion = "";

            for (int i = 0; i < 5; i++)
            {
                int totalUnidadesProducto = 0;
                for (int j = 0; j < 7; j++)
                {
                    totalUnidadesProducto = totalUnidadesProducto + unidades[i, j];
                }

                double recaudacionProducto = totalUnidadesProducto * precios[i];
                recaudacionTotal = recaudacionTotal + recaudacionProducto;

                if (recaudacionProducto > mayorRecaudacion)
                {
                    mayorRecaudacion = recaudacionProducto;
                    productoMayorRecaudacion = productos[i];
                }

                Console.WriteLine(productos[i] + " -> Unidades: " + totalUnidadesProducto + " | Recaudación: Bs " + recaudacionProducto);
            }

            Console.WriteLine("\nRECAUDACIÓN POR DÍA");
            double mayorDia = -1;
            string diaMayor = "";

            for (int j = 0; j < 7; j++)
            {
                double totalDia = 0;
                for (int i = 0; i < 5; i++)
                {
                    totalDia = totalDia + (unidades[i, j] * precios[i]);
                }

                if (totalDia > mayorDia)
                {
                    mayorDia = totalDia;
                    diaMayor = dias[j];
                }

                Console.WriteLine(dias[j] + ": Bs " + totalDia);
            }

            Console.WriteLine("\nRESUMEN GENERAL");
            Console.WriteLine("Recaudación total de la semana: Bs " + recaudacionTotal);
            Console.WriteLine("Producto con mayor recaudación: " + productoMayorRecaudacion + " (Bs " + mayorRecaudacion + ")");
            Console.WriteLine("Día con mayor recaudación: " + diaMayor + " (Bs " + mayorDia + ")");
        }
    }
}