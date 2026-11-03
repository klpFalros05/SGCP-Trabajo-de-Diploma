using SGCP.BE;
using SGCP.BLL;

namespace SGCP.UI
{
    public class FrmLogin_UI : Form
    {
        private TextBox txtUsuario;
        private TextBox txtPassword;
        private AuthenticationService_BLL autenticacion = new AuthenticationService_BLL();

        public FrmLogin_UI()
        {
            Text = "SGCP - Iniciar sesión";
            ClientSize = new Size(440, 380);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            BackColor = Color.White;
            Font = new Font("Segoe UI", 9F);

            Panel encabezado = new Panel { Dock = DockStyle.Top, Height = 60, BackColor = Controles_UI.ColorMenu };
            encabezado.Controls.Add(new Label { Text = "SGCP - Perfumería", ForeColor = Color.White, Font = new Font("Segoe UI", 14F, FontStyle.Bold), Location = new Point(20, 15), AutoSize = true });
            Controls.Add(encabezado);

            Controles_UI.Etiqueta(this, "Iniciar sesión", 40, 80).Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            Controles_UI.Etiqueta(this, "Ingresá tus credenciales para continuar.", 40, 108).ForeColor = Color.Gray;

            Controles_UI.Etiqueta(this, "Usuario o correo electrónico", 40, 145);
            txtUsuario = Controles_UI.Texto(this, 40, 165, 360);
            Controles_UI.Etiqueta(this, "Contraseña", 40, 200);
            txtPassword = Controles_UI.Texto(this, 40, 220, 360);
            txtPassword.UseSystemPasswordChar = true;

            Button btnIngresar = Controles_UI.Boton(this, "Iniciar sesión", 250, 265, 150, Controles_UI.ColorPrimario);
            Button btnCancelar = Controles_UI.Boton(this, "Cancelar", 130, 265, 110);
            btnIngresar.Click += BtnIngresar_Click;
            btnCancelar.Click += (s, e) => Close();
            AcceptButton = btnIngresar;

            Controles_UI.Etiqueta(this, "¿No tenés una cuenta?", 110, 325);
            LinkLabel lnkRegistro = new LinkLabel { Text = "Registrate", Location = new Point(245, 325), AutoSize = true };
            lnkRegistro.LinkClicked += (s, e) =>
            {
                using (FrmRegistro_UI registro = new FrmRegistro_UI())
                    registro.ShowDialog();
            };
            Controls.Add(lnkRegistro);
        }

        private void BtnIngresar_Click(object sender, EventArgs e)
        {
            Cursor = Cursors.WaitCursor;
            ResultadoOperacion resultado = autenticacion.Login(txtUsuario.Text, txtPassword.Text);
            Cursor = Cursors.Default;
            if (!resultado.Exitoso)
            {
                Controles_UI.MostrarResultado(resultado);
                txtPassword.Clear();
                txtPassword.Focus();
                return;
            }
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
