using System;
using System.Drawing;
using System.Windows.Forms;
using OperacionSombra.Core;

namespace OperacionSombra.Forms
{
    public class FormSala2 : FormBase
    {
        private Label lblNarrativa;
        private PictureBox[] picSources;
        private PictureBox[] picTargets;
        private Button btnVerificar;
        private Button btnContinuar;
        private Label lblInstruccionesHover;
        private Label lblEstado;
        
        private string[] correctOrder = { "B", "C", "A", "D" };
        private bool isOrderCorrect = false;
        private bool isHoverRevealed = false;
        private Rectangle hoverRect = new Rectangle(50, 45, 100, 25); // Coordinates inside Fragment D bounds
        private Point originalLocation;
        private System.Windows.Forms.Timer? shakeTimer;
        private int shakeTicks = 0;
        private Point dragStartPoint;

        public FormSala2()
        {
            this.ShowTimerPanel = true;

            // 1. Narrativa
            lblNarrativa = new Label
            {
                Text = LanguageManager.GetText("office_narrative"),
                Font = new Font("Segoe UI", 11F, FontStyle.Italic),
                ForeColor = Color.White,
                Location = new Point(50, 55),
                Size = new Size(700, 50),
                TextAlign = ContentAlignment.MiddleCenter,
                Tag = "Narrativa"
            };
            this.Controls.Add(lblNarrativa);

            // 2. PictureBoxes Origen (Fragmentos sueltos)
            picSources = new PictureBox[4];
            string[] initialTags = { "A", "C", "B", "D" }; // Mixed initially
            int sourceX = 60;
            int startY = 120;

            for (int i = 0; i < 4; i++)
            {
                picSources[i] = new PictureBox
                {
                    Size = new Size(220, 80),
                    Location = new Point(sourceX, startY + (i * 95)),
                    BorderStyle = BorderStyle.FixedSingle,
                    Tag = initialTags[i],
                    AllowDrop = true
                };
                picSources[i].Paint += Pic_Paint;
                picSources[i].MouseDown += Pic_MouseDown;
                picSources[i].MouseMove += PicSource_MouseMove;
                picSources[i].Click += Pic_Click;
                picSources[i].DragEnter += Pic_DragEnter;
                picSources[i].DragDrop += Pic_DragDrop;
                this.Controls.Add(picSources[i]);
            }

            // 3. PictureBoxes Destino (Zonas numeradas del 1 al 4)
            picTargets = new PictureBox[4];
            int targetX = 520;
            for (int i = 0; i < 4; i++)
            {
                picTargets[i] = new PictureBox
                {
                    Size = new Size(220, 80),
                    Location = new Point(targetX, startY + (i * 95)),
                    BorderStyle = BorderStyle.FixedSingle,
                    Tag = null, // Empty initially
                    AllowDrop = true
                };
                picTargets[i].Paint += Pic_Paint;
                picTargets[i].MouseDown += Pic_MouseDown;
                picTargets[i].Click += Pic_Click;
                picTargets[i].DragEnter += Pic_DragEnter;
                picTargets[i].DragDrop += Pic_DragDrop;
                picTargets[i].MouseMove += PicTarget_MouseMove;
                this.Controls.Add(picTargets[i]);
            }

            // 4. Botón Verificar
            btnVerificar = new Button
            {
                Text = LanguageManager.GetText("office_verify"),
                Size = new Size(180, 40),
                Location = new Point(310, 180)
            };
            btnVerificar.Click += BtnVerificar_Click;
            this.Controls.Add(btnVerificar);

            // 5. Label de Instrucciones Hover (oculto)
            lblInstruccionesHover = new Label
            {
                Text = LanguageManager.GetText("office_instruction_hover"),
                Font = new Font("Consolas", 10F, FontStyle.Bold),
                ForeColor = Color.Yellow,
                Location = new Point(310, 420),
                Size = new Size(200, 25),
                TextAlign = ContentAlignment.MiddleRight,
                Visible = false
            };
            this.Controls.Add(lblInstruccionesHover);

            // 6. Botón Continuar (oculto)
            btnContinuar = new Button
            {
                Text = LanguageManager.GetText("office_continue"),
                Size = new Size(180, 45),
                Location = new Point(310, 480),
                Visible = false
            };
            btnContinuar.Click += BtnContinuar_Click;
            this.Controls.Add(btnContinuar);

            // 7. Label Estado
            lblEstado = new Label
            {
                Text = LanguageManager.GetText("office_state_initial"),
                Font = new Font("Consolas", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 255, 65),
                Location = new Point(300, 120),
                Size = new Size(200, 55),
                TextAlign = ContentAlignment.TopCenter
            };
            this.Controls.Add(lblEstado);
        }

