using SGCP.BE;
using SGCP.BLL;

namespace SGCP.UI
{
    public class FrmMisDatos_UI : Form
    {
        private CtrlCliente_BLL ctrlCliente = new CtrlCliente_BLL();
        private FrmPrincipalComprador_UI principal;
        private TextBox txtNombre, txtApellido, txtTelefono, txtCorreo;
        private Label lblAlta;

        public FrmMisDatos_UI(FrmPrincipalComprador_UI principal)
        {
            this.principal = principal;
            Controles_UI.ConfigurarPantalla(this);
            Controles_UI.Titulo(this, "Mis datos");

            GroupBox grpDatos = Controles_UI.Grupo(this, "Datos personales", 20, 55, 520, 270);
            Controles_UI.Etiqueta(grpDatos, "Nombre *", 15, 33);
            txtNombre = Controles_UI.Texto(grpDatos, 160, 30, 340);
            Controles_UI.Etiqueta(grpDatos, "Apellido *", 15, 68);
            txtApellido = Controles_UI.Texto(grpDatos, 160, 65, 340);
            Controles_UI.Etiqueta(grpDatos, "Teléfono", 15, 103);
            txtTelefono = Controles_UI.Texto(grpDatos, 160, 100, 340);
            Controles_UI.Etiqueta(grpDatos, "Correo electrónico", 15, 138);
            txtCorreo = Controles_UI.Texto(grpDatos, 160, 135, 340, true);
            Controles_UI.Etiqueta(grpDatos, "Cliente desde", 15, 173);
            lblAlta = Controles_UI.Etiqueta(grpDatos, "-", 160, 173);
            Label lblAyuda = Controles_UI.Etiqueta(grpDatos, "El correo es tu usuario para ingresar. Si necesitás cambiarlo, comunicate con la perfumería.", 15, 210);
            lblAyuda.MaximumSize = new Size(490, 0);
            Controles_UI.LetraNormal(grpDatos);
            lblAyuda.ForeColor = Color.Gray;

            Button btnGuardar = Controles_UI.Boton(this, "Guardar cambios", 390, 340, 150, Controles_UI.ColorPrimario);
            Button btnDeshacer = Controles_UI.Boton(this, "Deshacer", 270, 340, 110);
            btnGuardar.Click += BtnGuardar_Click;
            btnDeshacer.Click += (s, e) => Cargar();
            Load += (s, e) => Cargar();
        }

        private void Cargar()
        {
            Cliente_BE cliente = ctrlCliente.ObtenerMisDatos();
            txtNombre.Text = cliente.Nombre;
            txtApellido.Text = cliente.Apellido;
            txtTelefono.Text = cliente.Telefono;
            txtCorreo.Text = cliente.Usuario.Correo;
            lblAlta.Text = cliente.Usuario.FechaAlta.ToString("dd/MM/yyyy");
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            ResultadoOperacion resultado = ctrlCliente.ModificarMisDatos(txtNombre.Text, txtApellido.Text, txtTelefono.Text);
            Controles_UI.MostrarResultado(resultado);
            if (resultado.Exitoso)
            {
                principal.MostrarUsuario();
                Cargar();
            }
        }
    }
}
