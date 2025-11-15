using Microsoft.VisualBasic.ApplicationServices;
using System.Linq;
using Models;
using FileHandler;
using LoginController;

namespace Login
{
    internal class Program
    {

        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Abrir el formulario específico
            Application.Run(new Form1());

        }
    }
}