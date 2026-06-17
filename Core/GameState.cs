using System;
using System.Collections.Generic;

namespace OperacionSombra.Core
{
    public class GameState
    {
        public static GameState Instance { get; } = new GameState();

        public bool[] SalasCompletadas { get; } = new bool[5];
        public List<string> Inventario { get; } = new List<string>();
        public int TiempoRestante { get; set; } = 300; // 5 minutos en segundos
        public int PistasUsadas { get; set; } = 0;
        public string ClaveTerminal { get; set; } = ""; // se llena en sala 2
        public string SecuenciaBotones { get; set; } = ""; // se llena en sala 3
        public string TablaCifrado { get; set; } = ""; // se llena en sala 1
        public string PlayerName { get; set; } = "";
        public int Puntuacion { get; set; } = 10000;
        public Language Idioma { get; set; } = Language.ES;
        public int SalaActual { get; set; } = 0;

        private GameState() { }

        public void Reiniciar()
        {
            Array.Clear(SalasCompletadas, 0, SalasCompletadas.Length);
            Inventario.Clear();
            TiempoRestante = 300;
            PistasUsadas = 0;
            ClaveTerminal = "";
            SecuenciaBotones = "";
            TablaCifrado = "";
            PlayerName = "";
            Puntuacion = 10000;
            SalaActual = 0;
        }

        public void RegistrarError()
        {
            Puntuacion = Math.Max(0, Puntuacion - 200);
        }

        public void RegistrarPista()
        {
            Puntuacion = Math.Max(0, Puntuacion - 500);
        }
    }
}
