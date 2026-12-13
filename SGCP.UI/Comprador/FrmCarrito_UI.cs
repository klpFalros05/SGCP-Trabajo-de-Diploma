using SGCP.BE;
using SGCP.BLL;

namespace SGCP.UI
{
    public class FrmCarrito_UI : Form
    {
        private FrmPrincipalComprador_UI principal;
        private CtrlCarrito_BLL ctrlCarrito = new CtrlCarrito_BLL();
        private Carrito_BE carrito;
        private DataGridView dgvItems;
        private NumericUpDown numCantidad;
        private Label lblCantidad, lblTotal;

        public FrmCarrito_UI(FrmPrincipalComprador_UI principal)
        {
            this.principal = principal;
            Controles_UI.ConfigurarPantalla(this);
            Controles_UI.Titulo(this, "Carrito de compras");

            Controles_UI.Etiqueta(this, "Productos agregados", 20, 60, true);
            dgvItems = Controles_UI.Grilla(this, 20, 80, 680, 420);

            Controles_UI.Etiqueta(this, "Cantidad del producto seleccionado", 20, 515);
            numCantidad = Controles_UI.Numero(this, 230, 512, 70, 0, 100);
            numCantidad.Minimum = 1;
            Button btnActualizar = Controles_UI.Boton(this, "Actualizar cantidad", 310, 507, 150);
            Button btnQuitar = Controles_UI.Boton(this, "Quitar producto", 470, 507, 130, Controles_UI.ColorPeligro);
            Button btnVaciar = Controles_UI.Boton(this, "Vaciar carrito", 20, 555, 130);
            Button btnSeguir = Controles_UI.Boton(this, "Seguir comprando", 160, 555, 140);

            GroupBox grpResumen = Controles_UI.Grupo(this, "Resumen de la compra", 720, 75, 340, 230);
            Controles_UI.Etiqueta(grpResumen, "Total de productos:", 15, 35);
            lblCantidad = Controles_UI.Etiqueta(grpResumen, "0", 200, 35, true);
            Controles_UI.Etiqueta(grpResumen, "Total a pagar:", 15, 75);
            lblTotal = Controles_UI.Etiqueta(grpResumen, "$ 0,00", 150, 70, true);
            Button btnConfirmar = Controles_UI.Boton(grpResumen, "Confirmar compra", 15, 130, 310, Controles_UI.ColorExito);
            Controles_UI.LetraNormal(grpResumen);
            lblTotal.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            Controles_UI.Etiqueta(grpResumen, "El pago se registra luego desde \"Mis compras\".", 15, 180).ForeColor = Color.Gray;

            dgvItems.SelectionChanged += (s, e) =>
            {
                ItemCarrito_BE item = ItemSeleccionado();
                if (item != null)
                    numCantidad.Value = Math.Min(numCantidad.Maximum, item.Cantidad);
            };
            btnActualizar.Click += (s, e) => Ejecutar(item => ctrlCarrito.ModificarCantidad(item.Producto.Id, (int)numCantidad.Value));
            btnQuitar.Click += (s, e) => Ejecutar(item => ctrlCarrito.QuitarItem(item.Producto.Id));
            btnVaciar.Click += (s, e) =>
            {
                if (carrito.Items.Count > 0 && Controles_UI.Confirmar("¿Desea vaciar el carrito?"))
                {
                    ctrlCarrito.Vaciar();
                    Cargar();
                }
            };
            btnSeguir.Click += (s, e) => principal.AbrirPantalla(new FrmCatalogo_UI(principal));
            btnConfirmar.Click += BtnConfirmar_Click;
            Load += (s, e) => Cargar();
        }

        private ItemCarrito_BE ItemSeleccionado()
        {
            if (dgvItems.CurrentRow == null || carrito == null || carrito.Items.Count == 0)
                return null;
            return carrito.Items[dgvItems.CurrentRow.Index];
        }

        private void Cargar()
        {
            carrito = ctrlCarrito.ObtenerCarrito();
            dgvItems.DataSource = carrito.Items.Select(i => new
            {
                Producto = i.Producto.Nombre,
                Categoría = i.Producto.Categoria.Nombre,
                PrecioUnitario = i.PrecioUnitario,
                Cantidad = i.Cantidad,
                Subtotal = i.Subtotal
            }).ToList();
            if (dgvItems.Columns.Count > 2)
                dgvItems.Columns[2].HeaderText = "Precio unitario";
            lblCantidad.Text = carrito.CantidadProductos().ToString();
            lblTotal.Text = carrito.Total.ToString("C2");
            principal.ActualizarCarrito();
        }

        private void Ejecutar(Func<ItemCarrito_BE, ResultadoOperacion> accion)
        {
            ItemCarrito_BE item = ItemSeleccionado();
            if (item == null)
                return;
            ResultadoOperacion resultado = accion(item);
            if (!resultado.Exitoso)
                Controles_UI.MostrarResultado(resultado);
            Cargar();
        }

        private void BtnConfirmar_Click(object sender, EventArgs e)
        {
            if (carrito.Items.Count == 0)
            {
                Controles_UI.Aviso("El carrito está vacío.");
                return;
            }
            // El visitante tiene que iniciar sesión; su carrito pasa a su cuenta
            if (ctrlCarrito.EsVisitante())
            {
                if (!Controles_UI.Confirmar("Para confirmar la compra tenés que iniciar sesión o registrarte." + Environment.NewLine + "Los productos elegidos se conservan. ¿Continuar?"))
                    return;
                using (FrmLogin_UI login = new FrmLogin_UI(true))
                {
                    if (login.ShowDialog(this) != DialogResult.OK)
                        return;
                }
                ctrlCarrito.TransferirCarritoVisitante();
                principal.ActualizarSesion();
                Cargar();
            }
            if (!Controles_UI.Confirmar("¿Confirma la compra por " + carrito.Total.ToString("C2") + "?"))
                return;
            ResultadoOperacion resultado = ctrlCarrito.ConfirmarCompra();
            Controles_UI.MostrarResultado(resultado);
            Cargar();
            if (resultado.Exitoso)
                principal.AbrirPantalla(new FrmMisCompras_UI(principal));
        }
    }
}
