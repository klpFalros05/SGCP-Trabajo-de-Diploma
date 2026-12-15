using SGCP.BE;
using SGCP.BLL;

namespace SGCP.UI
{
    public class FrmProveedores_UI : Form
    {
        private CtrlProveedor_BLL ctrlProveedor = new CtrlProveedor_BLL();
        private List<Proveedor_BE> proveedores = new List<Proveedor_BE>();
        private Proveedor_BE seleccionado;

        private TextBox txtBuscar, txtCodigo, txtRazonSocial, txtCuit, txtTelefono, txtCorreo, txtDireccion, txtCiudad, txtContacto, txtObservaciones;
        private ComboBox cmbFiltroEstado, cmbProvincia;
        private Label lblEstado;
        private Button btnDesactivar, btnActivar;
        private DataGridView dgvProveedores;

        private readonly string[] provincias =
        {
            "Buenos Aires", "CABA", "Catamarca", "Chaco", "Chubut", "Córdoba", "Corrientes", "Entre Ríos", "Formosa",
            "Jujuy", "La Pampa", "La Rioja", "Mendoza", "Misiones", "Neuquén", "Río Negro", "Salta", "San Juan",
            "San Luis", "Santa Cruz", "Santa Fe", "Santiago del Estero", "Tierra del Fuego", "Tucumán"
        };

        public FrmProveedores_UI()
        {
            Controles_UI.ConfigurarPantalla(this);
            Controles_UI.Titulo(this, "Gestión de proveedores");

            GroupBox grpBuscar = Controles_UI.Grupo(this, "Buscar proveedor", 20, 50, 560, 580);
            Controles_UI.Etiqueta(grpBuscar, "Razón social, CUIT o código", 15, 28);
            txtBuscar = Controles_UI.Texto(grpBuscar, 15, 48, 260);
            cmbFiltroEstado = Controles_UI.Combo(grpBuscar, 285, 48, 120);
            cmbFiltroEstado.Items.AddRange(new object[] { "Todos", "Activos", "Inactivos" });
            cmbFiltroEstado.SelectedIndex = 0;
            Button btnBuscar = Controles_UI.Boton(grpBuscar, "Buscar", 420, 43, 120, Controles_UI.ColorPrimario);
            dgvProveedores = Controles_UI.Grilla(grpBuscar, 15, 85, 530, 480);
            Controles_UI.LetraNormal(grpBuscar);

            GroupBox grpDatos = Controles_UI.Grupo(this, "Datos del proveedor", 595, 50, 465, 530);
            int y = 30;
            txtCodigo = CampoTexto(grpDatos, "Código", ref y, true);
            txtRazonSocial = CampoTexto(grpDatos, "Razón social *", ref y);
            txtCuit = CampoTexto(grpDatos, "CUIT * (30-12345678-9)", ref y);
            txtTelefono = CampoTexto(grpDatos, "Teléfono *", ref y);
            txtCorreo = CampoTexto(grpDatos, "Correo electrónico", ref y);
            txtDireccion = CampoTexto(grpDatos, "Dirección", ref y);
            txtCiudad = CampoTexto(grpDatos, "Ciudad", ref y);
            Controles_UI.Etiqueta(grpDatos, "Provincia", 15, y + 3);
            cmbProvincia = Controles_UI.Combo(grpDatos, 175, y, 270);
            cmbProvincia.Items.AddRange(provincias);
            y += 35;
            txtContacto = CampoTexto(grpDatos, "Nombre de contacto", ref y);
            Controles_UI.Etiqueta(grpDatos, "Observaciones", 15, y + 3);
            txtObservaciones = Controles_UI.TextoMultilinea(grpDatos, 175, y, 270, 60);
            y += 70;
            Controles_UI.Etiqueta(grpDatos, "Estado", 15, y);
            lblEstado = Controles_UI.Etiqueta(grpDatos, "Nuevo", 175, y, true);
            Controles_UI.LetraNormal(grpDatos);

            Button btnNuevo = Controles_UI.Boton(this, "Nuevo", 595, 590, 100);
            Button btnGuardar = Controles_UI.Boton(this, "Guardar", 705, 590, 110, Controles_UI.ColorPrimario);
            btnDesactivar = Controles_UI.Boton(this, "Desactivar", 825, 590, 110, Controles_UI.ColorPeligro);
            btnActivar = Controles_UI.Boton(this, "Activar", 945, 590, 110, Controles_UI.ColorExito);
            // Permisos granulares: cada botón pide su propia acción
            Controles_UI.RequierePermiso(btnNuevo, "PRV_AGREGAR");
            Controles_UI.RequierePermiso(btnGuardar, "PRV_AGREGAR", "PRV_MODIFICAR");
            Controles_UI.RequierePermiso(btnDesactivar, "PRV_BAJA");
            Controles_UI.RequierePermiso(btnActivar, "PRV_BAJA");

            btnBuscar.Click += (s, e) => CargarProveedores();
            btnNuevo.Click += (s, e) => LimpiarFormulario();
            btnGuardar.Click += BtnGuardar_Click;
            btnDesactivar.Click += (s, e) => CambiarEstado(false);
            btnActivar.Click += (s, e) => CambiarEstado(true);
            dgvProveedores.SelectionChanged += (s, e) => MostrarSeleccionado();
            Load += (s, e) =>
            {
                CargarProveedores();
                LimpiarFormulario();
            };
        }

