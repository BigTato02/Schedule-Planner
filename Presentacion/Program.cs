using Entidades;
using Presentacion.Views;

namespace Presentacion
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Errores.Actual = new Errores();

            try
            {
                // To customize application configuration such as set high DPI settings or default font,
                // see https://aka.ms/applicationconfiguration.
                ApplicationConfiguration.Initialize();


                bool reiniciar = true;

                while (reiniciar)
                {
                    reiniciar = false;

                    using var login = new Login();
                    login.Show();

                    Application.Run();

                    if (login.InicioCorrecto)
                    {
                        using var menu = new MenuPrincipal();
                        menu.Show();

                        Application.Run();

                        reiniciar = menu.CierreSesion;

                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error de lanzamiento de aplicación", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}