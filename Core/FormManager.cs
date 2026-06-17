using System;
using System.Windows.Forms;
using OperacionSombra.Forms;

namespace OperacionSombra.Core
{
    public static class FormManager
    {
        public static EscapeRoomContext? Context { get; set; }

        public static void IrASala(int numero)
        {
            if (Context == null) return;

            // Mark previous room as completed if applicable
            if (numero > 1 && numero <= 6)
            {
                GameState.Instance.SalasCompletadas[numero - 2] = true;
            }

            if (numero >= 1 && numero <= 5)
            {
                GameState.Instance.SalaActual = numero;
                SaveManager.SaveGame();
            }

            FormBase nextForm = numero switch
            {
                0 => new FormPrincipal(),
                1 => new FormSala1(),
                2 => new FormSala2(),
                3 => new FormSala3(),
                4 => new FormSala4(),
                5 => new FormSala5(),
                6 => new FormVictoria(),
                _ => new FormPrincipal()
            };

            Context.CambiarForm(nextForm);
        }

        public static void ShowGameOver(string razon)
        {
            if (Context == null) return;
            Context.CambiarForm(new FormGameOver(razon));
        }
    }

    public class EscapeRoomContext : ApplicationContext
    {
        public EscapeRoomContext()
        {
            FormManager.Context = this;
            // Start with the main screen
            this.MainForm = new FormPrincipal();
            this.MainForm.Show();
        }

        public void CambiarForm(Form nextForm)
        {
            Form? oldForm = this.MainForm;
            this.MainForm = nextForm;
            nextForm.Show();
            
            if (oldForm != null)
            {
                oldForm.Hide();
                oldForm.Close();
            }
        }
    }
}
