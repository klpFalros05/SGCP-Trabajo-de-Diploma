using SGCP.BE;
using SGCP.BLL;

namespace SGCP.UI
{
    public class FrmMisCompras_UI : Form
    {
        private FrmPrincipalComprador_UI principal;
        private CtrlCompra_BLL ctrlCompra = new CtrlCompra_BLL();
        private List<Venta_BE> compras = new List<Venta_BE>();
        private DateTimePicker dtpDesde, dtpHasta;
        private ComboBox cmbEstado;
        private DataGridView dgvCompras, dgvProductos, dgvPagos;
        private ProgressBar barraPago;
        private Label lblPorcentaje, lblSaldo;

        public FrmMisCompras_UI(FrmPrincipalComprador_UI principal)
        {
            this.principal = principal;
            Controles_UI.ConfigurarPantalla(this);
            Controles_UI.Titulo(this, "Mis compras");

            GroupBox grpFiltros = Controles_UI.Grupo(this, "Filtros", 20, 50, 1040, 70);
            Controles_UI.Etiqueta(grpFiltros, "Fecha desde", 15, 32);
            dtpDesde = Controles_UI.Fecha(grpFiltros, 100, 28, 120);
            dtpDesde.Value = DateTime.Today.AddMonths(-3);
            Controles_UI.Etiqueta(grpFiltros, "Fecha hasta", 240, 32);
            dtpHasta = Controles_UI.Fecha(grpFiltros, 320, 28, 120);
            Controles_UI.Etiqueta(grpFiltros, "Estado de pago", 465, 32);
            cmbEstado = Controles_UI.Combo(grpFiltros, 565, 28, 180);
            Button btnBuscar = Controles_UI.Boton(grpFiltros, "Buscar", 920, 24, 100, Controles_UI.ColorPrimario);
            Controles_UI.LetraNormal(grpFiltros);

            Controles_UI.Etiqueta(this, "Compras registradas", 20, 128, true);
            dgvCompras = Controles_UI.Grilla(this, 20, 148, 1040, 190);

            Controles_UI.Etiqueta(this, "Productos adquiridos", 20, 348, true);
            dgvProductos = Controles_UI.Grilla(this, 20, 368, 560, 170);
            Controles_UI.Etiqueta(this, "Pagos registrados", 595, 348, true);
            dgvPagos = Controles_UI.Grilla(this, 595, 368, 465, 170);

            Controles_UI.Etiqueta(this, "Progreso de pago", 20, 552, true);
            barraPago = new ProgressBar { Location = new Point(140, 550), Size = new Size(500, 22), Maximum = 100 };
            Controls.Add(barraPago);
            lblPorcentaje = Controles_UI.Etiqueta(this, "0% abonado", 650, 552, true);
            lblSaldo = Controles_UI.Etiqueta(this, "", 780, 552, true);
            lblSaldo.ForeColor = Controles_UI.ColorPeligro;

            Button btnPagar = Controles_UI.Boton(this, "Registrar pago", 20, 590, 150, Controles_UI.ColorPrimario);
            btnPagar.Click += BtnPagar_Click;
            btnBuscar.Click += (s, e) => Buscar();
            dgvCompras.SelectionChanged += (s, e) => MostrarDetalle();
            Load += (s, e) =>
            {
                List<EstadoPago_BE> estados = ctrlCompra.ListarEstadosPago();
                estados.Insert(0, new EstadoPago_BE { Id = 0, Nombre = "Todos" });
                cmbEstado.DataSource = estados;
                Buscar();
            };
        }

        private Venta_BE CompraSeleccionada()
        {
            if (dgvCompras.CurrentRow == null || compras.Count == 0)
                return null;
            return compras[dgvCompras.CurrentRow.Index];
        }

        private void Buscar()
        {
            EstadoPago_BE estado = (EstadoPago_BE)cmbEstado.SelectedItem;
            compras = ctrlCompra.ListarMisCompras(dtpDesde.Value, dtpHasta.Value, estado != null && estado.Id != 0 ? estado : null);
            dgvCompras.DataSource = compras.Select(v => new
            {
                NúmeroCompra = v.NumeroVenta,
                Fecha = v.Fecha,
                Total = v.Total,
                Pagado = v.ImporteAbonado,
                SaldoPendiente = v.SaldoPendiente,
                EstadoDePago = v.EstadoPago.Nombre
            }).ToList();
            if (dgvCompras.Columns.Count > 5)
            {
                dgvCompras.Columns[0].HeaderText = "Nº compra";
                dgvCompras.Columns[4].HeaderText = "Saldo pendiente";
                dgvCompras.Columns[5].HeaderText = "Estado de pago";
            }
            MostrarDetalle();
        }

        private void MostrarDetalle()
        {
            Venta_BE compra = CompraSeleccionada();
            if (compra == null)
            {
                dgvProductos.DataSource = null;
                dgvPagos.DataSource = null;
                barraPago.Value = 0;
                lblPorcentaje.Text = "0% abonado";
                lblSaldo.Text = "";
                return;
            }
            dgvProductos.DataSource = compra.Detalles.Select(d => new
            {
                Producto = d.Producto.Nombre,
                Cantidad = d.Cantidad,
                Precio = d.PrecioVentaUnitario,
                Subtotal = d.Subtotal
            }).ToList();
            dgvPagos.DataSource = compra.Pagos.OrderBy(p => p.Fecha).Select(p => new
            {
                Fecha = p.Fecha,
                MedioDePago = p.MedioPago.Nombre,
                Importe = p.Importe
            }).ToList();
            int porcentaje = compra.Total == 0 ? 0 : (int)(compra.ImporteAbonado * 100 / compra.Total);
            barraPago.Value = Math.Min(100, porcentaje);
            lblPorcentaje.Text = porcentaje + "% abonado";
            lblSaldo.Text = compra.SaldoPendiente > 0 ? "Saldo pendiente: " + compra.SaldoPendiente.ToString("C2") : "Compra pagada";
        }

        private void BtnPagar_Click(object sender, EventArgs e)
        {
            Venta_BE compra = CompraSeleccionada();
            if (compra == null)
                return;
            if (compra.SaldoPendiente <= 0)
            {
                Controles_UI.Aviso("La compra seleccionada ya se encuentra pagada.");
                return;
            }
            principal.AbrirPantalla(new FrmRegistrarPago_UI(principal, compra.NumeroVenta));
        }
    }
}
