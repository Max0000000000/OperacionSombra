using System;
using System.Drawing;
using System.Windows.Forms;
using OperacionSombra.Core;

namespace OperacionSombra.Forms
{
    public class FormSala1 : FormBase
    {
        private Label lblNarrativa;
        private PictureBox picCuadro;
        private Label lblMorse;
        private Label lblMorseTable;
        private TextBox[] txtCodigo;
        private Button btnVerificar;
        private Label lblEstado;
        private System.Windows.Forms.Timer? transitionTimer;
        private int animationTicks = 0;

        public FormSala1()
        {
            this.ShowTimerPanel = true;

            // 1. Narrativa
            lblNarrativa = new Label
            {
                Text = LanguageManager.GetText("reception_narrative"),
                Font = new Font("Segoe UI", 11F, FontStyle.Italic),
                ForeColor = Color.White,
                Location = new Point(50, 60),
                Size = new Size(700, 50),
                TextAlign = ContentAlignment.MiddleCenter,
                Tag = "Narrativa"
            };
            this.Controls.Add(lblNarrativa);

            // 2. PictureBox Cuadro
            picCuadro = new PictureBox
            {
                Size = new Size(300, 200),
                Location = new Point(250, 120),
                BorderStyle = BorderStyle.FixedSingle,
                Cursor = Cursors.Hand
            };
            picCuadro.Paint += PicCuadro_Paint;
            picCuadro.Click += PicCuadro_Click;
            this.Controls.Add(picCuadro);

            // 3. Labels de Morse (ocultos al inicio)
            lblMorse = new Label
            {
                Text = "...  ---  ..-  .-.", // SOUR
                Font = new Font("Consolas", 18F, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 255, 65),
                Location = new Point(150, 335),
                Size = new Size(500, 30),
                TextAlign = ContentAlignment.MiddleCenter,
                Visible = false
            };
            this.Controls.Add(lblMorse);

            lblMorseTable = new Label
            {
                Text = "S: ...   O: ---   U: ..-   R: .-.",
                Font = new Font("Consolas", 10F),
                ForeColor = Color.LightGray,
                Location = new Point(150, 370),
                Size = new Size(500, 25),
                TextAlign = ContentAlignment.MiddleCenter,
                Visible = false
            };
            this.Controls.Add(lblMorseTable);

            // 4. TextBoxes para el código (4 campos de 1 carácter)
            txtCodigo = new TextBox[4];
            int startX = 300;
            for (int i = 0; i < 4; i++)
            {
                txtCodigo[i] = new TextBox
                {
                    MaxLength = 1,
                    Font = new Font("Consolas", 16F, FontStyle.Bold),
                    Size = new Size(40, 40),
                    Location = new Point(startX + (i * 50), 410),
                    TextAlign = HorizontalAlignment.Center
                };
                txtCodigo[i].KeyPress += TxtKeyPress_AutoAdvance;
                this.Controls.Add(txtCodigo[i]);
            }

            // 5. Botón de Verificar
            btnVerificar = new Button
            {
                Text = LanguageManager.GetText("morse_verify"),
                Size = new Size(180, 40),
                Location = new Point(310, 470)
            };
            btnVerificar.Click += BtnVerificar_Click;
            this.Controls.Add(btnVerificar);

            // 6. Label de Estado
            lblEstado = new Label
            {
                Text = "",
                Font = new Font("Consolas", 11F),
                ForeColor = Color.Red,
                Location = new Point(150, 520),
                Size = new Size(500, 25),
                TextAlign = ContentAlignment.MiddleCenter
            };
            this.Controls.Add(lblEstado);
        }

        protected override int ObtenerNumeroSalaActual() => 1;

