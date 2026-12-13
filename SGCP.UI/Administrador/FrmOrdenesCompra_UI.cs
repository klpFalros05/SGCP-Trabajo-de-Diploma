using SGCP.BE;
using SGCP.BLL;

namespace SGCP.UI
{
    public class FrmOrdenesCompra_UI : Form
    {
        private FrmPrincipalAdmin_UI principal;
        private CtrlOrdenCompra_BLL ctrlOrden = new CtrlOrdenCompra_BLL();
        private List<OrdenCompra_BE> ordenes = new List<OrdenCompra_BE>();
        private ComboBox cmbProveedor, cmbEstado;
        private DateTimePicker dtpDesde, dtpHasta;
        private DataGridView dgvOrdenes, dgvItems, dgvRecepciones;
        private Label lblDetalle;

        public FrmOrdenesCompra_UI(FrmPrincipalAdmin_UI principal)
        {
            this.principal = principal;
            Controles_UI.ConfigurarPantalla(this);
            Controles_UI.Titulo(this, "Consultar órdenes de compra");

            GroupBox grpFiltros = Controles_UI.Grupo(this, "Filtros de búsqueda", 20, 50, 1040, 70);
            Controles_UI.Etiqueta(grpFiltros, "Proveedor", 15, 32);
            cmbProveedor = Controles_UI.Combo(grpFiltros, 85, 28, 220);
            Controles_UI.Etiqueta(grpFiltros, "Estado", 325, 32);
            cmbEstado = Controles_UI.Combo(grpFiltros, 375, 28, 170);
            Controles_UI.Etiqueta(grpFiltros, "Desde", 565, 32);
            dtpDesde = Controles_UI.Fecha(grpFiltros, 610, 28, 110);
            dtpDesde.Value = DateTime.Today.AddMonths(-2);
            Controles_UI.Etiqueta(grpFiltros, "Hasta", 735, 32);
            dtpHasta = Controles_UI.Fecha(grpFiltros, 780, 28, 110);
            Button btnBuscar = Controles_UI.Boton(grpFiltros, "Buscar", 920, 24, 100, Controles_UI.ColorPrimario);
            Controles_UI.LetraNormal(grpFiltros);

            Controles_UI.Etiqueta(this, "Órdenes de compra", 20, 128, true);
            dgvOrdenes = Controles_UI.Grilla(this, 20, 148, 1040, 190);

            lblDetalle = Controles_UI.Etiqueta(this, "Productos de la orden", 20, 348, true);
            dgvItems = Controles_UI.Grilla(this, 20, 368, 620, 210);
            Controles_UI.Etiqueta(this, "Recepciones registradas", 655, 348, true);
            dgvRecepciones = Controles_UI.Grilla(this, 655, 368, 405, 210);

            Button btnRecepcion = Controles_UI.Boton(this, "Registrar recepción", 20, 590, 160, Controles_UI.ColorPrimario);
            Button btnCerrar = Controles_UI.Boton(this, "Cerrar orden", 190, 590, 130, Controles_UI.ColorPeligro);
            Controles_UI.Etiqueta(this, "Una orden puede cerrarse aunque tenga cantidades pendientes.", 335, 598).ForeColor = Color.Gray;

            btnBuscar.Click += (s, e) => Buscar();
            dgvOrdenes.SelectionChanged += (s, e) => MostrarDetalle();
            btnRecepcion.Click += BtnRecepcion_Click;
            btnCerrar.Click += BtnCerrar_Click;
            Load += (s, e) =>
            {
                List<Proveedor_BE> proveedores = new CtrlProveedor_BLL().Listar("", false);
                proveedores.Insert(0, new Proveedor_BE { Id = 0, RazonSocial = "Todos" });
                cmbProveedor.DataSource = proveedores;
                List<EstadoOrdenCompra_BE> estados = ctrlOrden.ListarEstados();
                estados.Insert(0, new EstadoOrdenCompra_BE { Id = 0, Nombre = "Todos" });
                cmbEstado.DataSource = estados;
                Buscar();
            };
        }

        private OrdenCompra_BE OrdenSeleccionada()
        {
            if (dgvOrdenes.CurrentRow == null || ordenes.Count == 0)
                return null;
            return ordenes[dgvOrdenes.CurrentRow.Index];
        }

        private void Buscar()
        {
            Proveedor_BE proveedor = (Proveedor_BE)cmbProveedor.SelectedItem;
            EstadoOrdenCompra_BE estado = (EstadoOrdenCompra_BE)cmbEstado.SelectedItem;
            ordenes = ctrlOrden.ConsultarOrdenes(proveedor != null && proveedor.Id != 0 ? proveedor : null,
                                                 estado != null && estado.Id != 0 ? estado : null,
                                                 dtpDesde.Value, dtpHasta.Value);
            dgvOrdenes.DataSource = ordenes.Select(o => new
            {
                Número = o.NumeroOrden,
                Fecha = o.FechaEmision,
                Proveedor = o.Proveedor.RazonSocial,
                Total = o.Total,
                Solicitado = o.Items.Sum(i => i.CantidadSolicitada),
                Recibido = o.Items.Sum(i => i.CantidadRecibidaAcumulada),
                Pendiente = o.Items.Sum(i => i.CantidadPendiente),
                Estado = o.EstadoOrdenCompra.Nombre
            }).ToList();
            MostrarDetalle();
        }

        private void MostrarDetalle()
        {
            OrdenCompra_BE orden = OrdenSeleccionada();
            if (orden == null)
            {
                dgvItems.DataSource = null;
                dgvRecepciones.DataSource = null;
                return;
            }
            lblDetalle.Text = "Productos de la orden " + orden.NumeroOrden;
            dgvItems.DataSource = orden.Items.Select(i => new
            {
                Producto = i.Producto.Nombre,
                Solicitada = i.CantidadSolicitada,
                Recibida = i.CantidadRecibidaAcumulada,
                Pendiente = i.CantidadPendiente,
                PrecioCosto = i.PrecioCosto,
                Subtotal = i.Subtotal
            }).ToList();
            dgvRecepciones.DataSource = ctrlOrden.ListarRecepciones(orden).Select(r => new
            {
                Fecha = r.FechaRecepcion,
                Comprobante = r.NumeroComprobante,
                Unidades = r.Detalles.Sum(d => d.CantidadRecibida)
            }).ToList();
        }

        private void BtnRecepcion_Click(object sender, EventArgs e)
        {
            OrdenCompra_BE orden = OrdenSeleccionada();
            if (orden == null)
                return;
            if (orden.EstadoOrdenCompra.EsCerrada())
            {
                Controles_UI.Aviso("No es posible registrar nuevas recepciones sobre una orden cerrada.");
                return;
            }
            principal.AbrirPantalla(new FrmRecepcion_UI(orden.NumeroOrden));
        }

        private void BtnCerrar_Click(object sender, EventArgs e)
        {
            OrdenCompra_BE orden = OrdenSeleccionada();
            if (orden == null)
                return;
            int pendientes = orden.Items.Sum(i => i.CantidadPendiente);
            string mensaje = "¿Desea cerrar la orden " + orden.NumeroOrden + "?";
            if (pendientes > 0)
                mensaje += Environment.NewLine + "Quedan " + pendientes + " unidades pendientes que no se recibirán.";
            if (!Controles_UI.Confirmar(mensaje))
                return;
            Controles_UI.MostrarResultado(ctrlOrden.CerrarOrden(orden.NumeroOrden));
            Buscar();
        }
    }
}
