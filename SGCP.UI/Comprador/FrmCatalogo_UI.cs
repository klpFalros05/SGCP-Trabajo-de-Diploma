using SGCP.BE;
using SGCP.BLL;

namespace SGCP.UI
{
    public class FrmCatalogo_UI : Form
    {
        private FrmPrincipalComprador_UI principal;
        private CtrlCatalogo_BLL ctrlCatalogo = new CtrlCatalogo_BLL();
        private CtrlCarrito_BLL ctrlCarrito = new CtrlCarrito_BLL();
        private List<Producto_BE> productos = new List<Producto_BE>();
        private Producto_BE seleccionado;

        private TextBox txtBuscar, txtDescripcion;
        private ComboBox cmbCategoria;
        private DataGridView dgvProductos;
        private Label lblNombre, lblCategoria, lblPrecio, lblStock;
        private NumericUpDown numCantidad;
        private Button btnAgregar;

        public FrmCatalogo_UI(FrmPrincipalComprador_UI principal)
        {
            this.principal = principal;
            Controles_UI.ConfigurarPantalla(this);
            Controles_UI.Titulo(this, "Catálogo de perfumes");

            Controles_UI.Etiqueta(this, "Buscar", 20, 60);
            txtBuscar = Controles_UI.Texto(this, 70, 57, 250);
            Controles_UI.Etiqueta(this, "Categoría", 340, 60);
            cmbCategoria = Controles_UI.Combo(this, 405, 57, 160);
            Button btnBuscar = Controles_UI.Boton(this, "Buscar", 580, 52, 90, Controles_UI.ColorPrimario);
            Button btnLimpiar = Controles_UI.Boton(this, "Limpiar filtros", 680, 52, 110);

            Controles_UI.Etiqueta(this, "Productos disponibles", 20, 100, true);
            dgvProductos = Controles_UI.Grilla(this, 20, 120, 680, 500);

            GroupBox grpDetalle = Controles_UI.Grupo(this, "Detalle del producto", 715, 95, 345, 525);
            lblNombre = Controles_UI.Etiqueta(grpDetalle, "Seleccione un producto", 15, 30, true);
            lblNombre.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            Controles_UI.Etiqueta(grpDetalle, "Categoría:", 15, 75);
            lblCategoria = Controles_UI.Etiqueta(grpDetalle, "-", 110, 75, true);
            Controles_UI.Etiqueta(grpDetalle, "Precio:", 15, 105);
            lblPrecio = Controles_UI.Etiqueta(grpDetalle, "-", 110, 105, true);
            Controles_UI.Etiqueta(grpDetalle, "Stock disponible:", 15, 135);
            lblStock = Controles_UI.Etiqueta(grpDetalle, "-", 125, 135, true);
            Controles_UI.Etiqueta(grpDetalle, "Descripción:", 15, 170);
            txtDescripcion = Controles_UI.TextoMultilinea(grpDetalle, 15, 192, 315, 110, true);
            Controles_UI.Etiqueta(grpDetalle, "Cantidad", 15, 325);
            numCantidad = Controles_UI.Numero(grpDetalle, 90, 322, 80, 0, 100);
            numCantidad.Minimum = 1;
            btnAgregar = Controles_UI.Boton(grpDetalle, "Agregar al carrito", 15, 365, 315, Controles_UI.ColorPrimario);
            Controles_UI.LetraNormal(grpDetalle);
            lblPrecio.ForeColor = Controles_UI.ColorPrimario;
            Controles_UI.Etiqueta(this, "Solo se muestran productos activos y con stock disponible.", 20, 628).ForeColor = Color.Gray;

            btnBuscar.Click += (s, e) => Buscar();
            btnLimpiar.Click += (s, e) =>
            {
                txtBuscar.Clear();
                cmbCategoria.SelectedIndex = 0;
                Buscar();
            };
            dgvProductos.SelectionChanged += (s, e) => MostrarDetalle();
            btnAgregar.Click += BtnAgregar_Click;
            Load += (s, e) =>
            {
                List<Categoria_BE> categorias = ctrlCatalogo.ListarCategorias();
                categorias.Insert(0, new Categoria_BE { Id = 0, Nombre = "Todas" });
                cmbCategoria.DataSource = categorias;
                Buscar();
            };
        }

        private void Buscar()
        {
            Categoria_BE categoria = (Categoria_BE)cmbCategoria.SelectedItem;
            productos = ctrlCatalogo.BuscarProductos(txtBuscar.Text, categoria != null && categoria.Id != 0 ? categoria : null);
            dgvProductos.DataSource = productos.Select(p => new
            {
                Perfume = p.Nombre,
                Categoría = p.Categoria.Nombre,
                Precio = p.PrecioVentaActual,
                Stock = p.Stock.CantidadDisponible
            }).ToList();
            if (productos.Count == 0)
                Controles_UI.Aviso("No se encontraron productos con ese criterio.");
            MostrarDetalle();
        }

        private void MostrarDetalle()
        {
            if (dgvProductos.CurrentRow == null || productos.Count == 0)
            {
                seleccionado = null;
                lblNombre.Text = "Seleccione un producto";
                lblCategoria.Text = lblPrecio.Text = lblStock.Text = "-";
                txtDescripcion.Clear();
                btnAgregar.Enabled = false;
                return;
            }
            seleccionado = productos[dgvProductos.CurrentRow.Index];
            lblNombre.Text = seleccionado.Nombre;
            lblCategoria.Text = seleccionado.Categoria.Nombre;
            lblPrecio.Text = seleccionado.PrecioVentaActual.ToString("C2");
            lblStock.Text = seleccionado.Stock.CantidadDisponible + " unidades";
            txtDescripcion.Text = seleccionado.Descripcion;
            numCantidad.Maximum = Math.Max(1, seleccionado.Stock.CantidadDisponible);
            numCantidad.Value = 1;
            btnAgregar.Enabled = true;
        }

        private void BtnAgregar_Click(object sender, EventArgs e)
        {
            if (seleccionado == null)
                return;
            ResultadoOperacion resultado = ctrlCarrito.AgregarProducto(seleccionado.Id, (int)numCantidad.Value);
            Controles_UI.MostrarResultado(resultado);
            if (resultado.Exitoso)
                principal.ActualizarCarrito();
        }
    }
}
