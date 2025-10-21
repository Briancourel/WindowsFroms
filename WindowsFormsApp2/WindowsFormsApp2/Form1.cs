using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    public partial class Form1 : Form
    {
        private int puntaje = 0;
        private Random random = new Random();
        int tiempoRestante = 30; // 30 segundos


        public Form1()
        {
            InitializeComponent();
            btn.MouseEnter += btn_MouseEnter;

        }

        private void btn_MouseEnter(object sender, EventArgs e)
        {
            // MoverBoton(); // Mueve el botón cuando el mouse se acerca
            if (random.Next(0, 2) == 0)
            {
                MoverBoton();
            }
        }



        private void btnAtrapar_Click(object sender, EventArgs e)
        {
            puntaje++;
            label1.Text = "Puntaje: " + puntaje;

            MoverBoton();
        }
        private void MoverBoton()
        {
            int maxX = this.ClientSize.Width - btn.Width;
            int maxY = this.ClientSize.Height - btn.Height;

            int nuevoX = random.Next(0, maxX);
            int nuevoY = random.Next(0, maxY);

            btn.Location = new Point(nuevoX, nuevoY);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            label1.Text = "Puntaje: 0";
            labelTiempo.Text = "Tiempo: " + tiempoRestante;

            timerJuego.Start();
        

            label1.Text = "Puntaje: 0";
        }

        private void timerJuego_Tick(object sender, EventArgs e)
        {
            tiempoRestante--;
            labelTiempo.Text = "Tiempo: " + tiempoRestante;

            MoverBoton(); // Mueve el botón automáticamente

            if (tiempoRestante <= 0)
            {
                timerJuego.Stop();
                btn.Enabled = false;
                MessageBox.Show("¡Tiempo terminado! Puntaje final: " + puntaje);
            }
        }
    }
}
