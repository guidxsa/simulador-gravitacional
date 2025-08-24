using System.Collections.Generic;
using System.IO;    
using SimuladorGravitacional.Common;

namespace SimuladorGravitacional.Services
{
    public class ArquivoService
    {
        public void Salvar(Universo universo, string caminhoArquivo)
        {
            using (var writer = new StreamWriter(caminhoArquivo))
            {
                writer.WriteLine($"universo,{universo.Corpos.Count};100;0.1");
                foreach (var corpo in universo.Corpos)
                {
                    writer.WriteLine($"{corpo.Nome},{corpo.Massa},{corpo.PosX},{corpo.PosY},{corpo.VelX},{corpo.VelY}");
                }
            }
        }

        public Universo Carregar(string caminhoArquivo)
        {
            var universo = new Universo();
            var linhas = File.ReadAllLines(caminhoArquivo);
            foreach (var linha in linhas)
            {
                var partes = linha.Split(',');
                if (partes[0] == "universo")
                {
                    // Ignorar a linha do universo
                    continue;
                }
                var corpo = new Corpo
                {
                    Nome = partes[0],
                    Massa = double.Parse(partes[1]),
                    PosX = double.Parse(partes[2]),
                    PosY = double.Parse(partes[3]),
                    VelX = double.Parse(partes[4]),
                    VelY = double.Parse(partes[5])
                };
                universo.AdicionarCorpo(corpo);
            }
            return universo;
        }
    }
}
