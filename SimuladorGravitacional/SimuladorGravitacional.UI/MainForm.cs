using SimuladorGravitacional.Common;
using SimuladorGravitacional.Services;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace SimuladorGravitacional.UI
{
    public partial class MainForm : Form
    {
        private Universo _universo;
        private UniversoService _universoService;
        private Timer _timer;

        public MainForm()
        {
            InitializeComponent();

            _universo = new Universo();
            _universoService = new UniversoService();

            _universo.AdicionarCorpo(new Corpo { Nome = "Corpo1", Massa = 1000, Raio = 10, PosX = 0, PosY = 0, VelX = 50, VelY = 50 });
            _universo.AdicionarCorpo(new Corpo { Nome = "Corpo2", Massa = 1000, Raio = 10, PosX = 100, PosY = 0, VelX = 100, VelY = 0 });

            _timer = new Timer();
            _timer.Interval = 100; // Atualiza a cada 100 ms
            _timer.Tick += Timer_Tick;
            _timer.Start();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            _universoService.Atualizar(_universo, 0.1); // Atualiza o universo com deltaT = 0.1s
            this.Invalidate(); // Força a repintura do formulário
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            foreach (var corpo in _universo.Corpos)
            {
                // Desenha cada corpo como um círculo
                float x = (float)corpo.PosX + this.ClientSize.Width / 2;
                float y = (float)corpo.PosY + this.ClientSize.Height / 2;
                float radius = 5; // Raio fixo para simplicidade
                g.FillEllipse(Brushes.Blue, x - radius, y - radius, radius * 2, radius * 2);
            }
        }
    }
}
