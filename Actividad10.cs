using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace H5actividad10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double costoPolera = 25;
            double precioPolera = 40;
            double gananciaPolera = precioPolera - costoPolera;

            double costoMedia = 5;
            double precioMedia = 10;
            double gananciaMedia = precioMedia - costoMedia;

            Console.Write("Ingrese el presupuesto disponible (Bs): ");
            double presupuesto = double.Parse(Console.ReadLine());

            double costoMinimo = (2 * costoPolera) + (5 * costoMedia);

            if (presupuesto < costoMinimo)
            {
                Console.WriteLine("Presupuesto insuficiente. Se necesita al menos Bs " + costoMinimo);
            }
            else
            {
                double mejorGanancia = -1;
                int mejorPoleras = 0;
                int mejorMedias = 0;
                double mejorInversion = 0;
                double mejorSaldo = 0;

                int maxPoleras = (int)(presupuesto / costoPolera);
                int maxMedias = (int)(presupuesto / costoMedia);

                for (int p = 2; p <= maxPoleras; p++)
                {
                    for (int m = 5; m <= maxMedias; m++)
                    {
                        double inversion = (p * costoPolera) + (m * costoMedia);
                        if (inversion <= presupuesto)
                        {
                            double ganancia = (p * gananciaPolera) + (m * gananciaMedia);
                            if (ganancia > mejorGanancia)
                            {
                                mejorGanancia = ganancia;
                                mejorPoleras = p;
                                mejorMedias = m;
                                mejorInversion = inversion;
                                mejorSaldo = presupuesto - inversion;
                            }
                        }
                    }
                }

                Console.WriteLine("\nMEJOR COMBINACION ENCONTRADA");
                Console.WriteLine("Poleras: " + mejorPoleras);
                Console.WriteLine("Medias (pares): " + mejorMedias);
                Console.WriteLine("Inversión total: Bs " + mejorInversion);
                Console.WriteLine("Saldo restante: Bs " + mejorSaldo);
                Console.WriteLine("Ganancia potencial máxima: Bs " + mejorGanancia);
            }
        }
    }
}