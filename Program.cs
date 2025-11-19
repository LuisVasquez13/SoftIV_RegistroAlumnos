using System;
using System.Windows.Forms;

namespace SoftIV_RegistroAlumnos // Nombre del espacio de nombres
{
    static class Program // Main principal de la aplicación
    {
        [STAThread]
        static void Main()
        {
            // Punto de entrada principal para la aplicación.
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }
    }
}
