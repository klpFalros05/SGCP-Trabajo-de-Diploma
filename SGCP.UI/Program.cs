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
            if (!inicio.Exitoso && (inicio.Dato as string) == InicializadorBD_BLL.BaseDesactualizada)
            {
                // La base es de una versión anterior del sistema (sin seguridad ni auditoría)
                if (MessageBox.Show(inicio.MensajeCompleto() + Environment.NewLine + Environment.NewLine + "¿Desea recrearla con los datos de ejemplo? Se perderán los datos actuales.",
                        "SGCP", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    inicio = InicializadorBD_BLL.Recrear();
            }
            if (!inicio.Exitoso)
            {
                MessageBox.Show(inicio.MensajeCompleto(), "SGCP", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Retry significa que el usuario cerró sesión (o el visitante quiere ingresar) y hay que volver al login
            while (true)
            {
                DialogResult acceso;
                using (FrmLogin_UI login = new FrmLogin_UI())
                    acceso = login.ShowDialog();
                if (acceso != DialogResult.OK && acceso != DialogResult.Ignore)
                    return;

                Form principal;
                if (acceso == DialogResult.Ignore)
                    principal = new FrmPrincipalComprador_UI();
                else if (SesionActual_BLL.ObtenerInstancia().EsComprador())
                {
                    new CtrlCarrito_BLL().TransferirCarritoVisitante();
                    principal = new FrmPrincipalComprador_UI();
                }
                else
                    principal = new FrmPrincipalAdmin_UI();

                DialogResult resultado = principal.ShowDialog();
                principal.Dispose();
                if (resultado != DialogResult.Retry)
                {
                    if (SesionActual_BLL.ObtenerInstancia().EstaIniciada())
                        new AuthenticationService_BLL().Logout();
                    return;
                }
            }
        }
    }
}
