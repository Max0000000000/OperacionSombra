using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using OperacionSombra.Core;

namespace OperacionSombra.Forms
{
    public class FormSala3 : FormBase
    {
        private Label lblNarrativa;
        private RichTextBox rtfTerminal;
        private TextBox txtInput;
        private Button btnEjecutar;
        private Button btnContinuar;
        private Label lblRastreo;

        private System.Windows.Forms.Timer? roomTimer;
        private System.Windows.Forms.Timer? trackingTimer;
        private System.Windows.Forms.Timer? typewriterTimer;

        private int secondsInRoom = 0;
        private int trackingTimeLeft = 90;
        private bool isTrackingActive = false;
        private bool isConnected = false;

        private Queue<char> typewriterQueue = new Queue<char>();
        private StringBuilder currentOutput = new StringBuilder();

        public FormSala3()
        {
            this.ShowTimerPanel = true;

            // 1. Narrativa
            lblNarrativa = new Label
            {
                Text = LanguageManager.GetText("servers_narrative"),
                Font = new Font("Segoe UI", 11F, FontStyle.Italic),
                ForeColor = Color.White,
                Location = new Point(50, 55),
                Size = new Size(700, 45),
                TextAlign = ContentAlignment.MiddleCenter,
                Tag = "Narrativa"
            };
            this.Controls.Add(lblNarrativa);

            // 2. RichTextBox Terminal
            rtfTerminal = new RichTextBox
            {
                Location = new Point(50, 110),
                Size = new Size(700, 290),
                ReadOnly = true,
                BackColor = Color.Black,
                ForeColor = Color.FromArgb(0, 255, 65),
                Font = new Font("Consolas", 11F),
                BorderStyle = BorderStyle.FixedSingle
            };
            this.Controls.Add(rtfTerminal);

            // 2b. Panel de comandos directos para facilitar la jugabilidad
            FlowLayoutPanel pnlComandos = new FlowLayoutPanel
            {
                Location = new Point(50, 410),
                Size = new Size(700, 40),
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false
            };

            Button btnHelp = new Button { Text = LanguageManager.GetText("servers_btn_help"), Width = 90, Height = 30 };
            btnHelp.Click += (s, ev) => EjecutarComandoTexto("help");

            Button btnScan = new Button { Text = LanguageManager.GetText("servers_btn_scan"), Width = 110, Height = 30 };
            btnScan.Click += (s, ev) => EjecutarComandoTexto("scan");

            Button btnConnect = new Button { Text = LanguageManager.GetText("servers_btn_connect"), Width = 230, Height = 30 };
            btnConnect.Click += (s, ev) => EjecutarComandoTexto("connect SERVIDOR_ALPHA");

            Button btnInject = new Button { Text = LanguageManager.GetText("servers_btn_inject"), Width = 230, Height = 30 };
            btnInject.Click += (s, ev) => {
                string clave = GameState.Instance.ClaveTerminal;
                if (string.IsNullOrEmpty(clave)) clave = "XOR";
                EjecutarComandoTexto("inject " + clave);
            };

            pnlComandos.Controls.Add(btnHelp);
            pnlComandos.Controls.Add(btnScan);
            pnlComandos.Controls.Add(btnConnect);
            pnlComandos.Controls.Add(btnInject);
            this.Controls.Add(pnlComandos);

            // 3. Label Rastreo (oculto al inicio)
            lblRastreo = new Label
            {
                Text = "",
                Font = new Font("Consolas", 10F, FontStyle.Bold),
                ForeColor = Color.Yellow,
                Location = new Point(50, 460),
                Size = new Size(700, 30),
                TextAlign = ContentAlignment.MiddleCenter,
                Visible = false
            };
            this.Controls.Add(lblRastreo);

            // 4. Input TextBox
            txtInput = new TextBox
            {
                Location = new Point(50, 500),
                Size = new Size(580, 30),
                BackColor = Color.Black,
                ForeColor = Color.FromArgb(0, 255, 65),
                Font = new Font("Consolas", 12F),
                BorderStyle = BorderStyle.FixedSingle
            };
            txtInput.KeyDown += TxtInput_KeyDown;
            this.Controls.Add(txtInput);

            // 5. Botón Ejecutar
            btnEjecutar = new Button
            {
                Text = LanguageManager.GetText("servers_execute"),
                Location = new Point(640, 500),
                Size = new Size(110, 30)
            };
            btnEjecutar.Click += BtnEjecutar_Click;
            this.Controls.Add(btnEjecutar);

            // 6. Botón Continuar (oculto)
            btnContinuar = new Button
            {
                Text = LanguageManager.GetText("servers_continue"),
                Location = new Point(290, 455),
                Size = new Size(220, 40),
                Visible = false
            };
            btnContinuar.Click += BtnContinuar_Click;
            this.Controls.Add(btnContinuar);
        }

