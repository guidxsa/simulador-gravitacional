namespace SimuladorGravitacional.Common
{
    public class Corpo
    {
        public string Nome {  get; set; }
        public double Massa { get; set; }
        public double Raio { get; set; }
        public double PosX { get; set; }
        public double PosY { get; set; }
        public double VelX { get; set; }
        public double VelY { get; set; }

        public double Volume => (4.0 / 3.0) * System.Math.PI * System.Math.Pow(Raio, 3);

        public double Densidade => Massa / Volume;
    }
}