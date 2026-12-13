using SGCP.BE;
using SGCP.BLL;

namespace SGCP.UI
{
    public class FrmRecuperarClave_UI : Form
    {
        private TextBox txtUsuario, txtCorreo;

        public FrmRecuperarClave_UI()
        {
            Text = "SGCP - Recuperar contraseña";
            ClientSize = new Size(400, 280);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = Color.White;
            Font = new Font("Segoe UI", 9F);

            Controles_UI.Etiqueta(this, "Recuperar contraseña", 30, 20).Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            Label lblAyuda = Controles_UI.Etiqueta(this, "Te enviaremos una clave temporal al correo registrado. Al ingresar vas a tener que cambiarla.", 30, 50);
            lblAyuda.ForeColor = Color.Gray;
            lblAyuda.MaximumSize = new Size(340, 0);

            Controles_UI.Etiqueta(this, "Usuario", 30, 100);
            txtUsuario = Controles_UI.Texto(this, 30, 120, 340);
            Controles_UI.Etiqueta(this, "Correo electrónico", 30, 155);
            txtCorreo = Controles_UI.Texto(this, 30, 175, 340);

            Button btnEnviar = Controles_UI.Boton(this, "Enviar clave", 240, 225, 130, Controles_UI.ColorPrimario);
            Button btnCancelar = Controles_UI.Boton(this, "Cancelar", 120, 225, 110);
            btnEnviar.Click += BtnEnviar_Click;
            btnCancelar.Click += (s, e) => Close();
            AcceptButton = btnEnviar;
        }

        private void BtnEnviar_Click(object sender, EventArgs e)
        {
            Cursor = Cursors.WaitCursor;
            ResultadoOperacion resultado = new AuthenticationService_BLL().RecuperarClave(txtUsuario.Text, txtCorreo.Text);
            Cursor = Cursors.Default;
            Controles_UI.MostrarResultado(resultado);
            if (resultado.Exitoso)
                Close();
        }
    }
}
