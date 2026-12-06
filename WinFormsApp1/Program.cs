using WinFormsApp1.Presentacion;
using WinFormsApp1.Tools;

namespace WinFormsApp1
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            string tipoArchivo = Configuration.ReadConfi();
            if (string.IsNullOrEmpty(tipoArchivo))
            {
                using (FrmTipoArchivo frmFormato = new FrmTipoArchivo())
                {
                    if (frmFormato.ShowDialog() != DialogResult.OK)
                        return;
                    tipoArchivo = frmFormato.tipoArchivo;
                     Configuration.AdapterArchiver(Configuration.TipoArchivo(frmFormato.tipoArchivo));
                    Configuration.SaveConfi(tipoArchivo);
                }
            }



            using var login = new FrmInicioSeccion();
            if (login.ShowDialog() != DialogResult.OK)
                return;
            
            Application.Run(new Principal(login.Actual!));
        }
    }
}