using System.Collections.Generic;

namespace SimuladorGravitacional.Common
{
    public class Universo
    {
        public List<Corpo>Corpos { get; private set; }

        public Universo() 
        { 
            Corpos = new List<Corpo>();
        }

        public void AdicionarCorpo(Corpo corpo)
        {
            Corpos.Add(corpo);
        }
    }
}