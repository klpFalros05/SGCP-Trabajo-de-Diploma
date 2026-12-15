using SGCP.BE;
using SGCP.BLL;

namespace SGCP.UI
{
    public class FrmProductos_UI : Form
    {
        private CtrlProducto_BLL ctrlProducto = new CtrlProducto_BLL();
        private List<Producto_BE> productos = new List<Producto_BE>();
        private Producto_BE seleccionado;

        private TextBox txtCodigo, txtNombre, txtDescripcion, txtBuscar;
        private ComboBox cmbCategoria;
        private NumericUpDown numCosto, numVenta, numStock, numMinimo;
        private Label lblEstado;
        private Button btnDesactivar, btnActivar;
        private DataGridView dgvProductos;

        public FrmProductos_UI()
        {
            Controles_UI.ConfigurarPantalla(this);
            Controles_UI.Titulo(this, "Gestión de productos");

            GroupBox grpDatos = Controles_UI.Grupo(this, "Datos del producto", 20, 55, 380, 470);
            Controles_UI.Etiqueta(grpDatos, "Código *", 15, 30);
            txtCodigo = Controles_UI.Texto(grpDatos, 140, 27, 220);
            Controles_UI.Etiqueta(grpDatos, "Nombre *", 15, 65);
            txtNombre = Controles_UI.Texto(grpDatos, 140, 62, 220);
            Controles_UI.Etiqueta(grpDatos, "Categoría *", 15, 100);
            cmbCategoria = Controles_UI.Combo(grpDatos, 140, 97, 220);
            Controles_UI.Etiqueta(grpDatos, "Precio de costo *", 15, 135);
            numCosto = Controles_UI.Numero(grpDatos, 140, 132, 140, 2, 100000000);
            Controles_UI.Etiqueta(grpDatos, "Precio de venta *", 15, 170);
            numVenta = Controles_UI.Numero(grpDatos, 140, 167, 140, 2, 100000000);
            Controles_UI.Etiqueta(grpDatos, "Stock disponible", 15, 205);
            numStock = Controles_UI.Numero(grpDatos, 140, 202, 100, 0, 100000);
            Controles_UI.Etiqueta(grpDatos, "Stock mínimo", 15, 240);
            numMinimo = Controles_UI.Numero(grpDatos, 140, 237, 100, 0, 100000);
            Controles_UI.Etiqueta(grpDatos, "Descripción", 15, 275);
            txtDescripcion = Controles_UI.TextoMultilinea(grpDatos, 140, 272, 220, 80);
            Controles_UI.Etiqueta(grpDatos, "Estado", 15, 370);
            lblEstado = Controles_UI.Etiqueta(grpDatos, "Nuevo", 140, 370, true);
            Label nota = Controles_UI.Etiqueta(grpDatos, "El stock de un producto existente se modifica\ncon recepciones de mercadería y ventas.", 15, 405);
            Controles_UI.LetraNormal(grpDatos);
            nota.ForeColor = Color.Gray;

            Button btnNuevo = Controles_UI.Boton(this, "Nuevo", 20, 535, 90);
            Button btnGuardar = Controles_UI.Boton(this, "Guardar", 115, 535, 90, Controles_UI.ColorPrimario);
            btnDesactivar = Controles_UI.Boton(this, "Desactivar", 210, 535, 95, Controles_UI.ColorPeligro);
            btnActivar = Controles_UI.Boton(this, "Activar", 310, 535, 90, Controles_UI.ColorExito);
            // Permisos granulares: cada botón pide su propia acción
            Controles_UI.RequierePermiso(btnNuevo, "PRO_AGREGAR");
            Controles_UI.RequierePermiso(btnGuardar, "PRO_AGREGAR", "PRO_MODIFICAR");
            Controles_UI.RequierePermiso(btnDesactivar, "PRO_BAJA");
            Controles_UI.RequierePermiso(btnActivar, "PRO_BAJA");

            Controles_UI.Etiqueta(this, "Buscar producto", 420, 60);
            txtBuscar = Controles_UI.Texto(this, 525, 57, 300);
            Button btnBuscar = Controles_UI.Boton(this, "Buscar", 835, 52, 90, Controles_UI.ColorPrimario);
            dgvProductos = Controles_UI.Grilla(this, 420, 95, 640, 470);

            btnNuevo.Click += (s, e) => LimpiarFormulario();
            btnGuardar.Click += BtnGuardar_Click;
            btnDesactivar.Click += (s, e) => CambiarEstado(false);
            btnActivar.Click += (s, e) => CambiarEstado(true);
            btnBuscar.Click += (s, e) => CargarProductos();
            dgvProductos.SelectionChanged += DgvProductos_SelectionChanged;
            Load += (s, e) =>
            {
                cmbCategoria.DataSource = ctrlProducto.ListarCategorias();
                CargarProductos();
                LimpiarFormulario();
            };
        }

