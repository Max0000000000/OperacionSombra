using System;
using System.Windows.Forms;
using OperacionSombra.Core;

namespace OperacionSombra
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new EscapeRoomContext());
        }
    }
}