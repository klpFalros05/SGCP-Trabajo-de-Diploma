using SGCP.BE;
using SGCP.BLL;

namespace SGCP.UI
{
    public class FrmAuditoriaSesiones_UI : Form
    {
        private CtrlAuditoria_BLL ctrlAuditoria = new CtrlAuditoria_BLL();
        private DateTimePicker dtpDesde, dtpHasta;
        private TextBox txtUsuario;
        private ComboBox cmbTipo;
        private RadioButton rbDetalle, rbResumen;
        private DataGridView dgvRegistros;
        private Label lblTotal;

        public FrmAuditoriaSesiones_UI()
        {
            Controles_UI.ConfigurarPantalla(this);
            Controles_UI.Titulo(this, "Auditoría de inicios de sesión");

            GroupBox grpFiltros = Controles_UI.Grupo(this, "Filtros", 20, 50, 1040, 95);
            Controles_UI.Etiqueta(grpFiltros, "Desde", 15, 28);
            dtpDesde = Controles_UI.Fecha(grpFiltros, 15, 48, 120);
            dtpDesde.Value = DateTime.Today.AddDays(-30);
            Controles_UI.Etiqueta(grpFiltros, "Hasta", 145, 28);
            dtpHasta = Controles_UI.Fecha(grpFiltros, 145, 48, 120);
            Controles_UI.Etiqueta(grpFiltros, "Usuario", 275, 28);
            txtUsuario = Controles_UI.Texto(grpFiltros, 275, 48, 170);
            Controles_UI.Etiqueta(grpFiltros, "Tipo de evento", 455, 28);
            cmbTipo = Controles_UI.Combo(grpFiltros, 455, 48, 170);
            cmbTipo.Items.AddRange(new object[] { "Todos", "LOGIN", "LOGOUT", "LOGIN_FALLIDO", "LOGIN_RECHAZADO" });
            cmbTipo.SelectedIndex = 0;
            rbDetalle = new RadioButton { Text = "Detalle", Location = new Point(640, 28), AutoSize = true, Checked = true };
            rbResumen = new RadioButton { Text = "Resumen por usuario", Location = new Point(640, 52), AutoSize = true };
            grpFiltros.Controls.Add(rbDetalle);
            grpFiltros.Controls.Add(rbResumen);
            Button btnBuscar = Controles_UI.Boton(grpFiltros, "Consultar", 900, 43, 125, Controles_UI.ColorPrimario);
            Controles_UI.LetraNormal(grpFiltros);

            dgvRegistros = Controles_UI.Grilla(this, 20, 160, 1040, 450);
            lblTotal = Controles_UI.Etiqueta(this, "", 20, 620);
            lblTotal.ForeColor = Color.DimGray;

            btnBuscar.Click += (s, e) => Consultar();
            Load += (s, e) => Consultar();
        }

        private void Consultar()
        {
            FiltroAuditoria_BE filtro = new FiltroAuditoria_BE
            {
                FechaDesde = dtpDesde.Value.Date,
                FechaHasta = dtpHasta.Value.Date,
                NombreUsuario = txtUsuario.Text.Trim(),
                TipoOperacion = cmbTipo.SelectedIndex > 0 ? cmbTipo.Text : null
            };
            ResultadoOperacion resultado = ctrlAuditoria.ConsultarSesiones(filtro);
            if (!resultado.Exitoso)
            {
                dgvRegistros.DataSource = null;
                lblTotal.Text = resultado.MensajeCompleto();
                return;
            }
            List<AuditoriaSesion_BE> registros = (List<AuditoriaSesion_BE>)resultado.Dato;
            if (rbResumen.Checked)
                dgvRegistros.DataSource = ctrlAuditoria.ResumirSesiones(registros);
            else
                dgvRegistros.DataSource = registros.Select(r => new
                {
                    FechaHora = r.FechaHora,
                    Usuario = r.NombreUsuario,
                    Evento = r.Tipo,
                    Equipo = r.Equipo
                }).ToList();
            if (rbDetalle.Checked && dgvRegistros.Columns.Count > 0)
                dgvRegistros.Columns[0].HeaderText = "Fecha y hora";
            lblTotal.Text = registros.Count + " eventos  |  " + registros.Count(r => r.Tipo == "LOGIN_FALLIDO") + " intentos fallidos";
        }
    }
}
