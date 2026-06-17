using System;
using System.Drawing;
using System.Windows.Forms;
using OperacionSombra.Controls;
using OperacionSombra.Core;

namespace OperacionSombra.Forms
{
    public class FormBase : Form
    {
        protected TimerPanel? timerPanel;
        private bool showTimerPanel = true;

        public bool ShowTimerPanel
        {
            get => showTimerPanel;
            set => showTimerPanel = value;
        }

        public FormBase()
        {
            this.DoubleBuffered = true;
            this.KeyPreview = true;
            this.BackColor = Color.FromArgb(20, 20, 20); // Dark theme #1a1a1a / #0d0d0d
            this.ForeColor = Color.FromArgb(0, 255, 65);  // Neon green #00ff41
            this.Font = new Font("Segoe UI", 10F);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.ClientSize = new Size(800, 600);
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            if (showTimerPanel)
            {
                timerPanel = new TimerPanel();
                timerPanel.SalaNumero = ObtenerNumeroSalaActual();
                this.Controls.Add(timerPanel);
                timerPanel.Start();
            }

            // Apply style settings to all child controls dynamically
            StyleAllControls(this);

            // Opacity fade-in transition
            this.Opacity = 0;
            System.Windows.Forms.Timer fadeIn = new System.Windows.Forms.Timer();
            fadeIn.Interval = 15;
            fadeIn.Tick += (s, ev) =>
            {
                this.Opacity += 0.08;
                if (this.Opacity >= 1.0)
                {
                    this.Opacity = 1.0;
                    fadeIn.Stop();
                    fadeIn.Dispose();
                }
            };
            fadeIn.Start();
        }

        protected virtual int ObtenerNumeroSalaActual()
        {
            // Subclasses override this to return their room number
            return 1;
        }

        public void StyleAllControls(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                if (c == timerPanel) continue; // Skip styling the timer panel

                if (c is Button btn)
                {
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.BackColor = Color.Black;
                    btn.ForeColor = Color.FromArgb(0, 255, 65);
                    btn.FlatAppearance.BorderColor = Color.FromArgb(0, 255, 65);
                    btn.FlatAppearance.BorderSize = 1;
                    btn.Font = new Font("Consolas", 10F, FontStyle.Bold);
                    btn.Cursor = Cursors.Hand;

                    // Remove existing to avoid double-firing if styled multiple times
                    btn.MouseEnter -= Btn_MouseEnter;
                    btn.MouseEnter += Btn_MouseEnter;
                    btn.MouseLeave -= Btn_MouseLeave;
                    btn.MouseLeave += Btn_MouseLeave;
                }
                else if (c is TextBox txt)
                {
                    txt.BackColor = Color.Black;
                    txt.ForeColor = Color.FromArgb(0, 255, 65);
                    txt.BorderStyle = BorderStyle.FixedSingle;
                    txt.Font = new Font("Consolas", 10F);
                }
                else if (c is ComboBox cmb)
                {
                    cmb.BackColor = Color.Black;
                    cmb.ForeColor = Color.FromArgb(0, 255, 65);
                    cmb.FlatStyle = FlatStyle.Flat;
                    cmb.Font = new Font("Consolas", 10F);
                }
                else if (c is RichTextBox rtf)
                {
                    rtf.BackColor = Color.Black;
                    rtf.ForeColor = Color.FromArgb(0, 255, 65);
                    rtf.BorderStyle = BorderStyle.FixedSingle;
                    rtf.Font = new Font("Consolas", 10F);
                }
                else if (c is Label lbl)
                {
                    if (lbl.Tag?.ToString() == "Narrativa")
                    {
                        lbl.Font = new Font("Segoe UI", 11F, FontStyle.Italic);
                        lbl.ForeColor = Color.White;
                    }
                    else
                    {
                        lbl.Font = new Font("Consolas", 10F);
                        lbl.ForeColor = Color.FromArgb(0, 255, 65);
                    }
                }

                if (c.HasChildren)
                {
                    StyleAllControls(c);
                }
            }
        }

        public void NavegarASala(int numero)
        {
            timerPanel?.Stop();

            // Opacity fade-out transition (300ms = 20 ticks of 15ms)
            System.Windows.Forms.Timer fadeOut = new System.Windows.Forms.Timer();
            fadeOut.Interval = 15;
            fadeOut.Tick += (s, ev) =>
            {
                this.Opacity -= 0.08;
                if (this.Opacity <= 0)
                {
                    fadeOut.Stop();
                    fadeOut.Dispose();
                    FormManager.IrASala(numero);
                }
            };
            fadeOut.Start();
        }

        public void NavegarGameOver(string razon)
        {
            timerPanel?.Stop();

            System.Windows.Forms.Timer fadeOut = new System.Windows.Forms.Timer();
            fadeOut.Interval = 15;
            fadeOut.Tick += (s, ev) =>
            {
                this.Opacity -= 0.08;
                if (this.Opacity <= 0)
                {
                    fadeOut.Stop();
                    fadeOut.Dispose();
                    FormManager.ShowGameOver(razon);
                }
            };
            fadeOut.Start();
        }

        private void Btn_MouseEnter(object? sender, EventArgs e)
        {
            if (sender is Button btn && btn.Enabled)
            {
                btn.BackColor = Color.FromArgb(0, 60, 15);
                btn.ForeColor = Color.White;
                btn.FlatAppearance.BorderColor = Color.White;
            }
        }

        private void Btn_MouseLeave(object? sender, EventArgs e)
        {
            if (sender is Button btn)
            {
                btn.BackColor = Color.Black;
                btn.ForeColor = Color.FromArgb(0, 255, 65);
                btn.FlatAppearance.BorderColor = Color.FromArgb(0, 255, 65);
            }
        }
    }
}
