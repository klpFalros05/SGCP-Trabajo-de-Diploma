using System.Globalization;
using SGCP.BE;
using SGCP.BLL;

namespace SGCP.UI
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            CultureInfo cultura = new CultureInfo("es-AR");
            CultureInfo.DefaultThreadCurrentCulture = cultura;
            CultureInfo.DefaultThreadCurrentUICulture = cultura;
            Thread.CurrentThread.CurrentCulture = cultura;
            Thread.CurrentThread.CurrentUICulture = cultura;
            ApplicationConfiguration.Initialize();

            ResultadoOperacion inicio = InicializadorBD_BLL.Inicializar();
            if (!inicio.Exitoso)
            {
                MessageBox.Show(inicio.MensajeCompleto(), "SGCP", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Retry significa que el usuario cerró sesión y hay que volver al login
            while (true)
            {
                using (FrmLogin_UI login = new FrmLogin_UI())
                {
                    if (login.ShowDialog() != DialogResult.OK)
                        return;
                }

                Form principal;
                if (SesionActual_BLL.ObtenerInstancia().EsAdministrador())
                    principal = new FrmPrincipalAdmin_UI();
                else
                    principal = new FrmPrincipalComprador_UI();

                DialogResult resultado = principal.ShowDialog();
                principal.Dispose();
                if (resultado != DialogResult.Retry)
                    return;
            }
        }
    }
}
