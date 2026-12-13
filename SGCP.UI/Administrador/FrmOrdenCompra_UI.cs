using SGCP.BE;
using SGCP.BLL;

namespace SGCP.UI
{
    public class FrmOrdenCompra_UI : Form
    {
        private CtrlOrdenCompra_BLL ctrlOrden = new CtrlOrdenCompra_BLL();
        private List<ItemOrdenCompra_BE> items = new List<ItemOrdenCompra_BE>();
        private ComboBox cmbProveedor, cmbProducto;
        private TextBox txtObservaciones;
        private NumericUpDown numCantidad, numPrecio;
        private DataGridView dgvItems;
        private Label lblTotal;

        public FrmOrdenCompra_UI()
        {
            Controles_UI.ConfigurarPantalla(this);
            Controles_UI.Titulo(this, "Registrar orden de compra");

            GroupBox grpOrden = Controles_UI.Grupo(this, "Datos de la orden de compra", 20, 50, 1040, 105);
            Controles_UI.Etiqueta(grpOrden, "Proveedor *", 15, 32);
            cmbProveedor = Controles_UI.Combo(grpOrden, 110, 28, 300);
            Controles_UI.Etiqueta(grpOrden, "Fecha", 440, 32);
            Controles_UI.Etiqueta(grpOrden, DateTime.Today.ToString("dd/MM/yyyy"), 490, 32, true);
            Controles_UI.Etiqueta(grpOrden, "Estado", 600, 32);
            Controles_UI.Etiqueta(grpOrden, "Pendiente", 650, 32, true);
            Controles_UI.Etiqueta(grpOrden, "Observaciones", 15, 70);
            txtObservaciones = Controles_UI.Texto(grpOrden, 110, 66, 900);
            Controles_UI.LetraNormal(grpOrden);

            GroupBox grpDetalle = Controles_UI.Grupo(this, "Detalle de productos", 20, 165, 1040, 400);
            Controles_UI.Etiqueta(grpDetalle, "Producto", 15, 32);
            cmbProducto = Controles_UI.Combo(grpDetalle, 80, 28, 260);
            Controles_UI.Etiqueta(grpDetalle, "Cantidad", 360, 32);
            numCantidad = Controles_UI.Numero(grpDetalle, 425, 28, 80, 0, 100000);
            numCantidad.Minimum = 1;
            Controles_UI.Etiqueta(grpDetalle, "Precio de costo", 525, 32);
            numPrecio = Controles_UI.Numero(grpDetalle, 625, 28, 120, 2, 100000000);
            Button btnAgregar = Controles_UI.Boton(grpDetalle, "Agregar producto", 760, 24, 130, Controles_UI.ColorPrimario);
            Button btnQuitar = Controles_UI.Boton(grpDetalle, "Quitar", 900, 24, 120, Controles_UI.ColorPeligro);
            dgvItems = Controles_UI.Grilla(grpDetalle, 15, 70, 1005, 315);
            Controles_UI.LetraNormal(grpDetalle);

            Controles_UI.Etiqueta(this, "Total de la orden:", 760, 585, true);
            lblTotal = Controles_UI.Etiqueta(this, "$ 0,00", 880, 580, true);
            lblTotal.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            Button btnGuardar = Controles_UI.Boton(this, "Guardar orden", 20, 580, 140, Controles_UI.ColorPrimario);
            Button btnLimpiar = Controles_UI.Boton(this, "Limpiar", 170, 580, 100);

            cmbProducto.SelectedIndexChanged += (s, e) =>
            {
                if (cmbProducto.SelectedItem is Producto_BE p)
                    numPrecio.Value = p.PrecioCostoActual;
            };
            btnAgregar.Click += BtnAgregar_Click;
            btnQuitar.Click += BtnQuitar_Click;
            btnGuardar.Click += BtnGuardar_Click;
            btnLimpiar.Click += (s, e) => Limpiar();
            Load += (s, e) =>
            {
                cmbProveedor.DataSource = new CtrlProveedor_BLL().Listar("", true);
                cmbProveedor.SelectedIndex = -1;
                cmbProducto.DataSource = new CtrlProducto_BLL().ListarProductosActivos();
            };
        }

        private void BtnAgregar_Click(object sender, EventArgs e)
        {
            if (!(cmbProducto.SelectedItem is Producto_BE producto))
                return;
            if (numPrecio.Value <= 0)
            {
                Controles_UI.Aviso("El precio de costo debe ser mayor a cero.");
                return;
            }
            if (items.Any(i => i.Producto.Id == producto.Id))
            {
                Controles_UI.Aviso("El producto ya fue agregado a la orden.");
                return;
            }
            ItemOrdenCompra_BE item = new ItemOrdenCompra_BE { Producto = producto, CantidadSolicitada = (int)numCantidad.Value, PrecioCosto = numPrecio.Value };
            item.CalcularSubtotal();
            items.Add(item);
            MostrarItems();
        }

        private void BtnQuitar_Click(object sender, EventArgs e)
        {
            if (dgvItems.CurrentRow == null || items.Count == 0)
                return;
            items.RemoveAt(dgvItems.CurrentRow.Index);
            MostrarItems();
        }

        private void MostrarItems()
        {
            dgvItems.DataSource = items.Select(i => new
            {
                Producto = i.Producto.Nombre,
                Categoría = i.Producto.Categoria.Nombre,
                Cantidad = i.CantidadSolicitada,
                PrecioCosto = i.PrecioCosto,
                Subtotal = i.Subtotal
            }).ToList();
            if (dgvItems.Columns.Count > 3)
                dgvItems.Columns[3].HeaderText = "Precio de costo";
            lblTotal.Text = items.Sum(i => i.Subtotal).ToString("C2");
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            ResultadoOperacion resultado = ctrlOrden.RegistrarOrden((Proveedor_BE)cmbProveedor.SelectedItem, txtObservaciones.Text, items);
            Controles_UI.MostrarResultado(resultado);
            if (resultado.Exitoso)
                Limpiar();
        }

        private void Limpiar()
        {
            items.Clear();
            MostrarItems();
            cmbProveedor.SelectedIndex = -1;
            txtObservaciones.Clear();
            numCantidad.Value = 1;
        }
    }
}