        protected override int ObtenerNumeroSalaActual() => 3;

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            // Print Terminal Welcome Screen
            PrintTerminalLine("==========================================================");
            PrintTerminalLine("OPERACIÓN SOMBRA Terminal CLI v2.05a - SERVIDOR ALPHA");
            PrintTerminalLine("==========================================================");
            PrintTerminalLine(LanguageManager.GetText("servers_cli_welcome"));
            PrintTerminalLine("");
            Prompt();

            // Start roomTimer to check when 30 seconds pass
            roomTimer = new System.Windows.Forms.Timer();
            roomTimer.Interval = 1000;
            roomTimer.Tick += RoomTimer_Tick;
            roomTimer.Start();
        }

        private void Prompt()
        {
            rtfTerminal.AppendText("admin@shadow_node:~$ ");
            rtfTerminal.ScrollToCaret();
            txtInput.Focus();
        }

        private void PrintTerminalLine(string text)
        {
            rtfTerminal.AppendText(text + Environment.NewLine);
            rtfTerminal.ScrollToCaret();
        }

        private void TxtInput_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true; // Prevents ding sound
                EjecutarComando();
            }
        }

        private void BtnEjecutar_Click(object? sender, EventArgs e)
        {
            EjecutarComando();
        }

        private void EjecutarComando()
        {
            if (typewriterTimer != null && typewriterTimer.Enabled) return; // Ignore input while printing logs

            string command = txtInput.Text.Trim();
            txtInput.Clear();

            if (string.IsNullOrEmpty(command)) return;

            // Echo command to terminal
            PrintTerminalLine(command);

            string commandLower = command.ToLower();

            if (commandLower == "help")
            {
                PrintTerminalLine(LanguageManager.GetText("servers_cli_help_out"));
            }
            else if (commandLower == "scan")
            {
                PrintTerminalLine(LanguageManager.GetText("servers_cli_scan_out"));
                SoundManager.PlayAmbiente();
            }
            else if (commandLower.StartsWith("connect "))
            {
                string target = command.Substring(8).Trim().ToUpper();
                if (target == "SERVIDOR_ALPHA" || target == "2")
                {
                    isConnected = true;
                    PrintTerminalLine(LanguageManager.GetText("servers_cli_connect_success"));
                }
                else
                {
                    PrintTerminalLine(string.Format(LanguageManager.GetText("servers_cli_connect_error"), target));
                    GameState.Instance.RegistrarError();
                    SoundManager.PlayError();
                }
            }
            else if (commandLower.StartsWith("inject "))
            {
                string key = command.Substring(7).Trim();
                if (!isConnected)
                {
                    PrintTerminalLine(LanguageManager.GetText("servers_cli_inject_no_connection"));
                }
                else
                {
                    if (key.ToUpper() == GameState.Instance.ClaveTerminal.ToUpper() && GameState.Instance.ClaveTerminal == "XOR")
                    {
                        PrintTerminalLine(LanguageManager.GetText("servers_cli_inject_success"));
                        
                        txtInput.Enabled = false;
                        btnEjecutar.Enabled = false;

                        // Start Typewriter Logs Extraction
                        StartTypewriterLogs();
                    }
                    else
                    {
                        PrintTerminalLine(string.Format(LanguageManager.GetText("servers_cli_inject_error"), key));
                        GameState.Instance.RegistrarError();
                        SoundManager.PlayError();
                    }
                }
            }
            else
            {
                PrintTerminalLine(string.Format(LanguageManager.GetText("servers_cli_unknown_command"), command));
            }

            if (txtInput.Enabled)
            {
                Prompt();
            }
        }

        private void EjecutarComandoTexto(string cmd)
        {
            txtInput.Text = cmd;
            EjecutarComando();
        }

        private void RoomTimer_Tick(object? sender, EventArgs e)
        {
            secondsInRoom++;
            if (secondsInRoom >= 30 && !isTrackingActive)
            {
                isTrackingActive = true;
                lblRastreo.Visible = true;
                lblRastreo.ForeColor = Color.Red;
                lblRastreo.Text = LanguageManager.GetText("servers_tracking_warn");
                SoundManager.PlayAlarma();

                trackingTimer = new System.Windows.Forms.Timer();
                trackingTimer.Interval = 1000;
                trackingTimer.Tick += TrackingTimer_Tick;
                trackingTimer.Start();
            }
        }

        private void TrackingTimer_Tick(object? sender, EventArgs e)
        {
            if (trackingTimeLeft > 0)
            {
                trackingTimeLeft--;
                lblRastreo.Text = string.Format(LanguageManager.GetText("servers_tracking_alert"), trackingTimeLeft);
                if (trackingTimeLeft <= 10)
                {
                    SoundManager.PlayError();
                }
            }
            else
            {
                // Penalty hits
                SoundManager.PlayAlarma();
                GameState.Instance.TiempoRestante = Math.Max(0, GameState.Instance.TiempoRestante - 180);
                MessageBox.Show(LanguageManager.GetText("servers_firewall_intrusion"), LanguageManager.GetText("servers_intrusion_title"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                
                // Reset tracker to pressure them again
                trackingTimeLeft = 90;
            }
        }

        private void StartTypewriterLogs()
        {
            string logText = 
                "CONNECTING TO ROOT NODE SYSTEM STACK...\n" +
                "DOWNLOADING DATABASEREGISTERS...\n" +
                "  [########################################] 100%\n" +
                "DECRYPTING LOG SECTORS (Algorithm: Caesar Shift -3)...\n" +
                "ANALYZING SECURITY OVERRIDES...\n" +
                "--------------------------------------------------\n" +
                "SYSTEM LOG ENTRY #9024: USER root BYPASSED CONTROL PANEL\n" +
                "SYSTEM LOG ENTRY #9025: INJECTED PROTOCOL \"PHANTOM\"\n" +
                "SYSTEM LOG ENTRY #9026: SEC_SEQUENCE=142536\n" +
                "SYSTEM LOG ENTRY #9027: SYSTEM DISCONNECTED SAFELY\n" +
                "--------------------------------------------------\n" +
                "EXTRACTED DATA LOGGED SUCCESSFULLY.\n" +
                LanguageManager.GetText("servers_cli_log_text") + "\n\n";

            GameState.Instance.SecuenciaBotones = "142536";

            foreach (char c in logText)
            {
                typewriterQueue.Enqueue(c);
            }

            typewriterTimer = new System.Windows.Forms.Timer();
            typewriterTimer.Interval = 10;
            typewriterTimer.Tick += TypewriterTimer_Tick;
            typewriterTimer.Start();
        }

        private void TypewriterTimer_Tick(object? sender, EventArgs e)
        {
            if (typewriterQueue.Count > 0)
            {
                char c = typewriterQueue.Dequeue();
                rtfTerminal.AppendText(c.ToString());
                rtfTerminal.ScrollToCaret();
                if (c == '\n')
                {
                    SoundManager.PlayExito(); // little click feedback
                }
            }
            else
            {
                typewriterTimer?.Stop();
                typewriterTimer?.Dispose();
                trackingTimer?.Stop();
                trackingTimer?.Dispose();
                roomTimer?.Stop();
                roomTimer?.Dispose();

                lblRastreo.ForeColor = Color.FromArgb(0, 255, 65);
                lblRastreo.Text = LanguageManager.GetText("servers_cli_extracted_alert");
                btnContinuar.Visible = true;
                SoundManager.PlayExito();
            }
        }

        private void BtnContinuar_Click(object? sender, EventArgs e)
        {
            NavegarASala(4);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                roomTimer?.Stop();
                roomTimer?.Dispose();
                trackingTimer?.Stop();
                trackingTimer?.Dispose();
                typewriterTimer?.Stop();
                typewriterTimer?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
