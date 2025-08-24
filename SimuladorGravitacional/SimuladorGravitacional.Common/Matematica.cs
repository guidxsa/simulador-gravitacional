using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimuladorGravitacional.Common
{
    public static class Matematica
    {
        public static double CalcularDistancia(double x1, double y1, double x2, double y2)
        {
            return Math.Sqrt(Math.Pow(x2 - x1, 2) + Math.Pow(y2 - y1, 2));
        }

        public static double CalcularAceleracao(double forca, double massa)
        {
            if (massa == 0) return 0;
            return forca / massa;
        }

        public static (double, double) DirecaoNormalizada(double x1, double y1, double x2, double y2)
        {
            double dx = x2 - x1;
            double dy = y2 - y1;
            double distancia = CalcularDistancia(x1, y1, x2, y2);
            if (distancia == 0) return (0, 0);
            return (dx / distancia, dy / distancia);
        }

        public static double CalcularForcaGravitacional(double massa1, double massa2, double distancia)
        {
            if (distancia == 0) return 0;
            return Constantes.G * (massa1 * massa2) / (distancia * distancia);
        }
    }
}