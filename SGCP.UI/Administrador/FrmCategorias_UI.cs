using SGCP.BE;
using SGCP.BLL;

namespace SGCP.UI
{
    public class FrmCategorias_UI : Form
    {
        private CtrlCategoria_BLL ctrlCategoria = new CtrlCategoria_BLL();
        private List<Categoria_BE> categorias = new List<Categoria_BE>();
        private Categoria_BE seleccionada;
        private TextBox txtCodigo, txtNombre, txtDescripcion;
        private DataGridView dgvCategorias;
        private Button btnEliminar;

        public FrmCategorias_UI()
        {
            Controles_UI.ConfigurarPantalla(this);
            Controles_UI.Titulo(this, "Categorías de productos");

            dgvCategorias = Controles_UI.Grilla(this, 20, 60, 560, 560);

            GroupBox grpDatos = Controles_UI.Grupo(this, "Datos de la categoría", 595, 55, 465, 250);
            Controles_UI.Etiqueta(grpDatos, "Código *", 15, 33);
            txtCodigo = Controles_UI.Texto(grpDatos, 130, 30, 120);
            Controles_UI.Etiqueta(grpDatos, "Nombre *", 15, 68);
            txtNombre = Controles_UI.Texto(grpDatos, 130, 65, 315);
            Controles_UI.Etiqueta(grpDatos, "Descripción", 15, 103);
            txtDescripcion = Controles_UI.TextoMultilinea(grpDatos, 130, 100, 315, 80);
            Label lblAyuda = Controles_UI.Etiqueta(grpDatos, "Solo se pueden eliminar categorías sin productos.", 15, 200);
            Controles_UI.LetraNormal(grpDatos);
            lblAyuda.ForeColor = Color.Gray;

            Button btnNuevo = Controles_UI.Boton(this, "Nuevo", 595, 320, 100);
            Button btnGuardar = Controles_UI.Boton(this, "Guardar", 705, 320, 110, Controles_UI.ColorPrimario);
            btnEliminar = Controles_UI.Boton(this, "Eliminar", 825, 320, 110, Controles_UI.ColorPeligro);
            // Permisos granulares: cada botón pide su propia acción
            Controles_UI.RequierePermiso(btnNuevo, "CTG_AGREGAR");
            Controles_UI.RequierePermiso(btnGuardar, "CTG_AGREGAR", "CTG_MODIFICAR");
            Controles_UI.RequierePermiso(btnEliminar, "CTG_ELIMINAR");

            btnNuevo.Click += (s, e) => Limpiar();
            btnGuardar.Click += BtnGuardar_Click;
            btnEliminar.Click += BtnEliminar_Click;
            dgvCategorias.SelectionChanged += (s, e) => MostrarSeleccionada();
            Load += (s, e) =>
            {
                Cargar();
                Limpiar();
            };
        }

        private void Cargar()
        {
            categorias = ctrlCategoria.Listar();
            dgvCategorias.DataSource = categorias.Select(c => new { Código = c.Codigo, Nombre = c.Nombre, Descripción = c.Descripcion }).ToList();
            dgvCategorias.ClearSelection();
        }

        private void MostrarSeleccionada()
        {
            if (dgvCategorias.CurrentRow == null || !dgvCategorias.CurrentRow.Selected)
                return;
            seleccionada = categorias[dgvCategorias.CurrentRow.Index];
            txtCodigo.Text = seleccionada.Codigo;
            txtNombre.Text = seleccionada.Nombre;
            txtDescripcion.Text = seleccionada.Descripcion;
            btnEliminar.Enabled = true;
        }

        private void Limpiar()
        {
            seleccionada = null;
            txtCodigo.Clear();
            txtNombre.Clear();
            txtDescripcion.Clear();
            btnEliminar.Enabled = false;
            dgvCategorias.ClearSelection();
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            Categoria_BE datos = new Categoria_BE
            {
                Id = seleccionada != null ? seleccionada.Id : 0,
                Codigo = txtCodigo.Text,
                Nombre = txtNombre.Text,
                Descripcion = txtDescripcion.Text
            };
            ResultadoOperacion resultado = ctrlCategoria.Guardar(datos);
            Controles_UI.MostrarResultado(resultado);
            if (resultado.Exitoso)
            {
                Cargar();
                Limpiar();
            }
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (seleccionada == null || !Controles_UI.Confirmar("¿Desea eliminar la categoría " + seleccionada.Nombre + "?"))
                return;
            Controles_UI.MostrarResultado(ctrlCategoria.Eliminar(seleccionada.Id));
            Cargar();
            Limpiar();
        }
    }
}
