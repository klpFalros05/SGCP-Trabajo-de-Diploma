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
        private Button btnGuardar, btnBaja, btnReactivar;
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
            Label lblAyuda = Controles_UI.Etiqueta(grpDatos, "El correo es el usuario con el que ingresa el cliente. Al agregar un cliente se genera una clave temporal que deberá cambiar al ingresar.", 15, 235);
            lblAyuda.MaximumSize = new Size(400, 0);
            Controles_UI.LetraNormal(grpDatos);
            lblAyuda.ForeColor = Color.Gray;

            Button btnNuevo = Controles_UI.Boton(this, "Nuevo", 710, 365, 110);
            btnGuardar = Controles_UI.Boton(this, "Guardar", 950, 365, 110, Controles_UI.ColorPrimario);
            Button btnCancelar = Controles_UI.Boton(this, "Cancelar", 830, 365, 110);
            btnBaja = Controles_UI.Boton(this, "Dar de baja", 830, 405, 110, Controles_UI.ColorPeligro);
            btnReactivar = Controles_UI.Boton(this, "Reactivar", 950, 405, 110, Controles_UI.ColorExito);
            // Permisos granulares: cada botón pide su propia acción
            Controles_UI.RequierePermiso(btnNuevo, "CLI_AGREGAR");
            Controles_UI.RequierePermiso(btnGuardar, "CLI_AGREGAR", "CLI_MODIFICAR");
            Controles_UI.RequierePermiso(btnBaja, "CLI_BAJA");
            Controles_UI.RequierePermiso(btnReactivar, "CLI_BAJA");

            btnBuscar.Click += (s, e) => Cargar();
            btnGuardar.Click += BtnGuardar_Click;
            btnCancelar.Click += (s, e) => Limpiar();
            btnNuevo.Click += (s, e) =>
            {
                Limpiar();
                txtNombre.Focus();
            };
            btnBaja.Click += (s, e) => CambiarEstado(false);
            btnReactivar.Click += (s, e) => CambiarEstado(true);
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
            bool activo = seleccionado.Usuario.EstadoUsuario.Nombre == "Activo";
            btnBaja.Enabled = activo;
            btnReactivar.Enabled = !activo;
        }

        // Sin cliente seleccionado, Guardar da de alta un cliente nuevo
        private void Limpiar()
        {
            seleccionado = null;
            txtNombre.Clear();
            txtApellido.Clear();
            txtTelefono.Clear();
            txtCorreo.Clear();
            lblEstado.Text = "-";
            lblAlta.Text = "-";
            btnBaja.Enabled = false;
            btnReactivar.Enabled = false;
            dgvClientes.ClearSelection();
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            ResultadoOperacion resultado = seleccionado == null
                ? ctrlCliente.Agregar(txtNombre.Text, txtApellido.Text, txtTelefono.Text, txtCorreo.Text)
                : ctrlCliente.Modificar(seleccionado.Id, txtNombre.Text, txtApellido.Text, txtTelefono.Text, txtCorreo.Text);
            Controles_UI.MostrarResultado(resultado);
            if (resultado.Exitoso)
            {
                Cargar();
                Limpiar();
            }
        }

        private void CambiarEstado(bool activar)
        {
            if (seleccionado == null)
                return;
            string accion = activar ? "reactivar" : "dar de baja";
            if (!Controles_UI.Confirmar("¿Desea " + accion + " al cliente " + seleccionado.Nombre + " " + seleccionado.Apellido + "?"))
                return;
            ResultadoOperacion resultado = ctrlCliente.CambiarEstado(seleccionado.Id, activar);
            Controles_UI.MostrarResultado(resultado);
            if (resultado.Exitoso)
            {
                Cargar();
                Limpiar();
            }
        }
    }
}
