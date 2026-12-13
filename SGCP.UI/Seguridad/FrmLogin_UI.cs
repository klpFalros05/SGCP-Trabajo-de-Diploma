using SGCP.BE;
using SGCP.BLL;

namespace SGCP.UI
{
    public class FrmLogin_UI : Form
    {
        private TextBox txtUsuario;
        private TextBox txtPassword;
        private bool desdeCompra;
        private AuthenticationService_BLL autenticacion = new AuthenticationService_BLL();

        // desdeCompra: se abre desde el carrito y solo admite compradores
        public FrmLogin_UI(bool desdeCompra = false)
        {
            this.desdeCompra = desdeCompra;
            Text = "SGCP - Iniciar sesión";
            ClientSize = new Size(440, desdeCompra ? 400 : 440);
            StartPosition = desdeCompra ? FormStartPosition.CenterParent : FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = Color.White;
            Font = new Font("Segoe UI", 9F);

            Panel encabezado = new Panel { Dock = DockStyle.Top, Height = 60, BackColor = Controles_UI.ColorMenu };
            encabezado.Controls.Add(new Label { Text = "SGCP - Perfumería", ForeColor = Color.White, Font = new Font("Segoe UI", 14F, FontStyle.Bold), Location = new Point(20, 15), AutoSize = true });
            Controls.Add(encabezado);

            Controles_UI.Etiqueta(this, "Iniciar sesión", 40, 80).Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            string subtitulo = desdeCompra ? "Para confirmar la compra ingresá con tu cuenta." : "Ingresá tus credenciales para continuar.";
            Controles_UI.Etiqueta(this, subtitulo, 40, 108).ForeColor = Color.Gray;

            Controles_UI.Etiqueta(this, "Usuario o correo electrónico", 40, 145);
            txtUsuario = Controles_UI.Texto(this, 40, 165, 360);
            Controles_UI.Etiqueta(this, "Contraseña", 40, 200);
            txtPassword = Controles_UI.Texto(this, 40, 220, 360);
            txtPassword.UseSystemPasswordChar = true;

            LinkLabel lnkOlvide = new LinkLabel { Text = "¿Olvidaste tu contraseña?", Location = new Point(255, 248), AutoSize = true };
            lnkOlvide.LinkClicked += (s, e) =>
            {
                using (FrmRecuperarClave_UI recuperar = new FrmRecuperarClave_UI())
                    recuperar.ShowDialog(this);
            };
            Controls.Add(lnkOlvide);

            Button btnIngresar = Controles_UI.Boton(this, "Iniciar sesión", 250, 280, 150, Controles_UI.ColorPrimario);
            Button btnCancelar = Controles_UI.Boton(this, desdeCompra ? "Volver" : "Salir", 130, 280, 110);
            btnIngresar.Click += BtnIngresar_Click;
            btnCancelar.Click += (s, e) =>
            {
                DialogResult = DialogResult.Cancel;
                Close();
            };
            AcceptButton = btnIngresar;

            Controles_UI.Etiqueta(this, "¿No tenés una cuenta?", 110, 335);
            LinkLabel lnkRegistro = new LinkLabel { Text = "Registrate", Location = new Point(245, 335), AutoSize = true };
            lnkRegistro.LinkClicked += (s, e) =>
            {
                using (FrmRegistro_UI registro = new FrmRegistro_UI())
                    registro.ShowDialog(this);
            };
            Controls.Add(lnkRegistro);

            if (!desdeCompra)
            {
                // El visitante puede ver el catálogo y armar el carrito sin iniciar sesión
                Button btnVisitante = Controles_UI.Boton(this, "Ver catálogo sin iniciar sesión", 40, 375, 360);
                btnVisitante.Click += (s, e) =>
                {
                    DialogResult = DialogResult.Ignore;
                    Close();
                };
            }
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
            if (desdeCompra && !SesionActual_BLL.ObtenerInstancia().EsComprador())
            {
                autenticacion.Logout();
                Controles_UI.Aviso("Solo los compradores pueden confirmar compras desde el catálogo.");
                return;
            }

            // Si entró con una clave temporal, tiene que cambiarla antes de seguir
            Usuario_BE usuario = (Usuario_BE)resultado.Dato;
            if (usuario.DebeCambiarClave)
            {
                using (FrmCambiarClave_UI cambiar = new FrmCambiarClave_UI(true))
                {
                    if (cambiar.ShowDialog(this) != DialogResult.OK)
                    {
                        autenticacion.Logout();
                        txtPassword.Clear();
                        return;
                    }
                }
            }
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
