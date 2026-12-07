using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace H5actividad5
{
    internal class Program
    {
        static int BuscarProducto(string[] codigos, string codigoBuscado)
        {
            for (int i = 0; i < codigos.Length; i++)
            {
                if (codigos[i] == codigoBuscado)
                {
                    return i;
                }
            }
            return -1;
        }

        static void Main(string[] args)
        {
            string[] codigos = { "P001", "P002", "P003", "P004", "P005" };
            string[] productos = { "Poleras", "Pantalones", "Medias", "Chamarras", "Gorras" };
            double[] precios = { 40, 90, 10, 150, 25 };
            int[] stock = { 20, 10, 30, 5, 15 };

            Console.Write("Ingrese el código del producto a buscar: ");
            string codigoBuscado = Console.ReadLine().Trim().ToUpper();

            int posicion = BuscarProducto(codigos, codigoBuscado);

            if (posicion == -1)
            {
                Console.WriteLine("Posición: -1 (Producto no encontrado)");
            }
            else
            {
                double valorPotencial = precios[posicion] * stock[posicion];
                Console.WriteLine("\nRESULTADOS");
                Console.WriteLine("Posición encontrada: " + posicion);
                Console.WriteLine("Código: " + codigos[posicion]);
                Console.WriteLine("Producto: " + productos[posicion]);
                Console.WriteLine("Precio: Bs " + precios[posicion]);
                Console.WriteLine("Stock: " + stock[posicion]);
                Console.WriteLine("Valor potencial de venta del stock: Bs " + valorPotencial);
            }
        }
    }
}