using SGCP.BE;
using SGCP.BLL;

namespace SGCP.UI
{
    public class FrmAuditoriaProducto_UI : Form
    {
        private CtrlAuditoria_BLL ctrlAuditoria = new CtrlAuditoria_BLL();
        private List<AuditoriaProducto_BE> registros = new List<AuditoriaProducto_BE>();
        private DateTimePicker dtpDesde, dtpHasta;
        private ComboBox cmbProducto, cmbOperacion;
        private TextBox txtUsuario, txtCambios;
        private DataGridView dgvRegistros;
        private Label lblTotal;

        public FrmAuditoriaProducto_UI()
        {
            Controles_UI.ConfigurarPantalla(this);
            Controles_UI.Titulo(this, "Auditoría de productos");

            GroupBox grpFiltros = Controles_UI.Grupo(this, "Filtros", 20, 50, 1040, 95);
            Controles_UI.Etiqueta(grpFiltros, "Desde", 15, 28);
            dtpDesde = Controles_UI.Fecha(grpFiltros, 15, 48, 120);
            dtpDesde.Value = DateTime.Today.AddDays(-30);
            Controles_UI.Etiqueta(grpFiltros, "Hasta", 145, 28);
            dtpHasta = Controles_UI.Fecha(grpFiltros, 145, 48, 120);
            Controles_UI.Etiqueta(grpFiltros, "Producto", 275, 28);
            cmbProducto = Controles_UI.Combo(grpFiltros, 275, 48, 250);
            Controles_UI.Etiqueta(grpFiltros, "Usuario", 535, 28);
            txtUsuario = Controles_UI.Texto(grpFiltros, 535, 48, 140);
            Controles_UI.Etiqueta(grpFiltros, "Operación", 685, 28);
            cmbOperacion = Controles_UI.Combo(grpFiltros, 685, 48, 130);
            cmbOperacion.Items.AddRange(new object[] { "Todas", "ALTA", "MODIFICACION", "BAJA" });
            cmbOperacion.SelectedIndex = 0;
            Button btnBuscar = Controles_UI.Boton(grpFiltros, "Consultar", 830, 43, 95, Controles_UI.ColorPrimario);
            Button btnHistorial = Controles_UI.Boton(grpFiltros, "Historial", 935, 43, 90);
            Controles_UI.LetraNormal(grpFiltros);

            dgvRegistros = Controles_UI.Grilla(this, 20, 160, 680, 450);
            GroupBox grpCambios = Controles_UI.Grupo(this, "Cambios del registro seleccionado", 715, 155, 345, 455);
            txtCambios = Controles_UI.TextoMultilinea(grpCambios, 15, 28, 315, 410, true);
            txtCambios.BackColor = Color.White;
            Controles_UI.LetraNormal(grpCambios);
            lblTotal = Controles_UI.Etiqueta(this, "", 20, 620);
            lblTotal.ForeColor = Color.DimGray;

            btnBuscar.Click += (s, e) => Consultar(false);
            btnHistorial.Click += (s, e) => Consultar(true);
            dgvRegistros.SelectionChanged += (s, e) => MostrarCambios();
            Load += (s, e) =>
            {
                cmbProducto.Items.Add("Todos los productos");
                cmbProducto.Items.AddRange(ctrlAuditoria.ListarProductos().ToArray());
                cmbProducto.SelectedIndex = 0;
                Consultar(false);
            };
        }

        // historial: muestra toda la vida del producto elegido, sin importar las fechas
        private void Consultar(bool historial)
        {
            Producto_BE producto = cmbProducto.SelectedItem as Producto_BE;
            ResultadoOperacion resultado;
            if (historial)
            {
                if (producto == null)
                {
                    Controles_UI.Aviso("Seleccione un producto para ver su historial completo.");
                    return;
                }
                resultado = ctrlAuditoria.ObtenerHistorialProducto(producto.Id);
            }
            else
            {
                FiltroAuditoria_BE filtro = new FiltroAuditoria_BE
                {
                    FechaDesde = dtpDesde.Value.Date,
                    FechaHasta = dtpHasta.Value.Date,
                    IdProducto = producto != null ? (int?)producto.Id : null,
                    NombreUsuario = txtUsuario.Text.Trim(),
                    TipoOperacion = cmbOperacion.SelectedIndex > 0 ? cmbOperacion.Text : null
                };
                resultado = ctrlAuditoria.ConsultarProductos(filtro);
            }

            txtCambios.Clear();
            if (!resultado.Exitoso)
            {
                registros = new List<AuditoriaProducto_BE>();
                dgvRegistros.DataSource = null;
                lblTotal.Text = resultado.MensajeCompleto();
                return;
            }
            registros = (List<AuditoriaProducto_BE>)resultado.Dato;
            dgvRegistros.DataSource = registros.Select(r => new
            {
                FechaHora = r.FechaHora,
                Código = r.Codigo,
                Producto = r.NombreNuevo ?? r.NombreAnterior,
                Operación = r.Operacion,
                Usuario = r.NombreUsuario
            }).ToList();
            if (dgvRegistros.Columns.Count > 0)
                dgvRegistros.Columns[0].HeaderText = "Fecha y hora";
            lblTotal.Text = registros.Count + " registros";
        }

        private void MostrarCambios()
        {
            if (dgvRegistros.CurrentRow == null || dgvRegistros.CurrentRow.Index >= registros.Count)
                return;
            AuditoriaProducto_BE registro = registros[dgvRegistros.CurrentRow.Index];
            List<string> lineas = new List<string>
            {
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
