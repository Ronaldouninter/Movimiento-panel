using System;
using System.Windows.Forms;

namespace Movimiento_panel
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.KeyPreview = true;
            this.KeyDown += Form1_KeyDown;
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            int velocidad = 10;

            // Verifica que los controles existen
            if (Pictureboxjugador == null || panel1 == null)
                return;

            switch (e.KeyCode)
            {
                case Keys.Left:
                    if (Pictureboxjugador.Left - velocidad >= 0)
                        Pictureboxjugador.Left -= velocidad;
                    else
                        Pictureboxjugador.Left = 0;
                    break;

                case Keys.Right:
                    int maxLeft = panel1.ClientSize.Width - Pictureboxjugador.Width;
                    if (Pictureboxjugador.Left + velocidad <= maxLeft)
                        Pictureboxjugador.Left += velocidad;
                    else
                        Pictureboxjugador.Left = maxLeft;
                    break;

                case Keys.Up:
                    if (Pictureboxjugador.Top - velocidad >= 0)
                        Pictureboxjugador.Top -= velocidad;
                    else
                        Pictureboxjugador.Top = 0;
                    break;

                case Keys.Down:
                    int maxTop = panel1.ClientSize.Height - Pictureboxjugador.Height;
                    if (Pictureboxjugador.Top + velocidad <= maxTop)
                        Pictureboxjugador.Top += velocidad;
                    else
                        Pictureboxjugador.Top = maxTop;
                    break;
            }
            e.SuppressKeyPress = true;
        }
    }
}
