using SGCP.BE;
using SGCP.BLL;

namespace SGCP.UI
{
    public class FrmReportes_UI : Form
    {
        private CtrlReporte_BLL ctrlReporte = new CtrlReporte_BLL();
        private ResultadoReporte_BE reporteActual;
        private ComboBox cmbTipo, cmbCategoria, cmbGrafico, cmbProducto, cmbEstado;
        private DateTimePicker dtpDesde, dtpHasta;
        private DataGridView dgvReporte;
        private GraficoControl_UI grafico;
        private Label lblResultados;

        private readonly string[] nombresReportes =
        {
            "Reporte de ventas", "Productos con bajo stock", "Compras por proveedor",
            "Ventas por categoría", "Ingresos y egresos de stock", "Compras, pagos y saldos pendientes"
        };
        private readonly TipoReporte[] tiposReportes =
        {
            TipoReporte.Ventas, TipoReporte.ProductosBajoStock, TipoReporte.ComprasPorProveedor,
            TipoReporte.VentasPorCategoria, TipoReporte.MovimientosStock, TipoReporte.ComprasPagosYSaldos
        };

        public FrmReportes_UI()
        {
            Controles_UI.ConfigurarPantalla(this);
            Controles_UI.Titulo(this, "Generar reportes");

            GroupBox grpFiltros = Controles_UI.Grupo(this, "Filtros del reporte", 20, 50, 1040, 142);
            Controles_UI.Etiqueta(grpFiltros, "Tipo de reporte", 15, 32);
            cmbTipo = Controles_UI.Combo(grpFiltros, 120, 28, 260);
            cmbTipo.Items.AddRange(nombresReportes);
            cmbTipo.SelectedIndex = 0;
            Controles_UI.Etiqueta(grpFiltros, "Fecha desde", 400, 32);
            dtpDesde = Controles_UI.Fecha(grpFiltros, 485, 28, 115);
            dtpDesde.Value = DateTime.Today.AddMonths(-1);
            Controles_UI.Etiqueta(grpFiltros, "Fecha hasta", 620, 32);
            dtpHasta = Controles_UI.Fecha(grpFiltros, 700, 28, 115);
            Controles_UI.Etiqueta(grpFiltros, "Categoría", 15, 69);
            cmbCategoria = Controles_UI.Combo(grpFiltros, 120, 65, 180);
            Controles_UI.Etiqueta(grpFiltros, "Tipo de gráfico", 400, 69);
            cmbGrafico = Controles_UI.Combo(grpFiltros, 485, 65, 115);
            cmbGrafico.Items.AddRange(new object[] { "Barras", "Torta" });
            cmbGrafico.SelectedIndex = 0;
            Controles_UI.Etiqueta(grpFiltros, "Producto", 15, 106);
            cmbProducto = Controles_UI.Combo(grpFiltros, 120, 102, 260);
            Controles_UI.Etiqueta(grpFiltros, "Estado de venta", 400, 106);
            cmbEstado = Controles_UI.Combo(grpFiltros, 500, 102, 160);
            Button btnGenerar = Controles_UI.Boton(grpFiltros, "Generar reporte", 880, 26, 140, Controles_UI.ColorPrimario);
            Button btnExcel = Controles_UI.Boton(grpFiltros, "Exportar Excel", 880, 63, 140, Controles_UI.ColorExito);
            Button btnPdf = Controles_UI.Boton(grpFiltros, "Exportar PDF", 730, 63, 140, Controles_UI.ColorPeligro);
            Controles_UI.LetraNormal(grpFiltros);

            lblResultados = Controles_UI.Etiqueta(this, "Seleccione un reporte y presione Generar.", 20, 202, true);
            dgvReporte = Controles_UI.Grilla(this, 20, 227, 560, 403);
            grafico = new GraficoControl_UI { Location = new Point(595, 227), Size = new Size(465, 403) };
            Controls.Add(grafico);

            btnGenerar.Click += (s, e) => Generar();
            btnExcel.Click += (s, e) => Exportar(FormatoExportacion.Excel);
            btnPdf.Click += (s, e) => Exportar(FormatoExportacion.PDF);
            cmbTipo.SelectedIndexChanged += (s, e) =>
            {
                cmbGrafico.SelectedIndex = (cmbTipo.SelectedIndex == 3 || cmbTipo.SelectedIndex == 4) ? 1 : 0;
                // Producto y estado de venta solo se usan en el reporte de ventas
                cmbProducto.Enabled = cmbTipo.SelectedIndex == 0;
                cmbEstado.Enabled = cmbTipo.SelectedIndex == 0;
            };
            cmbGrafico.SelectedIndexChanged += (s, e) => DibujarGrafico();
            Load += (s, e) =>
            {
                List<Categoria_BE> categorias = new CtrlProducto_BLL().ListarCategorias();
                categorias.Insert(0, new Categoria_BE { Id = 0, Nombre = "Todas" });
                cmbCategoria.DataSource = categorias;
                List<Producto_BE> productos = new CtrlProducto_BLL().ListarProductos("");
                productos.Insert(0, new Producto_BE { Id = 0, Nombre = "Todos" });
                cmbProducto.DataSource = productos;
                List<EstadoVenta_BE> estados = new CtrlVenta_BLL().ListarEstados();
                estados.Insert(0, new EstadoVenta_BE { Id = 0, Nombre = "Todos" });
                cmbEstado.DataSource = estados;
            };
        }

