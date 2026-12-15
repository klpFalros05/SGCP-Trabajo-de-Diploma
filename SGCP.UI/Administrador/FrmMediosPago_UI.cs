using SGCP.BE;
using SGCP.BLL;

namespace SGCP.UI
{
    public class FrmMediosPago_UI : Form
    {
        private CtrlMedioPago_BLL ctrlMedioPago = new CtrlMedioPago_BLL();
        private List<MedioPago_BE> medios = new List<MedioPago_BE>();
        private MedioPago_BE seleccionado;
        private TextBox txtNombre;
        private Label lblEstado;
        private DataGridView dgvMedios;
        private Button btnDeshabilitar, btnHabilitar;

        public FrmMediosPago_UI()
        {
            Controles_UI.ConfigurarPantalla(this);
            Controles_UI.Titulo(this, "Medios de pago");

            dgvMedios = Controles_UI.Grilla(this, 20, 60, 480, 400);

            GroupBox grpDatos = Controles_UI.Grupo(this, "Datos del medio de pago", 515, 55, 445, 160);
            Controles_UI.Etiqueta(grpDatos, "Nombre *", 15, 33);
            txtNombre = Controles_UI.Texto(grpDatos, 110, 30, 315);
            Controles_UI.Etiqueta(grpDatos, "Estado", 15, 68);
            lblEstado = Controles_UI.Etiqueta(grpDatos, "Nuevo", 110, 68, true);
            Label lblAyuda = Controles_UI.Etiqueta(grpDatos, "Los medios de pago no se eliminan: se deshabilitan para conservar el historial de pagos.", 15, 100);
            lblAyuda.MaximumSize = new Size(410, 0);
            Controles_UI.LetraNormal(grpDatos);
            lblAyuda.ForeColor = Color.Gray;

            Button btnNuevo = Controles_UI.Boton(this, "Nuevo", 515, 230, 90);
            Button btnGuardar = Controles_UI.Boton(this, "Guardar", 612, 230, 100, Controles_UI.ColorPrimario);
            btnDeshabilitar = Controles_UI.Boton(this, "Deshabilitar", 719, 230, 115, Controles_UI.ColorPeligro);
            btnHabilitar = Controles_UI.Boton(this, "Habilitar", 841, 230, 115, Controles_UI.ColorExito);
            // Permisos granulares: cada botón pide su propia acción
            Controles_UI.RequierePermiso(btnNuevo, "MPA_AGREGAR");
            Controles_UI.RequierePermiso(btnGuardar, "MPA_AGREGAR", "MPA_MODIFICAR");
            Controles_UI.RequierePermiso(btnDeshabilitar, "MPA_BAJA");
            Controles_UI.RequierePermiso(btnHabilitar, "MPA_BAJA");

            btnNuevo.Click += (s, e) => Limpiar();
            btnGuardar.Click += BtnGuardar_Click;
            btnDeshabilitar.Click += (s, e) => CambiarEstado(false);
            btnHabilitar.Click += (s, e) => CambiarEstado(true);
            dgvMedios.SelectionChanged += (s, e) => MostrarSeleccionado();
            Load += (s, e) =>
            {
                Cargar();
                Limpiar();
            };
        }

        private void Cargar()
        {
            medios = ctrlMedioPago.Listar();
            dgvMedios.DataSource = medios.Select(m => new { Nombre = m.Nombre, Estado = m.Activo ? "Habilitado" : "Deshabilitado" }).ToList();
            dgvMedios.ClearSelection();
        }

        private void MostrarSeleccionado()
        {
            if (dgvMedios.CurrentRow == null || !dgvMedios.CurrentRow.Selected)
                return;
            seleccionado = medios[dgvMedios.CurrentRow.Index];
            txtNombre.Text = seleccionado.Nombre;
            lblEstado.Text = seleccionado.Activo ? "Habilitado" : "Deshabilitado";
            btnDeshabilitar.Enabled = seleccionado.Activo;
            btnHabilitar.Enabled = !seleccionado.Activo;
        }

        private void Limpiar()
        {
            seleccionado = null;
            txtNombre.Clear();
            lblEstado.Text = "Nuevo";
            btnDeshabilitar.Enabled = false;
            btnHabilitar.Enabled = false;
            dgvMedios.ClearSelection();
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            MedioPago_BE datos = new MedioPago_BE { Id = seleccionado != null ? seleccionado.Id : 0, Nombre = txtNombre.Text };
            ResultadoOperacion resultado = ctrlMedioPago.Guardar(datos);
            Controles_UI.MostrarResultado(resultado);
            if (resultado.Exitoso)
            {
                Cargar();
                Limpiar();
            }
        }

        private void CambiarEstado(bool habilitar)
        {
            if (seleccionado == null)
                return;
            Controles_UI.MostrarResultado(ctrlMedioPago.CambiarEstado(seleccionado.Id, habilitar));
            Cargar();
            Limpiar();
        }
    }
}
