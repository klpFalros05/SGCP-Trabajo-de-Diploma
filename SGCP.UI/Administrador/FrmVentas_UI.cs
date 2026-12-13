using SGCP.BE;
using SGCP.BLL;

namespace SGCP.UI
{
    public class FrmVentas_UI : Form
    {
        private CtrlVenta_BLL ctrlVenta = new CtrlVenta_BLL();
        private List<Venta_BE> ventas = new List<Venta_BE>();
        private DateTimePicker dtpDesde, dtpHasta;
        private ComboBox cmbEstado;
        private DataGridView dgvVentas, dgvDetalle;
        private Label lblCliente, lblMetodo, lblEstadoPago, lblTotal;

        public FrmVentas_UI()
        {
            Controles_UI.ConfigurarPantalla(this);
            Controles_UI.Titulo(this, "Consultar ventas");

            GroupBox grpFiltros = Controles_UI.Grupo(this, "Filtros de búsqueda", 20, 50, 1040, 70);
            Controles_UI.Etiqueta(grpFiltros, "Fecha desde", 15, 32);
            dtpDesde = Controles_UI.Fecha(grpFiltros, 100, 28, 120);
            dtpDesde.Value = DateTime.Today.AddMonths(-1);
            Controles_UI.Etiqueta(grpFiltros, "Fecha hasta", 240, 32);
            dtpHasta = Controles_UI.Fecha(grpFiltros, 320, 28, 120);
            Controles_UI.Etiqueta(grpFiltros, "Estado", 465, 32);
            cmbEstado = Controles_UI.Combo(grpFiltros, 520, 28, 160);
            Button btnBuscar = Controles_UI.Boton(grpFiltros, "Buscar", 920, 24, 100, Controles_UI.ColorPrimario);
            Controles_UI.LetraNormal(grpFiltros);

            Controles_UI.Etiqueta(this, "Listado de ventas", 20, 130, true);
            dgvVentas = Controles_UI.Grilla(this, 20, 150, 1040, 240);

            GroupBox grpDetalle = Controles_UI.Grupo(this, "Detalle de la venta seleccionada", 20, 400, 1040, 220);
            Controles_UI.Etiqueta(grpDetalle, "Cliente:", 15, 30);
            lblCliente = Controles_UI.Etiqueta(grpDetalle, "-", 110, 30, true);
            Controles_UI.Etiqueta(grpDetalle, "Método de pago:", 15, 60);
            lblMetodo = Controles_UI.Etiqueta(grpDetalle, "-", 110, 60, true);
            Controles_UI.Etiqueta(grpDetalle, "Estado de pago:", 15, 90);
            lblEstadoPago = Controles_UI.Etiqueta(grpDetalle, "-", 110, 90, true);
            Controles_UI.Etiqueta(grpDetalle, "Total:", 15, 120);
            lblTotal = Controles_UI.Etiqueta(grpDetalle, "-", 110, 120, true);
            dgvDetalle = Controles_UI.Grilla(grpDetalle, 330, 25, 690, 180);
            Controles_UI.LetraNormal(grpDetalle);

            btnBuscar.Click += (s, e) => Buscar();
            dgvVentas.SelectionChanged += (s, e) => MostrarDetalle();
            Load += (s, e) =>
            {
                List<EstadoVenta_BE> estados = ctrlVenta.ListarEstados();
                estados.Insert(0, new EstadoVenta_BE { Id = 0, Nombre = "Todos" });
                cmbEstado.DataSource = estados;
                Buscar();
            };
        }

        private void Buscar()
        {
            if (dtpDesde.Value.Date > dtpHasta.Value.Date)
            {
                Controles_UI.Aviso("La fecha desde no puede ser posterior a la fecha hasta.");
                return;
            }
            EstadoVenta_BE estado = (EstadoVenta_BE)cmbEstado.SelectedItem;
            ventas = ctrlVenta.ConsultarVentas(dtpDesde.Value, dtpHasta.Value, estado != null && estado.Id != 0 ? estado : null);
            dgvVentas.DataSource = ventas.Select(v => new
            {
                Número = v.NumeroVenta,
                Fecha = v.Fecha,
                Cliente = v.Cliente.ToString(),
                Total = v.Total,
                Pagado = v.ImporteAbonado,
                Saldo = v.SaldoPendiente,
                Estado = v.EstadoVenta.Nombre
            }).ToList();
            if (ventas.Count == 0)
                Controles_UI.Aviso("No se encontraron ventas para los filtros seleccionados.");
            MostrarDetalle();
        }

        private void MostrarDetalle()
        {
            if (dgvVentas.CurrentRow == null || ventas.Count == 0)
            {
                dgvDetalle.DataSource = null;
                lblCliente.Text = lblMetodo.Text = lblEstadoPago.Text = lblTotal.Text = "-";
                return;
            }
            Venta_BE venta = ventas[dgvVentas.CurrentRow.Index];
            lblCliente.Text = venta.Cliente.ToString();
            lblMetodo.Text = venta.MetodoPago;
            lblEstadoPago.Text = venta.EstadoPago.Nombre;
            lblTotal.Text = venta.Total.ToString("C2");
            dgvDetalle.DataSource = venta.Detalles.Select(d => new
            {
                Producto = d.Producto.Nombre,
                Categoría = d.Producto.Categoria.Nombre,
                Precio = d.PrecioVentaUnitario,
                Cantidad = d.Cantidad,
                Subtotal = d.Subtotal
            }).ToList();
        }
    }
}
