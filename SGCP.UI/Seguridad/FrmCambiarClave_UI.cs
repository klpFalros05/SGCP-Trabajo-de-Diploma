using SGCP.BE;
using SGCP.BLL;

namespace SGCP.UI
{
    public class FrmCambiarClave_UI : Form
    {
        private TextBox txtActual, txtNueva, txtRepetir;

        // obligatorio: el usuario ingresó con una clave temporal
        public FrmCambiarClave_UI(bool obligatorio = false)
        {
            Text = "SGCP - Cambiar contraseña";
            ClientSize = new Size(400, 330);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = Color.White;
            Font = new Font("Segoe UI", 9F);

            Controles_UI.Etiqueta(this, "Cambiar contraseña", 30, 20).Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            string ayuda = obligatorio ? "Ingresaste con una clave temporal. Elegí una contraseña nueva para continuar."
                                       : "Mínimo 8 caracteres, con letras y números.";
            Label lblAyuda = Controles_UI.Etiqueta(this, ayuda, 30, 50);
            lblAyuda.ForeColor = obligatorio ? Controles_UI.ColorPeligro : Color.Gray;
            lblAyuda.MaximumSize = new Size(340, 0);

            Controles_UI.Etiqueta(this, obligatorio ? "Clave temporal" : "Contraseña actual", 30, 95);
            txtActual = Controles_UI.Texto(this, 30, 115, 340);
            Controles_UI.Etiqueta(this, "Contraseña nueva", 30, 150);
            txtNueva = Controles_UI.Texto(this, 30, 170, 340);
            Controles_UI.Etiqueta(this, "Repetir contraseña nueva", 30, 205);
            txtRepetir = Controles_UI.Texto(this, 30, 225, 340);
            foreach (TextBox txt in new[] { txtActual, txtNueva, txtRepetir })
                txt.UseSystemPasswordChar = true;

            Button btnGuardar = Controles_UI.Boton(this, "Guardar", 240, 275, 130, Controles_UI.ColorPrimario);
            Button btnCancelar = Controles_UI.Boton(this, "Cancelar", 120, 275, 110);
            btnGuardar.Click += BtnGuardar_Click;
            btnCancelar.Click += (s, e) =>
            {
                DialogResult = DialogResult.Cancel;
                Close();
            };
            AcceptButton = btnGuardar;
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            ResultadoOperacion resultado = new AuthenticationService_BLL().CambiarClave(txtActual.Text, txtNueva.Text, txtRepetir.Text);
            Controles_UI.MostrarResultado(resultado);
            if (resultado.Exitoso)
            {
                DialogResult = DialogResult.OK;
                Close();
            }
        }
    }
}
