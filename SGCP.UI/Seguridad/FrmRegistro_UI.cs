using SGCP.BE;
using SGCP.BLL;

namespace SGCP.UI
{
    public class FrmRegistro_UI : Form
    {
        private TextBox txtNombre, txtApellido, txtTelefono, txtCorreo, txtPassword, txtRepetir;

        public FrmRegistro_UI()
        {
            Text = "SGCP - Registrarse";
            ClientSize = new Size(480, 400);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = Color.White;
            Font = new Font("Segoe UI", 9F);

            Controles_UI.Etiqueta(this, "Registrarse", 30, 20).Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            Controles_UI.Etiqueta(this, "Creá tu cuenta para comprar más rápido y consultar tus pedidos.", 30, 48).ForeColor = Color.Gray;

            Controles_UI.Etiqueta(this, "Nombre *", 30, 85);
            txtNombre = Controles_UI.Texto(this, 30, 105, 200);
            Controles_UI.Etiqueta(this, "Apellido *", 250, 85);
            txtApellido = Controles_UI.Texto(this, 250, 105, 200);
            Controles_UI.Etiqueta(this, "Teléfono", 30, 140);
            txtTelefono = Controles_UI.Texto(this, 30, 160, 200);
            Controles_UI.Etiqueta(this, "Correo electrónico *", 250, 140);
            txtCorreo = Controles_UI.Texto(this, 250, 160, 200);
            Controles_UI.Etiqueta(this, "Contraseña *", 30, 195);
            txtPassword = Controles_UI.Texto(this, 30, 215, 200);
            txtPassword.UseSystemPasswordChar = true;
            Controles_UI.Etiqueta(this, "Repetir contraseña *", 250, 195);
            txtRepetir = Controles_UI.Texto(this, 250, 215, 200);
            txtRepetir.UseSystemPasswordChar = true;
            Controles_UI.Etiqueta(this, "Mínimo 8 caracteres, con letras y números.", 30, 242).ForeColor = Color.Gray;

            Button btnRegistrar = Controles_UI.Boton(this, "Registrarme", 320, 280, 130, Controles_UI.ColorPrimario);
            Button btnCancelar = Controles_UI.Boton(this, "Cancelar", 200, 280, 110);
            btnRegistrar.Click += BtnRegistrar_Click;
            btnCancelar.Click += (s, e) => Close();
            Controles_UI.Etiqueta(this, "Los campos con * son obligatorios.", 30, 340).ForeColor = Color.Gray;
        }

        private void BtnRegistrar_Click(object sender, EventArgs e)
        {
            AuthenticationService_BLL autenticacion = new AuthenticationService_BLL();
            ResultadoOperacion resultado = autenticacion.RegistrarComprador(txtNombre.Text, txtApellido.Text, txtTelefono.Text, txtCorreo.Text, txtPassword.Text, txtRepetir.Text);
            Controles_UI.MostrarResultado(resultado);
            if (resultado.Exitoso)
                Close();
        }
    }
}
