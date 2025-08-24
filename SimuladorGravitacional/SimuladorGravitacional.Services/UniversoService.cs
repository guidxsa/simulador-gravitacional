using System;
using SimuladorGravitacional.Common;

namespace SimuladorGravitacional.Services
{
    public class UniversoService
    {
        public void Atualizar(Universo universo, double deltaT)
        {
            int n = universo.Corpos.Count;

            double[] ax = new double[n];
            double[] ay = new double[n];

            for (int i = 0; i < n; i++)
            {
               var ci = universo.Corpos[i];

                double somaAx = 0;
                double somaAy = 0;

                for (int j = 0; j < n; j++)
                {
                    if (i == j) continue;

                    var cj = universo.Corpos[j];

                    double dx = cj.PosX - ci.PosX;
                    double dy = cj.PosY - ci.PosY;
                    double dist = dx * dx + dy * dy;
                    double distancia = Math.Sqrt(dist);

                    if (distancia < 1e-5) continue;

                    double F = Constantes.G * ci.Massa * cj.Massa / dist;

                    somaAx += F / ci.Massa * (dx/distancia);
                    somaAy += F / ci.Massa * (dy / distancia);
                }

                ax[i] = somaAx;
                ay[i] = somaAy;
            }
            for (int i = 0; i < n; i++)
            {
                var corpo = universo.Corpos[i];

                corpo.VelX += ax[i] * deltaT;
                corpo.VelY += ay[i] * deltaT;

                corpo.PosX += corpo.VelX * deltaT;
                corpo.PosY += corpo.VelY * deltaT;
            }
        }
    }
}