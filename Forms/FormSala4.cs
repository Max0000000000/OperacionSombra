using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using OperacionSombra.Core;

namespace OperacionSombra.Forms
{
    public class FormSala4 : FormBase
    {
        private Label lblNarrativa;
        private Panel pnlCables;
        private Panel pnlBotones;
        private Button[] btnSequence;
        private Label lblSecuenciaIngresada;
        private Label lblEstado;

        // Cable Drawing Data
        private Point[] leftConnectors = { new Point(40, 50), new Point(40, 150), new Point(40, 250) };
        private Color[] leftColors = { Color.Red, Color.Blue, Color.Green };
        private Point[] rightPorts = { new Point(360, 50), new Point(360, 150), new Point(360, 250) };
        private string[] rightLabels = { "A", "B", "C" };

        // Active connections: index represents left connector, value represents right port index (-1 if none)
        private int[] connections = { -1, -1, -1 }; 

        private bool isDrawingCable = false;
        private int activeStartConnectorIndex = -1;
        private Point currentMousePoint;
        private int selectedLeftConnectorIndex = -1;
        private Point dragStartPoint;

        private bool cablesCompleted = false;
        private bool isFlashingWhite = false;
        private int flashTicks = 0;
        private System.Windows.Forms.Timer? flashTimer;

        // Button Sequence Data
        private string enteredSequence = "";
        private string targetSequence = "142536";

        public FormSala4()
        {
            this.ShowTimerPanel = true;

            // 1. Narrativa
            lblNarrativa = new Label
            {
                Text = LanguageManager.GetText("control_narrative"),
                Font = new Font("Segoe UI", 11F, FontStyle.Italic),
                ForeColor = Color.White,
                Location = new Point(50, 55),
                Size = new Size(700, 45),
                TextAlign = ContentAlignment.MiddleCenter,
                Tag = "Narrativa"
            };
            this.Controls.Add(lblNarrativa);

            // 2. Panel Izquierdo: Cables (400x300px)
            pnlCables = new Panel
            {
                Location = new Point(50, 115),
                Size = new Size(400, 310),
                BackColor = Color.FromArgb(15, 15, 15),
                BorderStyle = BorderStyle.FixedSingle
            };
            pnlCables.Paint += PnlCables_Paint;
            pnlCables.MouseDown += PnlCables_MouseDown;
            pnlCables.MouseMove += PnlCables_MouseMove;
            pnlCables.MouseUp += PnlCables_MouseUp;
            this.Controls.Add(pnlCables);

            // 3. Panel Derecho: Botonera y Labels
            pnlBotones = new Panel
            {
                Location = new Point(470, 115),
                Size = new Size(280, 310),
                BackColor = Color.FromArgb(15, 15, 15),
                BorderStyle = BorderStyle.FixedSingle
            };
            this.Controls.Add(pnlBotones);

            lblSecuenciaIngresada = new Label
            {
                Text = string.Format(LanguageManager.GetText("control_sequence_label"), ""),
                Font = new Font("Consolas", 12F, FontStyle.Bold),
                ForeColor = Color.Yellow,
                Location = new Point(10, 15),
                Size = new Size(260, 30),
                TextAlign = ContentAlignment.MiddleLeft
            };
            pnlBotones.Controls.Add(lblSecuenciaIngresada);

            // 6 Buttons in a 2x3 grid
            btnSequence = new Button[6];
            int btnW = 70;
            int btnH = 50;
            int startX = 20;
            int startY = 60;

            for (int i = 0; i < 6; i++)
            {
                int btnNum = i + 1;
                int row = i / 3;
                int col = i % 3;

                btnSequence[i] = new Button
                {
                    Text = btnNum.ToString(),
                    Font = new Font("Consolas", 14F, FontStyle.Bold),
                    Size = new Size(btnW, btnH),
                    Location = new Point(startX + (col * 85), startY + (row * 65)),
                    Enabled = false // Disabled until cables are connected
                };
                btnSequence[i].Click += BtnSequence_Click;
                pnlBotones.Controls.Add(btnSequence[i]);
            }

            // Lock indicator label
            Label lblLock = new Label
            {
                Text = LanguageManager.GetText("control_lock"),
                Font = new Font("Consolas", 8F),
                ForeColor = Color.Red,
                Location = new Point(10, 190),
                Size = new Size(260, 20),
                TextAlign = ContentAlignment.MiddleCenter,
                Name = "lblLock"
            };
            pnlBotones.Controls.Add(lblLock);

            // 4. Label de Estado
            lblEstado = new Label
            {
                Text = LanguageManager.GetText("control_state_initial"),
                Font = new Font("Consolas", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 255, 65),
                Location = new Point(50, 440),
                Size = new Size(700, 30),
                TextAlign = ContentAlignment.MiddleCenter
            };
            this.Controls.Add(lblEstado);
        }

        protected override int ObtenerNumeroSalaActual() => 4;

