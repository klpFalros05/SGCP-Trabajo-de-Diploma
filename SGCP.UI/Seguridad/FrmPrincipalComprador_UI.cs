using SGCP.BE;
using SGCP.BLL;

namespace SGCP.UI
{
    public class FrmPrincipalComprador_UI : Form
    {
        private Panel panelMenu;
        private Panel panelContenido;
        private Button btnCarrito;
        private int posicionMenu = 15;

        private Panel encabezado;
        private Label lblUsuario;

        public FrmPrincipalComprador_UI()
        {
            Text = "SGCP - Perfumería";
            ClientSize = new Size(1300, 740);
            StartPosition = FormStartPosition.CenterScreen;
            WindowState = FormWindowState.Maximized;
            Font = new Font("Segoe UI", 9F);

            panelContenido = new Panel { Dock = DockStyle.Fill, BackColor = Controles_UI.ColorFondo, AutoScroll = true };
            Controls.Add(panelContenido);

            panelMenu = new Panel { Dock = DockStyle.Left, Width = 190, BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
            Controls.Add(panelMenu);

            encabezado = new Panel { Dock = DockStyle.Top, Height = 56, Width = 1300, BackColor = Color.White };
            encabezado.Controls.Add(new Label { Text = "SGCP - Perfumería", Font = new Font("Segoe UI", 14F, FontStyle.Bold), ForeColor = Controles_UI.ColorPrimario, Location = new Point(20, 14), AutoSize = true });
            btnCarrito = new Button { Text = "Mi carrito", Size = new Size(130, 32), FlatStyle = FlatStyle.Flat, Anchor = AnchorStyles.Top | AnchorStyles.Right };
            btnCarrito.Location = new Point(encabezado.Width - 340, 12);
            btnCarrito.Click += (s, e) => AbrirPantalla(new FrmCarrito_UI(this));
            encabezado.Controls.Add(btnCarrito);
            lblUsuario = new Label { AutoSize = true, ForeColor = Color.DimGray, Anchor = AnchorStyles.Top | AnchorStyles.Right };
            lblUsuario.Location = new Point(encabezado.Width - 195, 20);
            encabezado.Controls.Add(lblUsuario);
            Controls.Add(encabezado);

            ActualizarSesion();
            AbrirPantalla(new FrmCatalogo_UI(this));
        }

        // Arma el menú según quién está usando el sistema: un visitante o un comprador con sesión
        public void ActualizarSesion()
        {
            Cliente_BE cliente = SesionActual_BLL.ObtenerInstancia().ObtenerCliente();
            MostrarUsuario();
            panelMenu.Controls.Clear();
            posicionMenu = 15;

            AgregarBoton("Catálogo", () => new FrmCatalogo_UI(this));
            AgregarBoton("Carrito", () => new FrmCarrito_UI(this));
            if (cliente != null)
            {
                AgregarBoton("Mis compras", () => new FrmMisCompras_UI(this));
                AgregarBoton("Mi cuenta corriente", () => new FrmCuentaCorriente_UI());
                AgregarBoton("Mis datos", () => new FrmMisDatos_UI(this));
            }

            Button btnSalir = BotonInferior(cliente != null ? "Cerrar sesión" : "Iniciar sesión / Registrarse");
            btnSalir.Click += (s, e) =>
            {
                if (SesionActual_BLL.ObtenerInstancia().EstaIniciada())
                    new AuthenticationService_BLL().Logout();
                DialogResult = DialogResult.Retry;
            };
            if (cliente != null)
            {
                Button btnClave = BotonInferior("Cambiar contraseña");
                btnClave.Click += (s, e) =>
                {
                    using (FrmCambiarClave_UI cambiar = new FrmCambiarClave_UI())
                        cambiar.ShowDialog(this);
                };
            }
            ActualizarCarrito();
        }

        public void MostrarUsuario()
        {
            Cliente_BE cliente = SesionActual_BLL.ObtenerInstancia().ObtenerCliente();
            lblUsuario.Text = cliente != null ? cliente.Nombre + " " + cliente.Apellido : "Visitante";
        }

        private Button BotonInferior(string texto)
        {
            Button btn = new Button { Text = texto, Dock = DockStyle.Bottom, Height = 45, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btn.FlatAppearance.BorderSize = 0;
            panelMenu.Controls.Add(btn);
            return btn;
        }

        private void AgregarBoton(string texto, Func<Form> crearPantalla)
        {
            Button btn = new Button
            {
                Text = "   " + texto,
                TextAlign = ContentAlignment.MiddleLeft,
                Location = new Point(0, posicionMenu),
                Size = new Size(188, 40),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.White,
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.Click += (s, e) => AbrirPantalla(crearPantalla());
            btn.Tag = texto;
            panelMenu.Controls.Add(btn);
            posicionMenu += 42;
        }

        public void ActualizarCarrito()
        {
            Carrito_BE carrito = new CtrlCarrito_BLL().ObtenerCarrito();
            btnCarrito.Text = "Mi carrito (" + carrito.CantidadProductos() + ")";
        }

        public void AbrirPantalla(Form pantalla)
        {
            // La pantalla anterior se libera después, por si el cambio se pidió desde uno de sus botones
            foreach (Control anterior in panelContenido.Controls.Cast<Control>().ToList())
            {
                panelContenido.Controls.Remove(anterior);
                BeginInvoke(new Action(anterior.Dispose));
            }
            pantalla.TopLevel = false;
            pantalla.FormBorderStyle = FormBorderStyle.None;
            pantalla.Dock = DockStyle.Fill;
            panelContenido.Controls.Add(pantalla);
            pantalla.Show();
            MarcarBoton(pantalla);
        }

        private void MarcarBoton(Form pantalla)
        {
            string texto = "Mis compras";
            if (pantalla is FrmCatalogo_UI)
                texto = "Catálogo";
            else if (pantalla is FrmCarrito_UI)
                texto = "Carrito";
            else if (pantalla is FrmCuentaCorriente_UI)
                texto = "Mi cuenta corriente";
            else if (pantalla is FrmMisDatos_UI)
                texto = "Mis datos";
            foreach (Control c in panelMenu.Controls)
            {
                if (c is Button btn && btn.Tag != null)
                {
                    bool activo = (string)btn.Tag == texto;
                    btn.BackColor = activo ? Color.FromArgb(219, 234, 254) : Color.White;
                    btn.ForeColor = activo ? Controles_UI.ColorPrimario : Color.Black;
                }
            }
        }
    }
}
