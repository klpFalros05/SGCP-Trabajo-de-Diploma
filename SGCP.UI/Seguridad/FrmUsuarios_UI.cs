using SGCP.BE;
using SGCP.BLL;

namespace SGCP.UI
{
    public class FrmUsuarios_UI : Form
    {
        private CtrlUsuario_BLL ctrlUsuario = new CtrlUsuario_BLL();
        private List<Usuario_BE> usuarios = new List<Usuario_BE>();
        private List<Grupo_BE> grupos = new List<Grupo_BE>();
        private Usuario_BE seleccionado;

        private TextBox txtBuscar, txtNombreUsuario, txtCorreo;
        private ComboBox cmbEstado;
        private CheckedListBox clbGrupos;
        private Label lblAlta, lblIntentos;
        private Button btnEliminar, btnResetear;
        private DataGridView dgvUsuarios;

        public FrmUsuarios_UI()
        {
            Controles_UI.ConfigurarPantalla(this);
            Controles_UI.Titulo(this, "Gestión de usuarios");

            GroupBox grpBuscar = Controles_UI.Grupo(this, "Usuarios", 20, 50, 590, 580);
            Controles_UI.Etiqueta(grpBuscar, "Nombre de usuario o correo", 15, 28);
            txtBuscar = Controles_UI.Texto(grpBuscar, 15, 48, 400);
            Button btnBuscar = Controles_UI.Boton(grpBuscar, "Buscar", 430, 43, 140, Controles_UI.ColorPrimario);
            dgvUsuarios = Controles_UI.Grilla(grpBuscar, 15, 85, 560, 480);
            Controles_UI.LetraNormal(grpBuscar);

            GroupBox grpDatos = Controles_UI.Grupo(this, "Datos del usuario", 625, 50, 435, 530);
            Controles_UI.Etiqueta(grpDatos, "Nombre de usuario *", 15, 33);
            txtNombreUsuario = Controles_UI.Texto(grpDatos, 160, 30, 255);
            Controles_UI.Etiqueta(grpDatos, "Correo electrónico *", 15, 68);
            txtCorreo = Controles_UI.Texto(grpDatos, 160, 65, 255);
            Controles_UI.Etiqueta(grpDatos, "Estado", 15, 103);
            cmbEstado = Controles_UI.Combo(grpDatos, 160, 100, 255);
            Controles_UI.Etiqueta(grpDatos, "Fecha de alta", 15, 138);
            lblAlta = Controles_UI.Etiqueta(grpDatos, "-", 160, 138);
            Controles_UI.Etiqueta(grpDatos, "Intentos fallidos", 15, 163);
            lblIntentos = Controles_UI.Etiqueta(grpDatos, "-", 160, 163);
            Controles_UI.Etiqueta(grpDatos, "Grupos * (definen los permisos)", 15, 195);
            clbGrupos = new CheckedListBox { Location = new Point(15, 215), Size = new Size(400, 230), CheckOnClick = true };
            grpDatos.Controls.Add(clbGrupos);
            Label lblAyuda = Controles_UI.Etiqueta(grpDatos, "Al crear un usuario se genera una clave temporal que deberá cambiar al ingresar.", 15, 455);
            lblAyuda.MaximumSize = new Size(400, 0);
            Controles_UI.LetraNormal(grpDatos);
            lblAyuda.ForeColor = Color.Gray;

            Button btnNuevo = Controles_UI.Boton(this, "Nuevo", 625, 590, 90);
            Button btnGuardar = Controles_UI.Boton(this, "Guardar", 722, 590, 100, Controles_UI.ColorPrimario);
            btnResetear = Controles_UI.Boton(this, "Resetear clave", 829, 590, 115);
            btnEliminar = Controles_UI.Boton(this, "Dar de baja", 951, 590, 109, Controles_UI.ColorPeligro);
            // Permisos granulares: cada botón pide su propia acción
            Controles_UI.RequierePermiso(btnNuevo, "USU_AGREGAR");
            Controles_UI.RequierePermiso(btnGuardar, "USU_AGREGAR", "USU_MODIFICAR");
            Controles_UI.RequierePermiso(btnResetear, "USU_RESETEAR_CLAVE");
            Controles_UI.RequierePermiso(btnEliminar, "USU_BAJA");

            btnBuscar.Click += (s, e) => CargarUsuarios();
            txtBuscar.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) CargarUsuarios(); };
            btnNuevo.Click += (s, e) => LimpiarFormulario();
            btnGuardar.Click += BtnGuardar_Click;
            btnResetear.Click += BtnResetear_Click;
            btnEliminar.Click += BtnEliminar_Click;
            dgvUsuarios.SelectionChanged += (s, e) => MostrarSeleccionado();
            Load += (s, e) =>
            {
                grupos = ctrlUsuario.ListarGrupos();
                clbGrupos.Items.AddRange(grupos.ToArray());
                cmbEstado.Items.AddRange(ctrlUsuario.ListarEstados().ToArray());
                CargarUsuarios();
                LimpiarFormulario();
            };
        }

        private void CargarUsuarios()
        {
            usuarios = ctrlUsuario.Listar(txtBuscar.Text);
            dgvUsuarios.DataSource = usuarios.Select(u => new
            {
                Usuario = u.NombreUsuario,
                Correo = u.Correo,
                Grupos = string.Join(", ", u.Grupos.Select(g => g.Nombre)),
                Estado = u.EstadoUsuario.Nombre
            }).ToList();
            dgvUsuarios.ClearSelection();
        }

        private void MostrarSeleccionado()
        {
            if (dgvUsuarios.CurrentRow == null || !dgvUsuarios.CurrentRow.Selected)
                return;
            seleccionado = usuarios[dgvUsuarios.CurrentRow.Index];
            txtNombreUsuario.Text = seleccionado.NombreUsuario;
            txtNombreUsuario.ReadOnly = true;
            txtCorreo.Text = seleccionado.Correo;
            cmbEstado.Enabled = true;
            cmbEstado.SelectedIndex = cmbEstado.Items.Cast<EstadoUsuario_BE>().ToList().FindIndex(e => e.Id == seleccionado.EstadoUsuario.Id);
            lblAlta.Text = seleccionado.FechaAlta.ToString("dd/MM/yyyy");
            lblIntentos.Text = seleccionado.IntentosFallidos + " de " + Usuario_BE.MaximoIntentos;
            for (int i = 0; i < clbGrupos.Items.Count; i++)
                clbGrupos.SetItemChecked(i, seleccionado.Grupos.Any(g => g.Id == ((Grupo_BE)clbGrupos.Items[i]).Id));
            btnEliminar.Enabled = seleccionado.EstadoUsuario.Nombre != "Inactivo";
            btnResetear.Enabled = true;
        }

        private void LimpiarFormulario()
        {
            seleccionado = null;
            txtNombreUsuario.Clear();
            txtNombreUsuario.ReadOnly = false;
            txtCorreo.Clear();
            cmbEstado.SelectedIndex = -1;
            cmbEstado.Enabled = false;
            lblAlta.Text = "-";
            lblIntentos.Text = "-";
            for (int i = 0; i < clbGrupos.Items.Count; i++)
                clbGrupos.SetItemChecked(i, false);
            btnEliminar.Enabled = false;
            btnResetear.Enabled = false;
            dgvUsuarios.ClearSelection();
        }

        private List<int> GruposMarcados()
        {
            return clbGrupos.CheckedItems.Cast<Grupo_BE>().Select(g => g.Id).ToList();
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            ResultadoOperacion resultado;
            if (seleccionado == null)
                resultado = ctrlUsuario.Agregar(txtNombreUsuario.Text, txtCorreo.Text, GruposMarcados());
            else
                resultado = ctrlUsuario.Modificar(seleccionado.Id, txtCorreo.Text, GruposMarcados(), (EstadoUsuario_BE)cmbEstado.SelectedItem);
            Controles_UI.MostrarResultado(resultado);
            if (resultado.Exitoso)
            {
                CargarUsuarios();
                LimpiarFormulario();
            }
        }

        private void BtnResetear_Click(object sender, EventArgs e)
        {
            if (seleccionado == null || !Controles_UI.Confirmar("¿Desea generar una clave temporal para " + seleccionado.NombreUsuario + "?"))
                return;
            Controles_UI.MostrarResultado(ctrlUsuario.ResetearClave(seleccionado.Id));
            CargarUsuarios();
            LimpiarFormulario();
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (seleccionado == null || !Controles_UI.Confirmar("¿Desea dar de baja al usuario " + seleccionado.NombreUsuario + "? No podrá iniciar sesión, pero se conserva su historial."))
                return;
            Controles_UI.MostrarResultado(ctrlUsuario.Eliminar(seleccionado.Id));
            CargarUsuarios();
            LimpiarFormulario();
        }
    }
}