        private void CargarProductos()
        {
            productos = ctrlProducto.ListarProductos(txtBuscar.Text);
            dgvProductos.DataSource = productos.Select(p => new
            {
                Código = p.Codigo,
                Nombre = p.Nombre,
                Categoría = p.Categoria.Nombre,
                Costo = p.PrecioCostoActual,
                Venta = p.PrecioVentaActual,
                Stock = p.Stock.CantidadDisponible,
                Mínimo = p.Stock.StockMinimo,
                Estado = p.EstadoProducto.Nombre
            }).ToList();
            dgvProductos.ClearSelection();
        }

        private void DgvProductos_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvProductos.CurrentRow == null || !dgvProductos.CurrentRow.Selected)
                return;
            seleccionado = productos[dgvProductos.CurrentRow.Index];
            txtCodigo.Text = seleccionado.Codigo;
            txtNombre.Text = seleccionado.Nombre;
            cmbCategoria.SelectedIndex = ((List<Categoria_BE>)cmbCategoria.DataSource).FindIndex(c => c.Id == seleccionado.Categoria.Id);
            numCosto.Value = seleccionado.PrecioCostoActual;
            numVenta.Value = seleccionado.PrecioVentaActual;
            numStock.Value = seleccionado.Stock.CantidadDisponible;
            numStock.Enabled = false;
            numMinimo.Value = seleccionado.Stock.StockMinimo;
            txtDescripcion.Text = seleccionado.Descripcion;
            lblEstado.Text = seleccionado.EstadoProducto.Nombre;
            btnDesactivar.Enabled = seleccionado.EstaActivo();
            btnActivar.Enabled = !seleccionado.EstaActivo();
        }

        private void LimpiarFormulario()
        {
            seleccionado = null;
            txtCodigo.Clear();
            txtNombre.Clear();
            txtDescripcion.Clear();
            if (cmbCategoria.Items.Count > 0)
                cmbCategoria.SelectedIndex = 0;
            numCosto.Value = 0;
            numVenta.Value = 0;
            numStock.Value = 0;
            numStock.Enabled = true;
            numMinimo.Value = 5;
            lblEstado.Text = "Nuevo";
            btnDesactivar.Enabled = false;
            btnActivar.Enabled = false;
            dgvProductos.ClearSelection();
            txtCodigo.Focus();
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            Producto_BE datos = new Producto_BE
            {
                Id = seleccionado != null ? seleccionado.Id : 0,
                Codigo = txtCodigo.Text,
                Nombre = txtNombre.Text,
                Descripcion = txtDescripcion.Text,
                Categoria = (Categoria_BE)cmbCategoria.SelectedItem,
                PrecioCostoActual = numCosto.Value,
                PrecioVentaActual = numVenta.Value
            };

            ResultadoOperacion resultado;
            if (seleccionado == null)
                resultado = ctrlProducto.Registrar(datos, (int)numStock.Value, (int)numMinimo.Value);
            else
                resultado = ctrlProducto.Modificar(datos, (int)numMinimo.Value);

            Controles_UI.MostrarResultado(resultado);
            if (resultado.Exitoso)
            {
                CargarProductos();
                LimpiarFormulario();
            }
        }

        private void CambiarEstado(bool activar)
        {
            if (seleccionado == null)
                return;
            string accion = activar ? "activar" : "desactivar";
            if (!Controles_UI.Confirmar("¿Desea " + accion + " el producto " + seleccionado.Nombre + "?"))
                return;
            Controles_UI.MostrarResultado(ctrlProducto.CambiarEstado(seleccionado.Id, activar));
            CargarProductos();
            LimpiarFormulario();
        }
    }
}
