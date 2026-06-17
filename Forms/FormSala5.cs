using System;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;
using OperacionSombra.Core;

namespace OperacionSombra.Forms
{
    public class FormSala5 : FormBase
    {
        private Label lblNarrativa;
        private Panel pnlGrid;
        private PictureBox[] picTiles;
        private Label lblCountdown;
        private Label lblInstrucciones;
        private Button btnVerificar;
        private TextBox txtCodigo;
        private Button btnAbrir;
        private Label lblEstado;

        private Bitmap[] originalTiles = new Bitmap[9];
        private System.Windows.Forms.Timer? roomCountdownTimer;
        private int secondsLeft = 300;
        private bool isPuzzleSolved = false;
        private int selectedTileIndex = -1;
        private Point dragStartPoint;

        public FormSala5()
        {
            this.ShowTimerPanel = true;

            // 1. Narrativa
            lblNarrativa = new Label
            {
                Text = LanguageManager.GetText("vault_narrative"),
                Font = new Font("Segoe UI", 11F, FontStyle.Italic),
                ForeColor = Color.White,
                Location = new Point(50, 55),
                Size = new Size(700, 45),
                TextAlign = ContentAlignment.MiddleCenter,
                Tag = "Narrativa"
            };
            this.Controls.Add(lblNarrativa);

            // 2. Panel 3x3 Grid
            pnlGrid = new Panel
            {
                Location = new Point(50, 110),
                Size = new Size(364, 364),
                BackColor = Color.FromArgb(30, 30, 30),
                BorderStyle = BorderStyle.FixedSingle
            };
            this.Controls.Add(pnlGrid);

            // Generate tiles
            GenerarPuzzleTiles();

            // Instantiate 3x3 PictureBoxes
            picTiles = new PictureBox[9];
            List<int> shuffledIndices = ObtenShuffledIndices();

            for (int i = 0; i < 9; i++)
            {
                int row = i / 3;
                int col = i % 3;
                int originalIdx = shuffledIndices[i];

                picTiles[i] = new PictureBox
                {
                    Size = new Size(120, 120),
                    Location = new Point(col * 121, row * 121),
                    BorderStyle = BorderStyle.None,
                    Image = originalTiles[originalIdx],
                    Tag = originalIdx, // Saves original tile index
                    AllowDrop = true,
                    Cursor = Cursors.Hand
                };
                picTiles[i].MouseDown += PicTile_MouseDown;
                picTiles[i].MouseMove += PicTile_MouseMove;
                picTiles[i].Click += PicTile_Click;
                picTiles[i].Paint += PicTile_Paint;
                picTiles[i].DragEnter += PicTile_DragEnter;
                picTiles[i].DragDrop += PicTile_DragDrop;
                pnlGrid.Controls.Add(picTiles[i]);
            }

            // 3. Countdown Label
            lblCountdown = new Label
            {
                Text = "300",
                Font = new Font("Consolas", 48F, FontStyle.Bold),
                ForeColor = Color.Red,
                Location = new Point(480, 110),
                Size = new Size(240, 70),
                TextAlign = ContentAlignment.MiddleCenter
            };
            this.Controls.Add(lblCountdown);

            // 4. Instrucciones
            lblInstrucciones = new Label
            {
                Text = string.Format(LanguageManager.GetText("vault_timer_label"), secondsLeft) + "\n" + LanguageManager.GetText("vault_instructions"),
                Font = new Font("Consolas", 9F, FontStyle.Bold),
                ForeColor = Color.Yellow,
                Location = new Point(460, 185),
                Size = new Size(280, 45),
                TextAlign = ContentAlignment.TopCenter
            };
            this.Controls.Add(lblInstrucciones);

            // 5. Botón Verificar
            btnVerificar = new Button
            {
                Text = LanguageManager.GetText("vault_verify"),
                Size = new Size(180, 35),
                Location = new Point(510, 240)
            };
            btnVerificar.Click += BtnVerificar_Click;
            this.Controls.Add(btnVerificar);

            // 6. TextBox Código
            txtCodigo = new TextBox
            {
                Size = new Size(180, 35),
                Location = new Point(510, 290),
                Font = new Font("Consolas", 14F, FontStyle.Bold),
                TextAlign = HorizontalAlignment.Center,
                CharacterCasing = CharacterCasing.Upper,
                MaxLength = 10,
                PlaceholderText = LanguageManager.GetText("vault_code_placeholder")
            };
            this.Controls.Add(txtCodigo);

            // 7. Botón Abrir Bóveda
            btnAbrir = new Button
            {
                Text = LanguageManager.GetText("vault_open_btn"),
                Size = new Size(180, 40),
                Location = new Point(510, 340)
            };
            btnAbrir.Click += BtnAbrir_Click;
            this.Controls.Add(btnAbrir);

            // 8. Label Estado
            lblEstado = new Label
            {
                Text = "",
                Font = new Font("Consolas", 10F, FontStyle.Bold),
                ForeColor = Color.Red,
                Location = new Point(460, 395),
                Size = new Size(280, 45),
                TextAlign = ContentAlignment.TopCenter
            };
            this.Controls.Add(lblEstado);

            // 9. Caesar Shift Helper Guide Label
            Label lblHelper = new Label
            {
                Text = LanguageManager.GetText("vault_helper_guide"),
                Font = new Font("Consolas", 9F),
                ForeColor = Color.Cyan,
                Location = new Point(460, 450),
                Size = new Size(280, 110),
                TextAlign = ContentAlignment.MiddleCenter,
                BorderStyle = BorderStyle.FixedSingle
            };
            this.Controls.Add(lblHelper);
        }

