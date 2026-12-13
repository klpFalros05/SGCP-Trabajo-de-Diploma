using SGCP.BE;
using SGCP.BLL;

namespace SGCP.UI
{
    public class FrmAuditoriaPago_UI : Form
    {
        private CtrlAuditoria_BLL ctrlAuditoria = new CtrlAuditoria_BLL();
        private List<AuditoriaPago_BE> registros = new List<AuditoriaPago_BE>();
        private DateTimePicker dtpDesde, dtpHasta;
        private ComboBox cmbOperacion;
        private TextBox txtVenta, txtUsuario, txtCambios;
        private DataGridView dgvRegistros;
        private Label lblTotal;

        public FrmAuditoriaPago_UI()
        {
            Controles_UI.ConfigurarPantalla(this);
            Controles_UI.Titulo(this, "Auditoría de pagos");

            GroupBox grpFiltros = Controles_UI.Grupo(this, "Filtros", 20, 50, 1040, 95);
            Controles_UI.Etiqueta(grpFiltros, "Desde", 15, 28);
            dtpDesde = Controles_UI.Fecha(grpFiltros, 15, 48, 120);
            dtpDesde.Value = DateTime.Today.AddDays(-30);
            Controles_UI.Etiqueta(grpFiltros, "Hasta", 145, 28);
            dtpHasta = Controles_UI.Fecha(grpFiltros, 145, 48, 120);
            Controles_UI.Etiqueta(grpFiltros, "N° de venta", 275, 28);
            txtVenta = Controles_UI.Texto(grpFiltros, 275, 48, 150);
            Controles_UI.Etiqueta(grpFiltros, "Usuario", 435, 28);
            txtUsuario = Controles_UI.Texto(grpFiltros, 435, 48, 170);
            Controles_UI.Etiqueta(grpFiltros, "Operación", 615, 28);
            cmbOperacion = Controles_UI.Combo(grpFiltros, 615, 48, 140);
            cmbOperacion.Items.AddRange(new object[] { "Todas", "ALTA", "MODIFICACION", "BAJA" });
            cmbOperacion.SelectedIndex = 0;
            Button btnBuscar = Controles_UI.Boton(grpFiltros, "Consultar", 900, 43, 125, Controles_UI.ColorPrimario);
            Controles_UI.LetraNormal(grpFiltros);

            dgvRegistros = Controles_UI.Grilla(this, 20, 160, 680, 450);
            GroupBox grpCambios = Controles_UI.Grupo(this, "Cambios del registro seleccionado", 715, 155, 345, 455);
            txtCambios = Controles_UI.TextoMultilinea(grpCambios, 15, 28, 315, 410, true);
            txtCambios.BackColor = Color.White;
            Controles_UI.LetraNormal(grpCambios);
            lblTotal = Controles_UI.Etiqueta(this, "", 20, 620);
            lblTotal.ForeColor = Color.DimGray;

            btnBuscar.Click += (s, e) => Consultar();
            dgvRegistros.SelectionChanged += (s, e) => MostrarCambios();
            Load += (s, e) => Consultar();
        }

        private void Consultar()
        {
            FiltroAuditoria_BE filtro = new FiltroAuditoria_BE
            {
                FechaDesde = dtpDesde.Value.Date,
                FechaHasta = dtpHasta.Value.Date,
                NumeroVenta = txtVenta.Text.Trim(),
                NombreUsuario = txtUsuario.Text.Trim(),
                TipoOperacion = cmbOperacion.SelectedIndex > 0 ? cmbOperacion.Text : null
            };
            ResultadoOperacion resultado = ctrlAuditoria.ConsultarPagos(filtro);
            txtCambios.Clear();
            if (!resultado.Exitoso)
            {
                registros = new List<AuditoriaPago_BE>();
                dgvRegistros.DataSource = null;
                lblTotal.Text = resultado.MensajeCompleto();
                return;
            }
            registros = (List<AuditoriaPago_BE>)resultado.Dato;
            dgvRegistros.DataSource = registros.Select(r => new
            {
                FechaHora = r.FechaHora,
                Venta = r.NumeroVenta,
                Operación = r.Operacion,
                Importe = r.ImporteNuevo ?? r.ImporteAnterior,
                Usuario = r.NombreUsuario
            }).ToList();
            if (dgvRegistros.Columns.Count > 0)
            {
                dgvRegistros.Columns[0].HeaderText = "Fecha y hora";
                dgvRegistros.Columns[3].DefaultCellStyle.Format = "C2";
            }
            lblTotal.Text = registros.Count + " registros";
        }

        private void MostrarCambios()
        {
            if (dgvRegistros.CurrentRow == null || dgvRegistros.CurrentRow.Index >= registros.Count)
                return;
            AuditoriaPago_BE registro = registros[dgvRegistros.CurrentRow.Index];
            List<string> lineas = new List<string>
            {
                "Venta: " + registro.NumeroVenta,
                "Fecha: " + registro.FechaHora.ToString("dd/MM/yyyy HH:mm:ss"),
                "Usuario: " + registro.NombreUsuario,
                "Equipo: " + registro.Equipo,
                ""
            };
            lineas.AddRange(registro.ObtenerCambios());
            txtCambios.Lines = lineas.ToArray();
        }
    }
}