        private void PnlCables_Paint(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            // Draw left connectors (circles)
            for (int i = 0; i < 3; i++)
            {
                using (SolidBrush brush = new SolidBrush(leftColors[i]))
                {
                    g.FillEllipse(brush, leftConnectors[i].X - 10, leftConnectors[i].Y - 10, 20, 20);
                }

                // If selected, draw yellow halo
                if (selectedLeftConnectorIndex == i)
                {
                    using (Pen selectPen = new Pen(Color.Yellow, 2.5f))
                    {
                        g.DrawEllipse(selectPen, leftConnectors[i].X - 14, leftConnectors[i].Y - 14, 28, 28);
                    }
                }
                else
                {
                    using (Pen borderPen = new Pen(Color.White, 1.5f))
                    {
                        g.DrawEllipse(borderPen, leftConnectors[i].X - 10, leftConnectors[i].Y - 10, 20, 20);
                    }
                }
            }

            // Draw right ports (boxes with labels)
            // Port A (index 0) = Blue, Port B (index 1) = Green, Port C (index 2) = Red
            Color[] targetColors = { Color.Blue, Color.Green, Color.Red };

            for (int i = 0; i < 3; i++)
            {
                using (SolidBrush brush = new SolidBrush(Color.FromArgb(40, 40, 40)))
                {
                    g.FillRectangle(brush, rightPorts[i].X - 12, rightPorts[i].Y - 12, 24, 24);
                }

                // Draw neon color-coded halo for port guidance
                using (Pen targetPen = new Pen(targetColors[i], 2))
                {
                    g.DrawRectangle(targetPen, rightPorts[i].X - 14, rightPorts[i].Y - 14, 28, 28);
                }

                using (Font font = new Font("Consolas", 10F, FontStyle.Bold))
                {
                    TextRenderer.DrawText(g, rightLabels[i], font, 
                        new Rectangle(rightPorts[i].X - 12, rightPorts[i].Y - 12, 24, 24), 
                        Color.White, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                }
            }

            // Draw completed connections
            for (int i = 0; i < 3; i++)
            {
                int targetIdx = connections[i];
                if (targetIdx != -1)
                {
                    Color cableColor = isFlashingWhite ? Color.White : leftColors[i];
                    using (Pen cablePen = new Pen(cableColor, 4))
                    {
                        g.DrawLine(cablePen, leftConnectors[i], rightPorts[targetIdx]);
                    }
                }
            }

            // Draw temporary line while dragging
            if (isDrawingCable && activeStartConnectorIndex != -1)
            {
                using (Pen tempPen = new Pen(leftColors[activeStartConnectorIndex], 3))
                {
                    tempPen.DashStyle = System.Drawing.Drawing2D.DashStyle.Dot;
                    g.DrawLine(tempPen, leftConnectors[activeStartConnectorIndex], currentMousePoint);
                }
            }
        }

        private void PnlCables_MouseDown(object? sender, MouseEventArgs e)
        {
            if (cablesCompleted) return;

            dragStartPoint = e.Location;

            // Check if clicked close to a left connector
            for (int i = 0; i < 3; i++)
            {
                double dist = Math.Sqrt(Math.Pow(e.X - leftConnectors[i].X, 2) + Math.Pow(e.Y - leftConnectors[i].Y, 2));
                if (dist < 15)
                {
                    isDrawingCable = true;
                    activeStartConnectorIndex = i;
                    currentMousePoint = e.Location;
                    pnlCables.Invalidate();
                    return;
                }
            }

            // Check if clicked close to a right port (for click-to-connect selection)
            for (int i = 0; i < 3; i++)
            {
                double dist = Math.Sqrt(Math.Pow(e.X - rightPorts[i].X, 2) + Math.Pow(e.Y - rightPorts[i].Y, 2));
                if (dist < 20)
                {
                    if (selectedLeftConnectorIndex != -1)
                    {
                        // Remove any existing connection sharing this target port
                        for (int j = 0; j < 3; j++)
                        {
                            if (connections[j] == i)
                            {
                                connections[j] = -1;
                            }
                        }

                        connections[selectedLeftConnectorIndex] = i;
                        selectedLeftConnectorIndex = -1;
                        SoundManager.PlayExito();
                        pnlCables.Invalidate();

                        // Verify if all cables are connected correctly
                        if (connections[0] == 2 && connections[1] == 0 && connections[2] == 1)
                        {
                            IniciarFlashing();
                        }
                    }
                    return;
                }
            }

            // Clicked elsewhere, reset selection
            selectedLeftConnectorIndex = -1;
            pnlCables.Invalidate();
        }

        private void PnlCables_MouseMove(object? sender, MouseEventArgs e)
        {
            if (isDrawingCable)
            {
                currentMousePoint = e.Location;
                pnlCables.Invalidate();
            }
        }

        private void PnlCables_MouseUp(object? sender, MouseEventArgs e)
        {
            if (!isDrawingCable) return;

            isDrawingCable = false;
            bool connected = false;

            double dragDist = Math.Sqrt(Math.Pow(e.X - dragStartPoint.X, 2) + Math.Pow(e.Y - dragStartPoint.Y, 2));
            bool isClickOnly = dragDist < 8;

            if (isClickOnly)
            {
                // Treat as select left connector
                selectedLeftConnectorIndex = activeStartConnectorIndex;
                SoundManager.PlayExito();
            }
            else
            {
                // Drag-and-drop: check if released close to a right port
                for (int i = 0; i < 3; i++)
                {
                    double dist = Math.Sqrt(Math.Pow(e.X - rightPorts[i].X, 2) + Math.Pow(e.Y - rightPorts[i].Y, 2));
                    if (dist < 20)
                    {
                        // Remove any existing connection sharing this target port
                        for (int j = 0; j < 3; j++)
                        {
                            if (connections[j] == i)
                            {
                                connections[j] = -1;
                            }
                        }

                        // Save new connection
                        connections[activeStartConnectorIndex] = i;
                        connected = true;
                        selectedLeftConnectorIndex = -1; // Reset selection on drag success
                        SoundManager.PlayExito();
                        break;
                    }
                }

                if (!connected)
                {
                    // Clear connection if dropped in empty space
                    connections[activeStartConnectorIndex] = -1;
                }
            }

            pnlCables.Invalidate();

            // Verify if all cables are connected correctly
            // Rojo(0) -> C(2) | Azul(1) -> A(0) | Verde(2) -> B(1)
            if (connections[0] == 2 && connections[1] == 0 && connections[2] == 1)
            {
                IniciarFlashing();
            }
        }

        private void IniciarFlashing()
        {
            cablesCompleted = true;
            flashTicks = 0;
            flashTimer = new System.Windows.Forms.Timer();
            flashTimer.Interval = 150;
            flashTimer.Tick += (s, ev) =>
            {
                flashTicks++;
                isFlashingWhite = !isFlashingWhite;
                pnlCables.Invalidate();

                if (flashTicks >= 6) // Flash white 3 times (6 ticks)
                {
                    flashTimer.Stop();
                    flashTimer.Dispose();
                    isFlashingWhite = false;
                    pnlCables.Invalidate();

                    // Enable buttons
                    foreach (var btn in btnSequence)
                    {
                        btn.Enabled = true;
                    }

                    Control? lockLbl = pnlBotones.Controls["lblLock"];
                    if (lockLbl != null)
                    {
                        lockLbl.Text = LanguageManager.GetText("control_unlock");
                        lockLbl.ForeColor = Color.FromArgb(0, 255, 65);
                    }

                    lblEstado.Text = LanguageManager.GetText("control_cables_connected");
                    lblEstado.ForeColor = Color.Yellow;
                    SoundManager.PlayExito();
                }
            };
            flashTimer.Start();
        }

        private void BtnSequence_Click(object? sender, EventArgs e)
        {
            Button? btn = sender as Button;
            if (btn == null || !cablesCompleted) return;

            string key = btn.Text;
            enteredSequence += key;

            // Check if entered prefix matches target sequence prefix
            if (targetSequence.StartsWith(enteredSequence))
            {
                lblSecuenciaIngresada.Text = string.Format(LanguageManager.GetText("control_sequence_label"), string.Join(" ", enteredSequence.ToCharArray()));
                SoundManager.PlayExito();

                if (enteredSequence == targetSequence)
                {
                    lblEstado.Text = LanguageManager.GetText("control_code_accepted");
                    lblEstado.ForeColor = Color.FromArgb(0, 255, 65);
                    SoundManager.PlayExito();

                    // Lock everything and navigate to Room 5
                    foreach (var b in btnSequence) b.Enabled = false;

                    System.Windows.Forms.Timer wait = new System.Windows.Forms.Timer();
                    wait.Interval = 1500;
                    wait.Tick += (s, ev) =>
                    {
                        wait.Stop();
                        wait.Dispose();
                        NavegarASala(5);
                    };
                    wait.Start();
                }
            }
            else
            {
                // Error sound and reset
                SoundManager.PlayError();
                GameState.Instance.RegistrarError();
                enteredSequence = "";
                lblSecuenciaIngresada.Text = string.Format(LanguageManager.GetText("control_sequence_label"), "ERROR");
                
                System.Windows.Forms.Timer resetTimer = new System.Windows.Forms.Timer();
                resetTimer.Interval = 1000;
                resetTimer.Tick += (s, ev) =>
                {
                    resetTimer.Stop();
                    resetTimer.Dispose();
                    if (enteredSequence == "")
                    {
                        lblSecuenciaIngresada.Text = string.Format(LanguageManager.GetText("control_sequence_label"), "");
                    }
                };
                resetTimer.Start();
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                flashTimer?.Stop();
                flashTimer?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