        protected override int ObtenerNumeroSalaActual() => 5;

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            // Start 300 second countdown
            roomCountdownTimer = new System.Windows.Forms.Timer();
            roomCountdownTimer.Interval = 1000;
            roomCountdownTimer.Tick += RoomCountdownTimer_Tick;
            roomCountdownTimer.Start();
        }

        private void GenerarPuzzleTiles()
        {
            // Generate base bitmap
            Bitmap fullBmp = new Bitmap(360, 360);
            using (Graphics g = Graphics.FromImage(fullBmp))
            {
                g.Clear(Color.FromArgb(10, 10, 10));

                // Draw techy matrix grid
                using (Pen pen = new Pen(Color.FromArgb(40, 0, 255, 65), 1))
                {
                    for (int x = 0; x < 360; x += 30) g.DrawLine(pen, x, 0, x, 360);
                    for (int y = 0; y < 360; y += 30) g.DrawLine(pen, 0, y, 360, y);
                }

                // Draw neon outer box
                using (Pen borderPen = new Pen(Color.FromArgb(0, 255, 65), 4))
                {
                    g.DrawRectangle(borderPen, 2, 2, 356, 356);
                }

                // Draw texts
                using (Font titleFont = new Font("Consolas", 14F, FontStyle.Bold))
                using (Font codeFont = new Font("Consolas", 24F, FontStyle.Bold))
                using (Font smallFont = new Font("Consolas", 9F))
                {
                    g.DrawString("SYSTEM SHUTDOWN ACTIVATED", titleFont, Brushes.Red, 45, 50);
                    g.DrawString("CÓDIGO DE EXTRACCIÓN:", titleFont, Brushes.White, 55, 140);
                    g.DrawString("SKDQWRP", codeFont, Brushes.Cyan, 110, 200);
                    g.DrawString("CAESAR SHIFT DETECTED (+3)", smallFont, Brushes.Yellow, 85, 290);
                }
            }

            // Slice full bitmap into 9 pieces
            for (int i = 0; i < 9; i++)
            {
                int row = i / 3;
                int col = i % 3;
                originalTiles[i] = new Bitmap(120, 120);
                using (Graphics g = Graphics.FromImage(originalTiles[i]))
                {
                    g.DrawImage(fullBmp, new Rectangle(0, 0, 120, 120), new Rectangle(col * 120, row * 120, 120, 120), GraphicsUnit.Pixel);
                }
            }

            fullBmp.Dispose();
        }

        private List<int> ObtenShuffledIndices()
        {
            List<int> list = new List<int> { 0, 1, 2, 3, 4, 5, 6, 7, 8 };
            Random rnd = new Random();

            // Shuffle until it is not in correct order
            bool isSorted = true;
            while (isSorted)
            {
                for (int i = list.Count - 1; i > 0; i--)
                {
                    int k = rnd.Next(i + 1);
                    int value = list[k];
                    list[k] = list[i];
                    list[i] = value;
                }

                isSorted = true;
                for (int i = 0; i < list.Count; i++)
                {
                    if (list[i] != i)
                    {
                        isSorted = false;
                        break;
                    }
                }
            }
            return list;
        }

        private void PicTile_MouseDown(object? sender, MouseEventArgs e)
        {
            if (isPuzzleSolved) return;
            if (e.Button == MouseButtons.Left)
            {
                dragStartPoint = e.Location;
            }
        }

        private void PicTile_MouseMove(object? sender, MouseEventArgs e)
        {
            PictureBox? pic = sender as PictureBox;
            if (pic != null && !isPuzzleSolved && e.Button == MouseButtons.Left)
            {
                if (Math.Abs(e.X - dragStartPoint.X) > SystemInformation.DragSize.Width ||
                    Math.Abs(e.Y - dragStartPoint.Y) > SystemInformation.DragSize.Height)
                {
                    pic.DoDragDrop(pic, DragDropEffects.Move);
                }
            }
        }

        private void PicTile_Click(object? sender, EventArgs e)
        {
            if (isPuzzleSolved) return;
            PictureBox? pic = sender as PictureBox;
            if (pic == null) return;

            int clickedIdx = Array.IndexOf(picTiles, pic);
            if (clickedIdx == -1) return;

            if (selectedTileIndex == -1)
            {
                // Select first tile
                selectedTileIndex = clickedIdx;
                pic.Invalidate();
                SoundManager.PlayExito();
            }
            else if (selectedTileIndex == clickedIdx)
            {
                // Deselect
                selectedTileIndex = -1;
                pic.Invalidate();
                SoundManager.PlayExito();
            }
            else
            {
                // Swap selected and clicked tiles
                PictureBox prevPic = picTiles[selectedTileIndex];

                Image? tempImg = pic.Image;
                pic.Image = prevPic.Image;
                prevPic.Image = tempImg;

                object? tempTag = pic.Tag;
                pic.Tag = prevPic.Tag;
                prevPic.Tag = tempTag;

                selectedTileIndex = -1;

                prevPic.Invalidate();
                pic.Invalidate();
                SoundManager.PlayExito();
            }
        }

