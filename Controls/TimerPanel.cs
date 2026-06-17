using System;
using System.Drawing;
using System.Windows.Forms;
using OperacionSombra.Core;

namespace OperacionSombra.Controls
{
    public class TimerPanel : UserControl
    {
        private System.Windows.Forms.Timer timer;
        private Label lblTimer;
        private Label lblScore;
        private Button btnPista;
        private Button btnGuardar;
        private int salaNumero = 1;

        public int SalaNumero
        {
            get => salaNumero;
            set => salaNumero = value;
        }

        public TimerPanel()
        {
            this.Dock = DockStyle.Top;
            this.Height = 45;
            this.BackColor = Color.FromArgb(15, 15, 15);
            this.DoubleBuffered = true;

            // Timer Label
            lblTimer = new Label
            {
                Text = "05:00",
                Font = new Font("Consolas", 14F, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 255, 65),
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(10, 7),
                Size = new Size(90, 30)
            };
            this.Controls.Add(lblTimer);

            // Score Label
            lblScore = new Label
            {
                Text = "PTS: 10000",
                Font = new Font("Consolas", 11F, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 255, 65),
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleLeft,
                Location = new Point(110, 7),
                Size = new Size(130, 30)
            };
            this.Controls.Add(lblScore);

            // Pista Button
            btnPista = new Button
            {
                Text = LanguageManager.GetText("pista_button"),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.Black,
                ForeColor = Color.FromArgb(0, 255, 65),
                Font = new Font("Consolas", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Size = new Size(95, 30),
                Location = new Point(this.Width - 110, 7),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            btnPista.FlatAppearance.BorderColor = Color.FromArgb(0, 255, 65);
            btnPista.FlatAppearance.BorderSize = 1;
            btnPista.Click += BtnPista_Click;
            this.Controls.Add(btnPista);

            // Guardar Button
            btnGuardar = new Button
            {
                Text = LanguageManager.GetText("save_button"),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.Black,
                ForeColor = Color.FromArgb(0, 255, 65),
                Font = new Font("Consolas", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Size = new Size(95, 30),
                Location = new Point(this.Width - 215, 7),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            btnGuardar.FlatAppearance.BorderColor = Color.FromArgb(0, 255, 65);
            btnGuardar.FlatAppearance.BorderSize = 1;
            btnGuardar.Click += BtnGuardar_Click;
            this.Controls.Add(btnGuardar);

            // Timer Tick Initialization
            timer = new System.Windows.Forms.Timer();
            timer.Interval = 1000;
            timer.Tick += Timer_Tick;

            this.Resize += (s, e) => this.Invalidate();
        }

        public void Start()
        {
            ActualizarUI();
            timer.Start();
        }

        public void Stop()
        {
            timer.Stop();
        }

        private void Timer_Tick(object? sender, EventArgs e)
        {
            if (GameState.Instance.TiempoRestante > 0)
            {
                GameState.Instance.TiempoRestante--;
                GameState.Instance.Puntuacion = Math.Max(0, GameState.Instance.Puntuacion - 1);
                ActualizarUI();
            }
            else
            {
                timer.Stop();
                // Find parent form and trigger GameOver
                Form? parent = this.FindForm();
                if (parent is Forms.FormBase baseForm)
                {
                    baseForm.NavegarGameOver(LanguageManager.GetText("gameover_timeout_reason"));
                }
                else
                {
                    FormManager.ShowGameOver(LanguageManager.GetText("gameover_timeout_reason"));
                }
            }
        }

        private void ActualizarUI()
        {
            int minutos = GameState.Instance.TiempoRestante / 60;
            int segundos = GameState.Instance.TiempoRestante % 60;
            lblTimer.Text = $"{minutos:D2}:{segundos:D2}";
            lblScore.Text = $"PTS: {GameState.Instance.Puntuacion}";
            btnPista.Text = LanguageManager.GetText("pista_button");
            btnGuardar.Text = LanguageManager.GetText("save_button");

            // Update colors based on time thresholds
            if (GameState.Instance.TiempoRestante <= 60) // 1 minute
            {
                lblTimer.ForeColor = Color.Red;
            }
            else if (GameState.Instance.TiempoRestante <= 180) // 3 minutes
            {
                lblTimer.ForeColor = Color.Yellow;
            }
            else
            {
                lblTimer.ForeColor = Color.FromArgb(0, 255, 65);
            }

            // Force redraw of custom progress bar
            this.Invalidate();
        }

        private void BtnPista_Click(object? sender, EventArgs e)
        {
            if (GameState.Instance.PistasUsadas >= 3)
            {
                MessageBox.Show(LanguageManager.GetText("hint_limit"), LanguageManager.GetText("hint_limit_title"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string pista = ObtenPistaSala(salaNumero);
            GameState.Instance.PistasUsadas++;
            GameState.Instance.TiempoRestante = Math.Max(0, GameState.Instance.TiempoRestante - 120); // Penalty
            GameState.Instance.RegistrarPista(); // Deducts 500 points

            SoundManager.PlayAlarma();
            ActualizarUI();

            string title = string.Format(LanguageManager.GetText("hint_title"), GameState.Instance.PistasUsadas);
            MessageBox.Show(pista, title, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnGuardar_Click(object? sender, EventArgs e)
        {
            // Auto-detect current room from form hierarchy if not synced
            Form? parent = this.FindForm();
            if (parent is Forms.FormBase baseForm)
            {
                // We will ensure that when saving, we store the correct current room number
                // Since this panel is instantiated per room, we can trust the current room number
            }
            SaveManager.SaveGame();
            MessageBox.Show(LanguageManager.GetText("save_confirm"), LanguageManager.GetText("save_confirm_title"), MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private string ObtenPistaSala(int sala)
        {
            return sala switch
            {
                1 => LanguageManager.GetText("hint_room_1"),
                2 => LanguageManager.GetText("hint_room_2"),
                3 => LanguageManager.GetText("hint_room_3"),
                4 => LanguageManager.GetText("hint_room_4"),
                5 => LanguageManager.GetText("hint_room_5"),
                _ => LanguageManager.GetText("hint_default")
            };
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;

            // Draw clean top bar separation line
            using (Pen borderPen = new Pen(Color.FromArgb(40, 40, 40), 1))
            {
                g.DrawLine(borderPen, 0, this.Height - 1, this.Width, this.Height - 1);
            }

            // Custom Cyberpunk Progress Bar area
            int pbX = 250;
            int pbY = 12;
            int pbW = this.Width - pbX - 230;
            int pbH = 20;

            if (pbW <= 10) return;

            // Draw ProgressBar background
            using (SolidBrush bgBrush = new SolidBrush(Color.FromArgb(30, 30, 30)))
            {
                g.FillRectangle(bgBrush, pbX, pbY, pbW, pbH);
            }

            // Calculate progress percentage
            double percent = (double)GameState.Instance.TiempoRestante / 300.0;
            percent = Math.Clamp(percent, 0.0, 1.0);
            int currentW = (int)(pbW * percent);

            // Determine bar color
            Color barColor = Color.FromArgb(0, 255, 65); // Green
            if (GameState.Instance.TiempoRestante <= 60)
            {
                barColor = Color.Red;
            }
            else if (GameState.Instance.TiempoRestante <= 180)
            {
                barColor = Color.Yellow;
            }

            if (currentW > 0)
            {
                using (SolidBrush barBrush = new SolidBrush(barColor))
                {
                    g.FillRectangle(barBrush, pbX, pbY, currentW, pbH);
                }
            }

            // Draw outer neon border for progress bar
            using (Pen borderPen = new Pen(Color.FromArgb(80, barColor), 1))
            {
                g.DrawRectangle(borderPen, pbX, pbY, pbW, pbH);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                timer?.Stop();
                timer?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