        private void PicCuadro_Paint(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            // Draw a cool abstract visual representation of the painting
            using (SolidBrush darkBrush = new SolidBrush(Color.FromArgb(30, 20, 20)))
            {
                g.FillRectangle(darkBrush, 0, 0, picCuadro.Width, picCuadro.Height);
            }

            // Draw abstract painting circles and lines
            using (Pen redPen = new Pen(Color.FromArgb(200, 50, 50), 3))
            {
                g.DrawEllipse(redPen, 40, 30, 80, 80);
            }
            using (Pen greenPen = new Pen(Color.FromArgb(0, 255, 65), 2))
            {
                g.DrawRectangle(greenPen, 160, 50, 90, 70);
                g.DrawLine(greenPen, 20, 150, 280, 150);
            }

            // Draw frame border
            using (Pen goldPen = new Pen(Color.FromArgb(212, 175, 55), 5))
            {
                g.DrawRectangle(goldPen, 0, 0, picCuadro.Width, picCuadro.Height);
            }

            // Plaque
            using (SolidBrush goldBrush = new SolidBrush(Color.FromArgb(212, 175, 55)))
            {
                g.FillRectangle(goldBrush, 110, 170, 80, 20);
            }
            using (Font plaqueFont = new Font("Consolas", 8F, FontStyle.Bold))
            {
                TextRenderer.DrawText(g, "C. MORSE", plaqueFont, new Rectangle(110, 170, 80, 20), Color.Black, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }
        }

        private void PicCuadro_Click(object? sender, EventArgs e)
        {
            lblMorse.Visible = true;
            lblMorseTable.Visible = true;
            SoundManager.PlayExito();
            lblEstado.Text = LanguageManager.GetText("morse_discovered");
            lblEstado.ForeColor = Color.Yellow;
        }

        private void TxtKeyPress_AutoAdvance(object? sender, KeyPressEventArgs e)
        {
            TextBox? current = sender as TextBox;
            if (current == null) return;

            // If user enters a letter, advance to next TextBox
            if (char.IsLetter(e.KeyChar))
            {
                current.Text = e.KeyChar.ToString().ToUpper();
                e.Handled = true;

                int idx = Array.IndexOf(txtCodigo, current);
                if (idx < 3)
                {
                    txtCodigo[idx + 1].Focus();
                }
            }
        }

        private void BtnVerificar_Click(object? sender, EventArgs e)
        {
            string codigoIngresado = "";
            foreach (var txt in txtCodigo)
            {
                codigoIngresado += txt.Text;
            }

            if (codigoIngresado == "SOUR")
            {
                GameState.Instance.TablaCifrado = "CLAVE_CAESAR_3";
                lblEstado.ForeColor = Color.FromArgb(0, 255, 65);
                lblEstado.Text = LanguageManager.GetText("morse_correct");
                SoundManager.PlayExito();

                btnVerificar.Enabled = false;

                // Animación verde y espera de 2 segundos antes de cambiar
                animationTicks = 0;
                transitionTimer = new System.Windows.Forms.Timer();
                transitionTimer.Interval = 250;
                transitionTimer.Tick += (s, ev) =>
                {
                    animationTicks++;
                    if (animationTicks % 2 == 0)
                    {
                        this.BackColor = Color.FromArgb(0, 40, 10); // Green glow
                    }
                    else
                    {
                        this.BackColor = Color.FromArgb(20, 20, 20); // Normal dark
                    }

                    if (animationTicks >= 8) // After 2 seconds (8 ticks of 250ms)
                    {
                        transitionTimer.Stop();
                        transitionTimer.Dispose();
                        NavegarASala(2);
                    }
                };
                transitionTimer.Start();
            }
            else
            {
                lblEstado.ForeColor = Color.Red;
                lblEstado.Text = LanguageManager.GetText("morse_incorrect");
                GameState.Instance.RegistrarError(); // Subtract 200 points
                SoundManager.PlayError();
                foreach (var txt in txtCodigo)
                {
                    txt.Clear();
                }
                txtCodigo[0].Focus();
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                transitionTimer?.Stop();
                transitionTimer?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