        protected override int ObtenerNumeroSalaActual() => 2;

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            originalLocation = this.Location;
        }

        private void Pic_MouseDown(object? sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                dragStartPoint = e.Location;
            }
        }

        private void PicSource_MouseMove(object? sender, MouseEventArgs e)
        {
            PictureBox? pic = sender as PictureBox;
            if (pic != null && pic.Tag != null && e.Button == MouseButtons.Left)
            {
                if (Math.Abs(e.X - dragStartPoint.X) > SystemInformation.DragSize.Width ||
                    Math.Abs(e.Y - dragStartPoint.Y) > SystemInformation.DragSize.Height)
                {
                    pic.DoDragDrop(pic, DragDropEffects.Move);
                }
            }
        }

        private void Pic_Click(object? sender, EventArgs e)
        {
            PictureBox? pic = sender as PictureBox;
            if (pic == null) return;

            string tag = pic.Tag?.ToString() ?? "";
            if (string.IsNullOrEmpty(tag)) return;

            bool isTarget = Array.IndexOf(picTargets, pic) >= 0;
            if (isTarget)
            {
                // Move back to source
                for (int i = 0; i < 4; i++)
                {
                    if (picSources[i].Tag == null)
                    {
                        picSources[i].Tag = tag;
                        pic.Tag = null;
                        picSources[i].Invalidate();
                        pic.Invalidate();
                        ResetVerificationState();
                        break;
                    }
                }
            }
            else
            {
                // Move to target
                for (int i = 0; i < 4; i++)
                {
                    if (picTargets[i].Tag == null)
                    {
                        picTargets[i].Tag = tag;
                        pic.Tag = null;
                        picTargets[i].Invalidate();
                        pic.Invalidate();
                        ResetVerificationState();
                        break;
                    }
                }
            }
        }

        private void ResetVerificationState()
        {
            isOrderCorrect = false;
            lblInstruccionesHover.Visible = false;
            isHoverRevealed = false;
            btnContinuar.Visible = false;
            picTargets[3].Invalidate();
        }


        private void Pic_DragEnter(object? sender, DragEventArgs e)
        {
            if (e.Data != null && e.Data.GetDataPresent(typeof(PictureBox)))
            {
                e.Effect = DragDropEffects.Move;
            }
            else
            {
                e.Effect = DragDropEffects.None;
            }
        }

        private void Pic_DragDrop(object? sender, DragEventArgs e)
        {
            PictureBox? target = sender as PictureBox;
            PictureBox? source = e.Data?.GetData(typeof(PictureBox)) as PictureBox;

            if (target != null && source != null && target != source)
            {
                // Swap Tags
                object? temp = target.Tag;
                target.Tag = source.Tag;
                source.Tag = temp;

                // Redraw
                target.Invalidate();
                source.Invalidate();
                
                ResetVerificationState();
            }
        }

        private void Pic_Paint(object? sender, PaintEventArgs e)
        {
            PictureBox? pic = sender as PictureBox;
            if (pic == null) return;

            Graphics g = e.Graphics;
            string tag = pic.Tag?.ToString() ?? "";

            // Check if it's a target slot with no item
            bool isTargetSlot = Array.IndexOf(picTargets, pic) >= 0;

            if (string.IsNullOrEmpty(tag))
            {
                // Empty target slot
                g.Clear(Color.FromArgb(20, 20, 20));
                using (Pen dashedPen = new Pen(Color.FromArgb(60, 60, 60), 2))
                {
                    dashedPen.DashPattern = new float[] { 4, 4 };
                    g.DrawRectangle(dashedPen, 2, 2, pic.Width - 4, pic.Height - 4);
                }

                if (isTargetSlot)
                {
                    int slotNum = Array.IndexOf(picTargets, pic) + 1;
                    using (Font font = new Font("Consolas", 14F, FontStyle.Bold))
                    {
                        TextRenderer.DrawText(g, $"RANURA {slotNum}", font, new Rectangle(0, 0, pic.Width, pic.Height), Color.FromArgb(60, 60, 60), TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                    }
                }
                return;
            }

            // Draw fragment contents
            g.Clear(Color.FromArgb(35, 35, 35));
            using (Pen borderPen = new Pen(Color.FromArgb(0, 255, 65), 1))
            {
                g.DrawRectangle(borderPen, 0, 0, pic.Width - 1, pic.Height - 1);
            }

            string line1 = "";
            string line2 = "";

            if (tag == "A")
            {
                line1 = LanguageManager.GetText("office_part_a_title");
                line2 = LanguageManager.GetText("office_part_a_text");
            }
            else if (tag == "B")
            {
                line1 = LanguageManager.GetText("office_part_b_title");
                line2 = LanguageManager.GetText("office_part_b_text");
            }
            else if (tag == "C")
            {
                line1 = LanguageManager.GetText("office_part_c_title");
                line2 = LanguageManager.GetText("office_part_c_text");
            }
            else if (tag == "D")
            {
                line1 = LanguageManager.GetText("office_part_d_title");
                line2 = LanguageManager.GetText("office_part_d_text");
            }

            using (Font fontTitle = new Font("Courier New", 9F, FontStyle.Bold))
            using (Font fontText = new Font("Courier New", 9F))
            {
                g.DrawString(line1, fontTitle, Brushes.White, 10, 15);
                g.DrawString(line2, fontText, Brushes.LightGray, 10, 45);
            }

            // Draw black sensor box on Fragment D
            if (tag == "D")
            {
                using (SolidBrush blackBrush = new SolidBrush(Color.Black))
                {
                    g.FillRectangle(blackBrush, hoverRect);
                }

                // If target slot 4 contains D, is verified correct and hovered
                if (isTargetSlot && Array.IndexOf(picTargets, pic) == 3 && isOrderCorrect)
                {
                    if (isHoverRevealed)
                    {
                        using (Font codeFont = new Font("Consolas", 10F, FontStyle.Bold))
                        {
                            TextRenderer.DrawText(g, "XOR", codeFont, hoverRect, Color.FromArgb(0, 255, 65), TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                        }
                    }
                    else
                    {
                        using (Pen sensorPen = new Pen(Color.Yellow, 1))
                        {
                            g.DrawRectangle(sensorPen, hoverRect);
                        }
                    }
                }
            }
        }

        private void PicTarget_MouseMove(object? sender, MouseEventArgs e)
        {
            PictureBox? pic = sender as PictureBox;
            if (pic == null) return;

            // Drag start detection
            if (e.Button == MouseButtons.Left && pic.Tag != null)
            {
                if (Math.Abs(e.X - dragStartPoint.X) > SystemInformation.DragSize.Width ||
                    Math.Abs(e.Y - dragStartPoint.Y) > SystemInformation.DragSize.Height)
                {
                    pic.DoDragDrop(pic, DragDropEffects.Move);
                    return;
                }
            }

            if (pic.Tag?.ToString() != "D" || !isOrderCorrect) return;

            // Check if mouse is over the black sensor box
            if (hoverRect.Contains(e.Location))
            {
                pic.Cursor = Cursors.Hand;
                if (!isHoverRevealed)
                {
                    isHoverRevealed = true;
                    GameState.Instance.ClaveTerminal = "XOR";
                    SoundManager.PlayExito();
                    lblEstado.Text = LanguageManager.GetText("office_revealed");
                    lblEstado.ForeColor = Color.FromArgb(0, 255, 65);
                    btnContinuar.Visible = true;
                    pic.Invalidate();
                }
            }
            else
            {
                pic.Cursor = Cursors.Default;
            }
        }

        private void BtnVerificar_Click(object? sender, EventArgs e)
        {
            bool match = true;
            for (int i = 0; i < 4; i++)
            {
                if (picTargets[i].Tag?.ToString() != correctOrder[i])
                {
                    match = false;
                    break;
                }
            }

            if (match)
            {
                isOrderCorrect = true;
                lblEstado.Text = LanguageManager.GetText("office_state_correct");
                lblEstado.ForeColor = Color.Yellow;
                lblInstruccionesHover.Visible = true;
                SoundManager.PlayExito();
                picTargets[3].Invalidate();
            }
            else
            {
                isOrderCorrect = false;
                lblEstado.Text = LanguageManager.GetText("office_state_incorrect");
                lblEstado.ForeColor = Color.Red;
                GameState.Instance.RegistrarError();
                SoundManager.PlayError();
                IniciarVibracion();
            }
        }

        private void IniciarVibracion()
        {
            shakeTicks = 0;
            shakeTimer = new System.Windows.Forms.Timer();
            shakeTimer.Interval = 30;
            shakeTimer.Tick += (s, ev) =>
            {
                shakeTicks++;
                if (shakeTicks % 2 == 0)
                {
                    this.Location = new Point(originalLocation.X + 4, originalLocation.Y);
                }
                else
                {
                    this.Location = new Point(originalLocation.X - 4, originalLocation.Y);
                }

                if (shakeTicks >= 15) // Shaking duration 450ms
                {
                    shakeTimer.Stop();
                    shakeTimer.Dispose();
                    this.Location = originalLocation; // Reset
                }
            };
            shakeTimer.Start();
        }

        private void BtnContinuar_Click(object? sender, EventArgs e)
        {
            NavegarASala(3);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                shakeTimer?.Stop();
                shakeTimer?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
