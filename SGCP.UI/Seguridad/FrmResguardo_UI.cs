using SGCP.BE;
using SGCP.BLL;

namespace SGCP.UI
{
    public class FrmResguardo_UI : Form
    {
        private CtrlResguardo_BLL ctrlResguardo = new CtrlResguardo_BLL();
        private TextBox txtCarpeta;
        private DataGridView dgvHistorial;
        private Label lblEstado;

        public FrmResguardo_UI()
        {
            Controles_UI.ConfigurarPantalla(this);
            Controles_UI.Titulo(this, "Resguardo de la base de datos");

            GroupBox grpNuevo = Controles_UI.Grupo(this, "Nuevo resguardo completo", 20, 50, 1040, 150);
            Controles_UI.Etiqueta(grpNuevo, "Carpeta de destino", 15, 30);
            txtCarpeta = Controles_UI.Texto(grpNuevo, 15, 50, 620);
            txtCarpeta.Text = CtrlResguardo_BLL.CarpetaPorDefecto;
            Button btnExaminar = Controles_UI.Boton(grpNuevo, "Examinar...", 645, 45, 110);
            Button btnCarpetaSql = Controles_UI.Boton(grpNuevo, "Carpeta de SQL Server", 765, 45, 160);
            Button btnRealizar = Controles_UI.Boton(grpNuevo, "Realizar resguardo", 15, 90, 200, Controles_UI.ColorExito);
            lblEstado = Controles_UI.Etiqueta(grpNuevo, "El resguardo se verifica automáticamente al terminar (RESTORE VERIFYONLY).", 230, 97);
            Controles_UI.LetraNormal(grpNuevo);
            lblEstado.ForeColor = Color.Gray;

            Controles_UI.Etiqueta(this, "Historial de resguardos (registrado por SQL Server)", 20, 215, true);
            dgvHistorial = Controles_UI.Grilla(this, 20, 235, 1040, 340);
            Label lblRestaurar = Controles_UI.Etiqueta(this, "La restauración se hace desde SQL Server Management Studio con el script de la carpeta Scripts_Resguardo (ver Instructivo).", 20, 585);
            lblRestaurar.ForeColor = Color.DimGray;

            btnExaminar.Click += (s, e) =>
            {
                using (FolderBrowserDialog dialogo = new FolderBrowserDialog { SelectedPath = txtCarpeta.Text })
                {
                    if (dialogo.ShowDialog() == DialogResult.OK)
                        txtCarpeta.Text = dialogo.SelectedPath;
                }
            };
            btnCarpetaSql.Click += (s, e) => txtCarpeta.Text = ctrlResguardo.ObtenerCarpetaSqlServer();
            btnRealizar.Click += BtnRealizar_Click;
            Load += (s, e) => CargarHistorial();
        }

        private void BtnRealizar_Click(object sender, EventArgs e)
        {
            if (!Controles_UI.Confirmar("Se realizará un resguardo completo de la base de datos en:" + Environment.NewLine + txtCarpeta.Text + Environment.NewLine + Environment.NewLine + "¿Desea continuar?"))
                return;
            Cursor = Cursors.WaitCursor;
            lblEstado.Text = "Realizando resguardo, espere...";
            Refresh();
            ResultadoOperacion resultado = ctrlResguardo.RealizarResguardo(txtCarpeta.Text);
            Cursor = Cursors.Default;
            lblEstado.Text = resultado.Exitoso ? "Último resguardo: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm") : "El último intento falló.";
            Controles_UI.MostrarResultado(resultado);
            CargarHistorial();
        }

        private void CargarHistorial()
        {
            ResultadoOperacion resultado = ctrlResguardo.ListarResguardos();
            if (!resultado.Exitoso)
            {
                lblEstado.Text = resultado.MensajeCompleto();
                return;
            }
            dgvHistorial.DataSource = ((List<Resguardo_BE>)resultado.Dato).Select(r => new
            {
                Inicio = r.FechaInicio,
                Fin = r.FechaFin,
                Tipo = r.Tipo,
                TamañoMB = r.TamanioMB,
                Archivo = r.Archivo,
                Usuario = r.Usuario
            }).ToList();
            if (dgvHistorial.Columns.Count > 3)
            {
                dgvHistorial.Columns[3].HeaderText = "Tamaño (MB)";
                dgvHistorial.Columns[3].DefaultCellStyle.Format = "N2";
                dgvHistorial.Columns[4].FillWeight = 250;
            }
        }
    }
}