        private void PicTile_Paint(object? sender, PaintEventArgs e)
        {
            PictureBox? pic = sender as PictureBox;
            if (pic == null) return;

            int idx = Array.IndexOf(picTiles, pic);
            if (idx != -1 && selectedTileIndex == idx)
            {
                using (Pen yellowPen = new Pen(Color.Yellow, 4))
                {
                    e.Graphics.DrawRectangle(yellowPen, 0, 0, pic.Width - 1, pic.Height - 1);
                }
            }
        }


        private void PicTile_DragEnter(object? sender, DragEventArgs e)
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

        private void PicTile_DragDrop(object? sender, DragEventArgs e)
        {
            PictureBox? target = sender as PictureBox;
            PictureBox? source = e.Data?.GetData(typeof(PictureBox)) as PictureBox;

            if (target != null && source != null && target != source)
            {
                // Swap Image
                Image? tempImg = target.Image;
                target.Image = source.Image;
                source.Image = tempImg;

                // Swap Tag
                object? tempTag = target.Tag;
                target.Tag = source.Tag;
                source.Tag = tempTag;

                selectedTileIndex = -1; // Reset selection if drag-drop succeeds
                target.Invalidate();
                source.Invalidate();
                SoundManager.PlayExito();
            }
        }

        private void RoomCountdownTimer_Tick(object? sender, EventArgs e)
        {
            if (secondsLeft > 0)
            {
                secondsLeft--;
                lblCountdown.Text = secondsLeft.ToString();
                if (isPuzzleSolved)
                {
                    lblInstrucciones.Text = LanguageManager.GetText("vault_solved_state");
                }
                else
                {
                    lblInstrucciones.Text = string.Format(LanguageManager.GetText("vault_timer_label"), secondsLeft) + "\n" + LanguageManager.GetText("vault_instructions");
                }
                if (secondsLeft <= 10)
                {
                    lblCountdown.ForeColor = Color.DarkRed;
                    SoundManager.PlayAlarma();
                }
            }
            else
            {
                roomCountdownTimer?.Stop();
                NavegarGameOver(LanguageManager.GetText("vault_gameover_reason"));
            }
        }

        private void BtnVerificar_Click(object? sender, EventArgs e)
        {
            bool solved = true;
            for (int i = 0; i < 9; i++)
            {
                if (picTiles[i].Tag is not int tagVal || tagVal != i)
                {
                    solved = false;
                    break;
                }
            }

            if (solved)
            {
                isPuzzleSolved = true;
                lblInstrucciones.Text = LanguageManager.GetText("vault_solved_state");
                lblInstrucciones.ForeColor = Color.FromArgb(0, 255, 65);
                lblEstado.Text = LanguageManager.GetText("vault_code_readable");
                lblEstado.ForeColor = Color.Yellow;
                SoundManager.PlayExito();

                // Highlight picturebox edges
                foreach (var pic in picTiles)
                {
                    pic.BorderStyle = BorderStyle.FixedSingle;
                }
            }
            else
            {
                lblEstado.Text = LanguageManager.GetText("vault_unaligned_state");
                lblEstado.ForeColor = Color.Red;
                SoundManager.PlayError();
            }
        }

        private void BtnAbrir_Click(object? sender, EventArgs e)
        {
            if (!isPuzzleSolved)
            {
                MessageBox.Show(LanguageManager.GetText("vault_warning_unresolved"), LanguageManager.GetText("vault_warning_unresolved_title"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string input = txtCodigo.Text.Trim().ToUpper();

            if (input == "PHANTOM")
            {
                roomCountdownTimer?.Stop();
                timerPanel?.Stop();

                lblEstado.ForeColor = Color.FromArgb(0, 255, 65);
                lblEstado.Text = LanguageManager.GetText("vault_open_state");
                SoundManager.PlayExito();

                btnAbrir.Enabled = false;
                txtCodigo.Enabled = false;

                // Wait 2 seconds and navigate to Victory Screen
                System.Windows.Forms.Timer wait = new System.Windows.Forms.Timer();
                wait.Interval = 2000;
                wait.Tick += (s, ev) =>
                {
                    wait.Stop();
                    wait.Dispose();
                    NavegarASala(6); // 6 is Victory Screen
                };
                wait.Start();
            }
            else
            {
                lblEstado.ForeColor = Color.Red;
                lblEstado.Text = LanguageManager.GetText("vault_incorrect_code");
                GameState.Instance.RegistrarError();
                SoundManager.PlayError();
                txtCodigo.Clear();
                txtCodigo.Focus();
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                roomCountdownTimer?.Stop();
                roomCountdownTimer?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