        private void Generar()
        {
            Categoria_BE categoria = (Categoria_BE)cmbCategoria.SelectedItem;
            Producto_BE producto = (Producto_BE)cmbProducto.SelectedItem;
            EstadoVenta_BE estado = (EstadoVenta_BE)cmbEstado.SelectedItem;
            bool esVentas = cmbTipo.SelectedIndex == 0;
            FiltroReporte_BE filtros = new FiltroReporte_BE
            {
                FechaDesde = dtpDesde.Value,
                FechaHasta = dtpHasta.Value,
                Categoria = categoria != null && categoria.Id != 0 ? categoria : null,
                Producto = esVentas && producto != null && producto.Id != 0 ? producto : null,
                EstadoVenta = esVentas && estado != null && estado.Id != 0 ? estado : null
            };
            ResultadoOperacion resultado = ctrlReporte.GenerarReporte(tiposReportes[cmbTipo.SelectedIndex], filtros);
            if (!resultado.Exitoso)
            {
                Controles_UI.MostrarResultado(resultado);
                reporteActual = null;
                dgvReporte.DataSource = null;
                grafico.Limpiar();
                lblResultados.Text = "Sin resultados.";
                return;
            }
            reporteActual = (ResultadoReporte_BE)resultado.Dato;
            dgvReporte.DataSource = reporteActual.Tabla;
            lblResultados.Text = reporteActual.Titulo + "  -  Resultados: " + reporteActual.CantidadResultados;
            DibujarGrafico();
        }

        private void DibujarGrafico()
        {
            if (reporteActual == null)
                return;
            TipoGrafico tipo = cmbGrafico.SelectedIndex == 1 ? TipoGrafico.Torta : TipoGrafico.Barras;
            bool esMoneda = reporteActual.Tipo != TipoReporte.ProductosBajoStock && reporteActual.Tipo != TipoReporte.MovimientosStock;
            grafico.Mostrar(reporteActual.Etiquetas, reporteActual.Valores, tipo, esMoneda);
        }

        private void Exportar(FormatoExportacion formato)
        {
            if (reporteActual == null)
            {
                Controles_UI.Aviso("Primero debe generar un reporte.");
                return;
            }
            using (SaveFileDialog dialogo = new SaveFileDialog())
            {
                dialogo.Filter = formato == FormatoExportacion.PDF ? "Archivo PDF|*.pdf" : "Archivo Excel|*.xlsx";
                dialogo.FileName = reporteActual.Titulo.Replace(",", "") + " " + DateTime.Now.ToString("yyyyMMdd");
                if (dialogo.ShowDialog() != DialogResult.OK)
                    return;
                Cursor = Cursors.WaitCursor;
                using (Bitmap imagen = grafico.ObtenerImagen())
                {
                    ResultadoOperacion resultado = ctrlReporte.Exportar(reporteActual, imagen, formato, dialogo.FileName);
                    Cursor = Cursors.Default;
                    Controles_UI.MostrarResultado(resultado);
                }
            }
        }
    }
}
