using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace H5actividad4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] dias = { "lunes", "martes", "miércoles", "jueves", "viernes", "sábado", "domingo" };
            double[] ventas = { 150, 200, 180, 250, 320, 450, 300 };

            double total = 0;
            for (int i = 0; i < ventas.Length; i++)
            {
                total = total + ventas[i];
            }

            double promedio = total / ventas.Length;

            double mayor = ventas[0];
            int posMayor = 0;
            double menor = ventas[0];
            int posMenor = 0;

            for (int i = 1; i < ventas.Length; i++)
            {
                if (ventas[i] > mayor)
                {
                    mayor = ventas[i];
                    posMayor = i;
                }
                if (ventas[i] < menor)
                {
                    menor = ventas[i];
                    posMenor = i;
                }
            }

            Console.WriteLine("RESULTADOS");
            Console.WriteLine("Total semanal: Bs " + total);
            Console.WriteLine("Promedio diario: Bs " + promedio);
            Console.WriteLine("Día de mayor venta: " + dias[posMayor] + " (Bs " + mayor + ")");
            Console.WriteLine("Día de menor venta: " + dias[posMenor] + " (Bs " + menor + ")");

            Console.WriteLine("Días superiores al promedio:");
            for (int i = 0; i < ventas.Length; i++)
            {
                if (ventas[i] > promedio)
                {
                    Console.WriteLine("- " + dias[i] + ": Bs " + ventas[i]);
                }
            }
        }
    }
}