using System;
using System.Drawing;
using System.Windows.Forms;
using OperacionSombra.Core;

namespace OperacionSombra.Forms
{
    public class FormPrincipal : FormBase
    {
        private Label lblTitulo;
        private Label lblNarrative;
        private Label lblNombreLabel;
        private TextBox txtNombre;
        private Label lblIdiomaLabel;
        private ComboBox cmbIdioma;
        private Button btnIniciar;
        private Button btnCargar;
        private System.Windows.Forms.Timer? animationTimer;

        public FormPrincipal()
        {
            this.ShowTimerPanel = false; // Do not show TimerPanel on start screen

            // Set up form components
            lblTitulo = new Label
            {
                Font = new Font("Consolas", 28F, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 255, 65),
                Location = new Point(50, 40),
                Size = new Size(700, 60),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            };

            lblNarrative = new Label
            {
                Font = new Font("Segoe UI", 11F, FontStyle.Italic),
                ForeColor = Color.White,
                Location = new Point(100, 110),
                Size = new Size(600, 110),
                TextAlign = ContentAlignment.TopCenter,
                Tag = "Narrativa",
                BackColor = Color.Transparent
            };

            // Player name input
            lblNombreLabel = new Label
            {
                Font = new Font("Consolas", 11F, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 255, 65),
                Location = new Point(150, 240),
                Size = new Size(180, 30),
                TextAlign = ContentAlignment.MiddleRight,
                BackColor = Color.Transparent
            };

            txtNombre = new TextBox
            {
                Font = new Font("Consolas", 12F),
                Location = new Point(340, 240),
                Size = new Size(310, 30),
                BackColor = Color.Black,
                ForeColor = Color.FromArgb(0, 255, 65),
                BorderStyle = BorderStyle.FixedSingle,
                MaxLength = 25
            };
            txtNombre.TextChanged += TxtNombre_TextChanged;

            // Language Selector
            lblIdiomaLabel = new Label
            {
                Font = new Font("Consolas", 11F, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 255, 65),
                Location = new Point(150, 290),
                Size = new Size(180, 30),
                TextAlign = ContentAlignment.MiddleRight,
                BackColor = Color.Transparent
            };

            cmbIdioma = new ComboBox
            {
                Font = new Font("Consolas", 11F),
                Location = new Point(340, 290),
                Size = new Size(310, 30),
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Color.Black,
                ForeColor = Color.FromArgb(0, 255, 65),
                FlatStyle = FlatStyle.Flat
            };
            cmbIdioma.Items.AddRange(new string[] {
                "Español",
                "English",
                "Português",
                "Français",
                "Italiano",
                "Deutsch",
                "日本語",
                "Русский"
            });
            cmbIdioma.SelectedIndex = (int)LanguageManager.CurrentLanguage;
            cmbIdioma.SelectedIndexChanged += CmbIdioma_SelectedIndexChanged;

            // Buttons Iniciar & Cargar
            btnIniciar = new Button
            {
                Font = new Font("Consolas", 12F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.Black,
                ForeColor = Color.FromArgb(0, 255, 65),
                Cursor = Cursors.Hand,
                Size = new Size(240, 45),
                Location = new Point(150, 360),
                Enabled = false
            };
            btnIniciar.FlatAppearance.BorderColor = Color.FromArgb(0, 255, 65);
            btnIniciar.FlatAppearance.BorderSize = 1;
            btnIniciar.Click += BtnIniciar_Click;

            btnCargar = new Button
            {
                Font = new Font("Consolas", 12F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.Black,
                ForeColor = Color.FromArgb(0, 255, 65),
                Cursor = Cursors.Hand,
                Size = new Size(240, 45),
                Location = new Point(410, 360)
            };
            btnCargar.FlatAppearance.BorderColor = Color.FromArgb(0, 255, 65);
            btnCargar.FlatAppearance.BorderSize = 1;
            btnCargar.Enabled = SaveManager.SaveGameExists();
            btnCargar.Click += BtnCargar_Click;

            this.Controls.Add(lblTitulo);
            this.Controls.Add(lblNarrative);
            this.Controls.Add(lblNombreLabel);
            this.Controls.Add(txtNombre);
            this.Controls.Add(lblIdiomaLabel);
            this.Controls.Add(cmbIdioma);
            this.Controls.Add(btnIniciar);
            this.Controls.Add(btnCargar);

            // Translate fields initially
            ActualizarTextosLocalizados();

            // Animation loop at 20 FPS
            animationTimer = new System.Windows.Forms.Timer();
            animationTimer.Interval = 50;
            animationTimer.Tick += (s, e) => this.Invalidate();
            animationTimer.Start();
        }

        private void ActualizarTextosLocalizados()
        {
            lblTitulo.Text = LanguageManager.GetText("app_title").ToUpper();
            lblNarrative.Text = LanguageManager.GetText("narrative_intro");
            lblNombreLabel.Text = LanguageManager.GetText("player_name_label");
            lblIdiomaLabel.Text = LanguageManager.GetText("language_label");
            btnIniciar.Text = LanguageManager.GetText("play_button");
            btnCargar.Text = LanguageManager.GetText("load_button");
        }

        private void TxtNombre_TextChanged(object? sender, EventArgs e)
        {
            btnIniciar.Enabled = !string.IsNullOrWhiteSpace(txtNombre.Text);
        }

        private void CmbIdioma_SelectedIndexChanged(object? sender, EventArgs e)
        {
            LanguageManager.CurrentLanguage = (Language)cmbIdioma.SelectedIndex;
            ActualizarTextosLocalizados();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            SoundManager.PlayAmbiente(); // Start ambient drone
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            int w = this.ClientSize.Width;
            int h = this.ClientSize.Height;

            // 1. Draw a faint green tech grid
            using (Pen gridPen = new Pen(Color.FromArgb(12, 0, 255, 65), 1))
            {
                for (int x = 0; x < w; x += 40)
                    g.DrawLine(gridPen, x, 0, x, h);
                for (int y = 0; y < h; y += 40)
                    g.DrawLine(gridPen, 0, y, w, y);
            }

            // 2. Draw radar target scopes centered at bottom center
            int cx = w / 2;
            int cy = h - 30;

            using (Pen radarPen = new Pen(Color.FromArgb(25, 0, 255, 65), 1))
            {
                g.DrawEllipse(radarPen, cx - 100, cy - 100, 200, 200);
                g.DrawEllipse(radarPen, cx - 200, cy - 200, 400, 400);
                g.DrawEllipse(radarPen, cx - 300, cy - 300, 600, 600);
                g.DrawLine(radarPen, cx - 340, cy, cx + 340, cy);
                g.DrawLine(radarPen, cx, cy - 340, cx, cy);
            }

            // 3. Draw sweeping radar line
            double sweepAngle = (Environment.TickCount / 500.0) % Math.PI; // sweep bottom 180 degrees
            double angleRad = Math.PI + sweepAngle;
            int lx = cx + (int)(300 * Math.Cos(angleRad));
            int ly = cy + (int)(300 * Math.Sin(angleRad));

            using (Pen sweepPen = new Pen(Color.FromArgb(80, 0, 255, 65), 2))
            {
                g.DrawLine(sweepPen, cx, cy, lx, ly);
            }

            // 4. Pulsing radar circle
            int pulseRadius = (Environment.TickCount / 10) % 300;
            int alpha = Math.Clamp(255 - (pulseRadius * 255 / 300), 0, 255);
            using (Pen pulsePen = new Pen(Color.FromArgb(alpha / 5, 0, 255, 65), 2))
            {
                g.DrawEllipse(pulsePen, cx - pulseRadius, cy - pulseRadius, pulseRadius * 2, pulseRadius * 2);
            }
        }

        private void BtnIniciar_Click(object? sender, EventArgs e)
        {
            animationTimer?.Stop();
            GameState.Instance.Reiniciar(); // Reset state
            GameState.Instance.PlayerName = txtNombre.Text.Trim();
            GameState.Instance.Idioma = LanguageManager.CurrentLanguage;
            GameState.Instance.SalaActual = 1;
            SaveManager.SaveGame(); // Auto-save

            SoundManager.PlayExito();
            NavegarASala(1); // Go to Sala 1
        }

        private void BtnCargar_Click(object? sender, EventArgs e)
        {
            if (SaveManager.LoadGame())
            {
                animationTimer?.Stop();
                SoundManager.PlayExito();
                int targetRoom = GameState.Instance.SalaActual;
                if (targetRoom < 1) targetRoom = 1;
                if (targetRoom > 6) targetRoom = 6;
                NavegarASala(targetRoom);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                animationTimer?.Stop();
                animationTimer?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
