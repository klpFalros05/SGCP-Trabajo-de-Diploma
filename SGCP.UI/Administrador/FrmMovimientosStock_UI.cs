using SGCP.BE;
using SGCP.BLL;

namespace SGCP.UI
{
    public class FrmMovimientosStock_UI : Form
    {
        private CtrlMovimientoStock_BLL ctrlMovimientos = new CtrlMovimientoStock_BLL();
        private ComboBox cmbProducto, cmbTipo;
        private DateTimePicker dtpDesde, dtpHasta;
        private DataGridView dgvMovimientos;
        private Label lblIngresos, lblEgresos;

        public FrmMovimientosStock_UI()
        {
            Controles_UI.ConfigurarPantalla(this);
            Controles_UI.Titulo(this, "Historial de movimientos de stock");

            GroupBox grpFiltros = Controles_UI.Grupo(this, "Filtros de búsqueda", 20, 50, 1040, 70);
            Controles_UI.Etiqueta(grpFiltros, "Producto", 15, 32);
            cmbProducto = Controles_UI.Combo(grpFiltros, 80, 28, 200);
            Controles_UI.Etiqueta(grpFiltros, "Tipo", 300, 32);
            cmbTipo = Controles_UI.Combo(grpFiltros, 340, 28, 110);
            cmbTipo.Items.AddRange(new object[] { "Todos", "Ingreso", "Egreso" });
            cmbTipo.SelectedIndex = 0;
            Controles_UI.Etiqueta(grpFiltros, "Desde", 470, 32);
            dtpDesde = Controles_UI.Fecha(grpFiltros, 520, 28, 115);
            dtpDesde.Value = DateTime.Today.AddMonths(-1);
            Controles_UI.Etiqueta(grpFiltros, "Hasta", 650, 32);
            dtpHasta = Controles_UI.Fecha(grpFiltros, 695, 28, 115);
            Button btnConsultar = Controles_UI.Boton(grpFiltros, "Consultar", 920, 24, 100, Controles_UI.ColorPrimario);
            Controles_UI.LetraNormal(grpFiltros);

            Controles_UI.Etiqueta(this, "Movimientos de stock", 20, 130, true);
            dgvMovimientos = Controles_UI.Grilla(this, 20, 150, 1040, 400);

            GroupBox grpResumen = Controles_UI.Grupo(this, "Resumen del período", 20, 560, 1040, 65);
            Controles_UI.Etiqueta(grpResumen, "Total de ingresos:", 15, 30);
            lblIngresos = Controles_UI.Etiqueta(grpResumen, "0 unidades", 130, 30, true);
            Controles_UI.Etiqueta(grpResumen, "Total de egresos:", 330, 30);
            lblEgresos = Controles_UI.Etiqueta(grpResumen, "0 unidades", 440, 30, true);
            Controles_UI.LetraNormal(grpResumen);
            lblIngresos.ForeColor = Controles_UI.ColorExito;
            lblEgresos.ForeColor = Controles_UI.ColorPeligro;

            btnConsultar.Click += (s, e) => Consultar();
            Load += (s, e) =>
            {
                List<Producto_BE> productos = new CtrlProducto_BLL().ListarProductos("");
                productos.Insert(0, new Producto_BE { Id = 0, Nombre = "Todos" });
                cmbProducto.DataSource = productos;
                Consultar();
            };
        }

        private void Consultar()
        {
            if (dtpDesde.Value.Date > dtpHasta.Value.Date)
            {
                Controles_UI.Aviso("La fecha desde no puede ser posterior a la fecha hasta.");
                return;
            }
            Producto_BE producto = (Producto_BE)cmbProducto.SelectedItem;
            List<MovimientoStock_BE> movimientos = ctrlMovimientos.Consultar(producto != null && producto.Id != 0 ? producto : null, cmbTipo.Text, dtpDesde.Value, dtpHasta.Value);
            dgvMovimientos.DataSource = movimientos.Select(m => new
            {
                Fecha = m.FechaHora,
                Producto = m.Producto.Nombre,
                Tipo = m.TipoMovimiento.ToString(),
                Origen = m.ObtenerOrigen(),
                Cantidad = m.EsIngreso() ? m.Cantidad : -m.Cantidad,
                StockResultante = m.StockResultante
            }).ToList();
            if (dgvMovimientos.Columns.Count > 5)
                dgvMovimientos.Columns[5].HeaderText = "Stock resultante";
            lblIngresos.Text = movimientos.Where(m => m.EsIngreso()).Sum(m => m.Cantidad) + " unidades";
            lblEgresos.Text = movimientos.Where(m => !m.EsIngreso()).Sum(m => m.Cantidad) + " unidades";
        }
    }
}
