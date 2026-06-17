using System;
using System.Drawing;
using System.Windows.Forms;
using OperacionSombra.Core;

namespace OperacionSombra.Forms
{
    public class FormGameOver : FormBase
    {
        private Label lblTitulo;
        private Label lblRazon;
        private Button btnReintentar;

        public FormGameOver(string razonFallo)
        {
            this.ShowTimerPanel = false; // Disable TimerPanel
            GameState.Instance.Puntuacion = 0; // Force score = 0
 
            // 1. Título
            lblTitulo = new Label
            {
                Text = LanguageManager.GetText("gameover_title"),
                Font = new Font("Consolas", 32F, FontStyle.Bold),
                ForeColor = Color.Red,
                Location = new Point(50, 140),
                Size = new Size(700, 60),
                TextAlign = ContentAlignment.MiddleCenter
            };
            this.Controls.Add(lblTitulo);

            // 2. Razón del fallo
            lblRazon = new Label
            {
                Text = razonFallo,
                Font = new Font("Consolas", 12F),
                ForeColor = Color.White,
                Location = new Point(150, 230),
                Size = new Size(500, 80),
                TextAlign = ContentAlignment.TopCenter
            };
            this.Controls.Add(lblRazon);

            // 2b. Score Display
            Label lblScore = new Label
            {
                Text = LanguageManager.GetText("gameover_score"),
                Font = new Font("Consolas", 14F, FontStyle.Bold),
                ForeColor = Color.Yellow,
                Location = new Point(150, 310),
                Size = new Size(500, 30),
                TextAlign = ContentAlignment.MiddleCenter
            };
            this.Controls.Add(lblScore);
 
            // 3. Botón Reintentar
            btnReintentar = new Button
            {
                Text = LanguageManager.GetText("gameover_retry"),
                Font = new Font("Consolas", 12F, FontStyle.Bold),
                Size = new Size(300, 50),
                Location = new Point(250, 360)
            };
            btnReintentar.Click += BtnReintentar_Click;
            this.Controls.Add(btnReintentar);
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            SoundManager.StopAmbiente();
            SoundManager.PlayAlarma(); // Fail siren sound
        }

        private void BtnReintentar_Click(object? sender, EventArgs e)
        {
            GameState.Instance.Reiniciar();
            NavegarASala(0); // Return to main menu
        }
    }
}
