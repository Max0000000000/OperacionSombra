using System;
using System.IO;
using System.Text.Json;

namespace OperacionSombra.Core
{
    public class SaveData
    {
        public string PlayerName { get; set; } = "";
        public int SalaActual { get; set; } = 0;
        public bool[] SalasCompletadas { get; set; } = new bool[5];
        public int TiempoRestante { get; set; } = 300;
        public int PistasUsadas { get; set; } = 0;
        public string ClaveTerminal { get; set; } = "";
        public string SecuenciaBotones { get; set; } = "";
        public string TablaCifrado { get; set; } = "";
        public int Puntuacion { get; set; } = 10000;
        public Language Idioma { get; set; } = Language.ES;
    }

    public static class SaveManager
    {
        private static readonly string SavePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "savegame.json");

        public static bool SaveGameExists()
        {
            return File.Exists(SavePath);
        }

        public static void SaveGame()
        {
            try
            {
                var data = new SaveData
                {
                    PlayerName = GameState.Instance.PlayerName,
                    SalaActual = GameState.Instance.SalaActual,
                    SalasCompletadas = GameState.Instance.SalasCompletadas,
                    TiempoRestante = GameState.Instance.TiempoRestante,
                    PistasUsadas = GameState.Instance.PistasUsadas,
                    ClaveTerminal = GameState.Instance.ClaveTerminal,
                    SecuenciaBotones = GameState.Instance.SecuenciaBotones,
                    TablaCifrado = GameState.Instance.TablaCifrado,
                    Puntuacion = GameState.Instance.Puntuacion,
                    Idioma = GameState.Instance.Idioma
                };

                string json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(SavePath, json);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error saving game: " + ex.Message);
            }
        }

        public static bool LoadGame()
        {
            try
            {
                if (!SaveGameExists()) return false;

                string json = File.ReadAllText(SavePath);
                var data = JsonSerializer.Deserialize<SaveData>(json);
                if (data == null) return false;

                GameState.Instance.PlayerName = data.PlayerName;
                GameState.Instance.SalaActual = data.SalaActual;
                Array.Copy(data.SalasCompletadas, GameState.Instance.SalasCompletadas, data.SalasCompletadas.Length);
                GameState.Instance.TiempoRestante = data.TiempoRestante;
                GameState.Instance.PistasUsadas = data.PistasUsadas;
                GameState.Instance.ClaveTerminal = data.ClaveTerminal;
                GameState.Instance.SecuenciaBotones = data.SecuenciaBotones;
                GameState.Instance.TablaCifrado = data.TablaCifrado;
                GameState.Instance.Puntuacion = data.Puntuacion;
                GameState.Instance.Idioma = data.Idioma;

                LanguageManager.CurrentLanguage = data.Idioma;
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error loading game: " + ex.Message);
                return false;
            }
        }
    }
}
