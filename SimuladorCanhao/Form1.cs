using System;
using System.Windows.Forms;

namespace SimuladorCanhao
{
    public partial class Form1 : Form
    {
        const double g = 9.81; // gravidade, m/s²
        double vx0, vy0;
        double tempoDecorrido = 0;

        double escala;
        int origemX;
        int origemY;
        const double multiplicadorVelocidade = 3.0; 

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            origemX = pctCanhao.Location.X + (int)(pctCanhao.Width * 0.55);
            origemY = pctCanhao.Location.Y + (int)(pctCanhao.Height * 0.15);

            pctBala.Size = new Size(30, 30);

            Bitmap balaBitmap = new Bitmap(pctBala.Image);
            balaBitmap.MakeTransparent(Color.White);
            pctBala.Image = balaBitmap;


            pctBala.Location = new Point(origemX, origemY);
            pctBala.BringToFront();
        }

        private void buttonAtirar_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(txtVx.Text, out vx0) || !double.TryParse(txtVy.Text, out vy0))
            {
                MessageBox.Show("Digite valores numéricos válidos para Vx e Vy.");
                return;
            }

            double alturaMaxima = (vy0 * vy0) / (2 * g);
            lblAlturaMax.Text = $"Altura máxima (Torricelli): {alturaMaxima:F2} m";

            double tempoVoo = (2 * vy0) / g;
            double alcance = vx0 * tempoVoo;

            double margem = 40;
            double espacoX = Math.Max(1, this.ClientSize.Width - origemX - margem);
            double espacoY = Math.Max(1, origemY - margem);

            double escalaX = (alcance > 0) ? espacoX / alcance : espacoX;
            double escalaY = (alturaMaxima > 0) ? espacoY / alturaMaxima : espacoY;

            escala = Math.Min(escalaX, escalaY);

            tempoDecorrido = 0;
            pctBala.Location = new System.Drawing.Point(origemX, origemY);
            pctBala.BringToFront();          
            timerSimulacao.Start();
        }

        private void timerSimulacao_Tick(object sender, EventArgs e)
        {
            tempoDecorrido += (timerSimulacao.Interval / 1000.0) * multiplicadorVelocidade;

            double posX = vx0 * tempoDecorrido;
            double posY = (vy0 * tempoDecorrido) - (0.5 * g * tempoDecorrido * tempoDecorrido);

            int pixelX = origemX + (int)(posX * escala);
            int pixelY = origemY - (int)(posY * escala);

            pixelX = Math.Max(0, Math.Min(pixelX, this.ClientSize.Width - pctBala.Width));
            pixelY = Math.Max(0, Math.Min(pixelY, this.ClientSize.Height - pctBala.Height));

            if (posY <= 0 && tempoDecorrido > 0.05)
            {
                timerSimulacao.Stop();
                pctBala.Location = new System.Drawing.Point(pixelX, origemY);
                MessageBox.Show($"Alcance: {posX:F2} m\nTempo de voo: {tempoDecorrido:F2} s");
                return;
            }

            pctBala.Location = new System.Drawing.Point(pixelX, pixelY);
        }
    }
}