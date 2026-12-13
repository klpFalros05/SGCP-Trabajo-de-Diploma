using SGCP.BE;
using SGCP.BLL;

namespace SGCP.UI
{
    public class FrmClientes_UI : Form
    {
        private CtrlCliente_BLL ctrlCliente = new CtrlCliente_BLL();
        private List<Cliente_BE> clientes = new List<Cliente_BE>();
        private Cliente_BE seleccionado;

        private TextBox txtBuscar, txtNombre, txtApellido, txtTelefono, txtCorreo;
        private Label lblEstado, lblAlta;
        private Button btnGuardar;
        private DataGridView dgvClientes;

        public FrmClientes_UI()
        {
            Controles_UI.ConfigurarPantalla(this);
            Controles_UI.Titulo(this, "Clientes");

            GroupBox grpBuscar = Controles_UI.Grupo(this, "Clientes registrados", 20, 50, 590, 580);
            Controles_UI.Etiqueta(grpBuscar, "Nombre, apellido o correo", 15, 28);
            txtBuscar = Controles_UI.Texto(grpBuscar, 15, 48, 400);
            Button btnBuscar = Controles_UI.Boton(grpBuscar, "Buscar", 430, 43, 140, Controles_UI.ColorPrimario);
            dgvClientes = Controles_UI.Grilla(grpBuscar, 15, 85, 560, 480);
            Controles_UI.LetraNormal(grpBuscar);

            GroupBox grpDatos = Controles_UI.Grupo(this, "Datos del cliente", 625, 50, 435, 300);
            Controles_UI.Etiqueta(grpDatos, "Nombre *", 15, 33);
            txtNombre = Controles_UI.Texto(grpDatos, 160, 30, 255);
            Controles_UI.Etiqueta(grpDatos, "Apellido *", 15, 68);
            txtApellido = Controles_UI.Texto(grpDatos, 160, 65, 255);
            Controles_UI.Etiqueta(grpDatos, "Teléfono", 15, 103);
            txtTelefono = Controles_UI.Texto(grpDatos, 160, 100, 255);
            Controles_UI.Etiqueta(grpDatos, "Correo electrónico *", 15, 138);
            txtCorreo = Controles_UI.Texto(grpDatos, 160, 135, 255);
            Controles_UI.Etiqueta(grpDatos, "Estado del usuario", 15, 173);
            lblEstado = Controles_UI.Etiqueta(grpDatos, "-", 160, 173);
            Controles_UI.Etiqueta(grpDatos, "Cliente desde", 15, 198);
            lblAlta = Controles_UI.Etiqueta(grpDatos, "-", 160, 198);
            Label lblAyuda = Controles_UI.Etiqueta(grpDatos, "El correo es el usuario con el que ingresa el cliente. El estado y la clave se manejan desde Usuarios.", 15, 235);
            lblAyuda.MaximumSize = new Size(400, 0);
            Controles_UI.LetraNormal(grpDatos);
            lblAyuda.ForeColor = Color.Gray;

            btnGuardar = Controles_UI.Boton(this, "Guardar", 950, 365, 110, Controles_UI.ColorPrimario);
            Button btnCancelar = Controles_UI.Boton(this, "Cancelar", 830, 365, 110);

            btnBuscar.Click += (s, e) => Cargar();
            btnGuardar.Click += BtnGuardar_Click;
            btnCancelar.Click += (s, e) => Limpiar();
            dgvClientes.SelectionChanged += (s, e) => MostrarSeleccionado();
            Load += (s, e) =>
            {
                Cargar();
                Limpiar();
            };
        }

        private void Cargar()
        {
            clientes = ctrlCliente.Listar(txtBuscar.Text);
            dgvClientes.DataSource = clientes.Select(c => new
            {
                Apellido = c.Apellido,
                Nombre = c.Nombre,
                Teléfono = c.Telefono,
                Correo = c.Usuario.Correo,
                Estado = c.Usuario.EstadoUsuario.Nombre
            }).ToList();
            dgvClientes.ClearSelection();
        }

        private void MostrarSeleccionado()
        {
            if (dgvClientes.CurrentRow == null || !dgvClientes.CurrentRow.Selected)
                return;
            seleccionado = clientes[dgvClientes.CurrentRow.Index];
            txtNombre.Text = seleccionado.Nombre;
            txtApellido.Text = seleccionado.Apellido;
            txtTelefono.Text = seleccionado.Telefono;
            txtCorreo.Text = seleccionado.Usuario.Correo;
            lblEstado.Text = seleccionado.Usuario.EstadoUsuario.Nombre;
            lblAlta.Text = seleccionado.Usuario.FechaAlta.ToString("dd/MM/yyyy");
            btnGuardar.Enabled = true;
        }

        // Los clientes se dan de alta solos al registrarse, por eso aquí solo se modifican
        private void Limpiar()
        {
            seleccionado = null;
            txtNombre.Clear();
            txtApellido.Clear();
            txtTelefono.Clear();
            txtCorreo.Clear();
            lblEstado.Text = "-";
            lblAlta.Text = "-";
            btnGuardar.Enabled = false;
            dgvClientes.ClearSelection();
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            if (seleccionado == null)
                return;
            ResultadoOperacion resultado = ctrlCliente.Modificar(seleccionado.Id, txtNombre.Text, txtApellido.Text, txtTelefono.Text, txtCorreo.Text);
            Controles_UI.MostrarResultado(resultado);
            if (resultado.Exitoso)
            {
                Cargar();
                Limpiar();
            }
        }
    }
}