        private TextBox CampoTexto(GroupBox grupo, string etiqueta, ref int y, bool soloLectura = false)
        {
            Controles_UI.Etiqueta(grupo, etiqueta, 15, y + 3);
            TextBox txt = Controles_UI.Texto(grupo, 175, y, 270, soloLectura);
            y += 35;
            return txt;
        }

        private void CargarProveedores()
        {
            proveedores = ctrlProveedor.Listar(txtBuscar.Text, false);
            if (cmbFiltroEstado.SelectedIndex == 1)
                proveedores = proveedores.Where(p => p.Activo).ToList();
            if (cmbFiltroEstado.SelectedIndex == 2)
                proveedores = proveedores.Where(p => !p.Activo).ToList();
            dgvProveedores.DataSource = proveedores.Select(p => new
            {
                Código = p.Codigo,
                RazónSocial = p.RazonSocial,
                CUIT = p.Cuit,
                Ciudad = p.Ciudad,
                Estado = p.Activo ? "Activo" : "Inactivo"
            }).ToList();
            if (dgvProveedores.Columns.Count > 1)
                dgvProveedores.Columns[1].HeaderText = "Razón social";
            dgvProveedores.ClearSelection();
        }

        private void MostrarSeleccionado()
        {
            if (dgvProveedores.CurrentRow == null || !dgvProveedores.CurrentRow.Selected)
                return;
            seleccionado = proveedores[dgvProveedores.CurrentRow.Index];
            txtCodigo.Text = seleccionado.Codigo;
            txtRazonSocial.Text = seleccionado.RazonSocial;
            txtCuit.Text = seleccionado.Cuit;
            txtTelefono.Text = seleccionado.Telefono;
            txtCorreo.Text = seleccionado.CorreoElectronico;
            txtDireccion.Text = seleccionado.Direccion;
            txtCiudad.Text = seleccionado.Ciudad;
            cmbProvincia.SelectedItem = seleccionado.Provincia;
            txtContacto.Text = seleccionado.NombreContacto;
            txtObservaciones.Text = seleccionado.Observaciones;
            lblEstado.Text = seleccionado.Activo ? "Activo" : "Inactivo";
            btnDesactivar.Enabled = seleccionado.Activo;
            btnActivar.Enabled = !seleccionado.Activo;
        }

        private void LimpiarFormulario()
        {
            seleccionado = null;
            foreach (TextBox txt in new[] { txtCodigo, txtRazonSocial, txtCuit, txtTelefono, txtCorreo, txtDireccion, txtCiudad, txtContacto, txtObservaciones })
                txt.Clear();
            cmbProvincia.SelectedIndex = -1;
            lblEstado.Text = "Nuevo";
            btnDesactivar.Enabled = false;
            btnActivar.Enabled = false;
            dgvProveedores.ClearSelection();
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            Proveedor_BE datos = new Proveedor_BE
            {
                Id = seleccionado != null ? seleccionado.Id : 0,
                RazonSocial = txtRazonSocial.Text,
                Cuit = txtCuit.Text,
                Telefono = txtTelefono.Text,
                CorreoElectronico = txtCorreo.Text,
                Direccion = txtDireccion.Text,
                Ciudad = txtCiudad.Text,
                Provincia = cmbProvincia.Text,
                NombreContacto = txtContacto.Text,
                Observaciones = txtObservaciones.Text
            };
            ResultadoOperacion resultado = seleccionado == null ? ctrlProveedor.Registrar(datos) : ctrlProveedor.Modificar(datos);
            Controles_UI.MostrarResultado(resultado);
            if (resultado.Exitoso)
            {
                CargarProveedores();
                LimpiarFormulario();
            }
        }

        private void CambiarEstado(bool activar)
        {
            if (seleccionado == null)
                return;
            string mensaje = activar ? "¿Desea activar el proveedor " + seleccionado.RazonSocial + "?"
                                     : "¿Desea desactivar el proveedor " + seleccionado.RazonSocial + "? No podrá usarse en nuevas órdenes de compra.";
            if (!Controles_UI.Confirmar(mensaje))
                return;
            Controles_UI.MostrarResultado(ctrlProveedor.CambiarEstado(seleccionado.Id, activar));
            CargarProveedores();
            LimpiarFormulario();
        }
    }
}
