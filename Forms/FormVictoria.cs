using System;
using System.Drawing;
using System.Windows.Forms;
using OperacionSombra.Core;

namespace OperacionSombra.Forms
{
    public class FormVictoria : FormBase
    {
        private Label lblTitulo;
        private Label lblStats;
        private Label lblStars;
        private Button btnRejugar;

        public FormVictoria()
        {
            this.ShowTimerPanel = false; // Hide timer on success screen

            // 1. Título
            lblTitulo = new Label
            {
                Text = LanguageManager.GetText("victory_title"),
                Font = new Font("Consolas", 24F, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 255, 65), // Neon Green
                Location = new Point(50, 100),
                Size = new Size(700, 50),
                TextAlign = ContentAlignment.MiddleCenter
            };
            this.Controls.Add(lblTitulo);

            // 2. Stats Block
            string agentLine = string.Format(LanguageManager.GetText("victory_agent"), GameState.Instance.PlayerName);
            string timeLine = string.Format(LanguageManager.GetText("victory_time"), GameState.Instance.TiempoRestante);
            string hintLine = string.Format(LanguageManager.GetText("victory_hints"), GameState.Instance.PistasUsadas);
            string scoreLine = string.Format(LanguageManager.GetText("victory_score"), GameState.Instance.Puntuacion);
            
            // Calculate Rating
            string starsStr = LanguageManager.GetText("rank_rookie");
            
            if (GameState.Instance.PistasUsadas < 1 && GameState.Instance.TiempoRestante > 150)
            {
                starsStr = LanguageManager.GetText("rank_elite");
            }
            else if (GameState.Instance.PistasUsadas <= 2 && GameState.Instance.TiempoRestante > 60)
            {
                starsStr = LanguageManager.GetText("rank_field");
            }
 
            string statsText = 
                $"REGISTRO DE INFILTRACIÓN:\n\n" +
                $"  {agentLine}\n" +
                $"  {timeLine}\n" +
                $"  {hintLine}\n" +
                $"  {scoreLine}";
 
            lblStats = new Label
            {
                Text = statsText,
                Font = new Font("Consolas", 12F),
                ForeColor = Color.White,
                Location = new Point(150, 180),
                Size = new Size(500, 150),
                TextAlign = ContentAlignment.TopLeft,
                BorderStyle = BorderStyle.FixedSingle,
                Padding = new Padding(20)
            };
            this.Controls.Add(lblStats);
 
            // 3. Stars rating
            lblStars = new Label
            {
                Text = string.Format(LanguageManager.GetText("victory_rank"), starsStr),
                Font = new Font("Consolas", 16F, FontStyle.Bold),
                ForeColor = Color.Gold,
                Location = new Point(150, 360),
                Size = new Size(500, 40),
                TextAlign = ContentAlignment.MiddleCenter
            };
            this.Controls.Add(lblStars);
 
            // 4. Button Replay
            btnRejugar = new Button
            {
                Text = LanguageManager.GetText("victory_play_again"),
                Font = new Font("Consolas", 12F, FontStyle.Bold),
                Size = new Size(200, 50),
                Location = new Point(300, 430)
            };
            btnRejugar.Click += BtnRejugar_Click;
            this.Controls.Add(btnRejugar);
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            SoundManager.StopAmbiente();
            SoundManager.PlayExito(); // Victory fanfare
        }

        private void BtnRejugar_Click(object? sender, EventArgs e)
        {
            GameState.Instance.Reiniciar();
            NavegarASala(0); // Return to main screen
        }
    }
}
