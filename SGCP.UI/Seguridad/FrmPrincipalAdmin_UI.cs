using SGCP.BLL;

namespace SGCP.UI
{
    public class FrmPrincipalAdmin_UI : Form
    {
        private Panel panelMenu;
        private Panel panelContenido;
        private Button botonActivo;
        private int posicionMenu = 15;

        public FrmPrincipalAdmin_UI()
        {
            Text = "SGCP - Sistema de Gestión Comercial para Perfumería";
            ClientSize = new Size(1300, 740);
            StartPosition = FormStartPosition.CenterScreen;
            WindowState = FormWindowState.Maximized;
            Font = new Font("Segoe UI", 9F);
            SesionActual_BLL sesion = SesionActual_BLL.ObtenerInstancia();

            panelContenido = new Panel { Dock = DockStyle.Fill, BackColor = Controles_UI.ColorFondo, AutoScroll = true };
            Controls.Add(panelContenido);

            panelMenu = new Panel { Dock = DockStyle.Left, Width = 210, BackColor = Controles_UI.ColorMenu };
            Controls.Add(panelMenu);

            Panel encabezado = new Panel { Dock = DockStyle.Top, Height = 56, Width = 1300, BackColor = Color.White };
            encabezado.Controls.Add(new Label { Text = "SGCP – Sistema de Gestión Comercial para Perfumería", Font = new Font("Segoe UI", 14F, FontStyle.Bold), ForeColor = Controles_UI.ColorTitulo, Location = new Point(20, 14), AutoSize = true });
            Label lblUsuario = new Label { Text = sesion.ObtenerUsuario().NombreUsuario + " (Administrador)   |   " + DateTime.Now.ToString("dddd dd/MM/yyyy"), AutoSize = true, ForeColor = Color.DimGray, Anchor = AnchorStyles.Top | AnchorStyles.Right };
            lblUsuario.Location = new Point(encabezado.Width - 360, 20);
            encabezado.Controls.Add(lblUsuario);
            Controls.Add(encabezado);

            AgregarBoton("Inicio", "", () => new FrmInicio_UI());
            AgregarBoton("Productos", "PRO_GESTIONAR", () => new FrmProductos_UI());
            AgregarBoton("Ventas", "VEN_CONSULTAR", () => new FrmVentas_UI());
            AgregarBoton("Movimientos de stock", "MOV_CONSULTAR", () => new FrmMovimientosStock_UI());
            AgregarBoton("Reportes", "REP_GENERAR", () => new FrmReportes_UI());
            AgregarBoton("Proveedores", "PRV_GESTIONAR", () => new FrmProveedores_UI());
            AgregarBoton("Registrar orden de compra", "ORC_REGISTRAR", () => new FrmOrdenCompra_UI());
            AgregarBoton("Órdenes de compra", "ORC_CONSULTAR", () => new FrmOrdenesCompra_UI(this));
            AgregarBoton("Recepción de mercadería", "REC_REGISTRAR", () => new FrmRecepcion_UI(""));

            Button btnSalir = new Button { Text = "Cerrar sesión", Dock = DockStyle.Bottom, Height = 45, FlatStyle = FlatStyle.Flat, ForeColor = Color.White, BackColor = Color.FromArgb(30, 45, 70) };
            btnSalir.FlatAppearance.BorderSize = 0;
            btnSalir.Click += (s, e) =>
            {
                new AuthenticationService_BLL().Logout();
                DialogResult = DialogResult.Retry;
            };
            panelMenu.Controls.Add(btnSalir);

            AbrirPantalla(new FrmInicio_UI());
        }

        private void AgregarBoton(string texto, string permiso, Func<Form> crearPantalla)
        {
            if (permiso != "" && !SesionActual_BLL.ObtenerInstancia().TienePermiso(permiso))
                return;
            Button btn = new Button
            {
                Text = "   " + texto,
                TextAlign = ContentAlignment.MiddleLeft,
                Location = new Point(0, posicionMenu),
                Size = new Size(210, 42),
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White,
                BackColor = Controles_UI.ColorMenu,
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.Click += (s, e) =>
            {
                MarcarBoton(btn);
                AbrirPantalla(crearPantalla());
            };
            panelMenu.Controls.Add(btn);
            posicionMenu += 44;
            if (botonActivo == null)
                MarcarBoton(btn);
        }

        private void MarcarBoton(Button btn)
        {
            if (botonActivo != null)
                botonActivo.BackColor = Controles_UI.ColorMenu;
            botonActivo = btn;
            btn.BackColor = Controles_UI.ColorPrimario;
        }

        // Muestra una pantalla dentro del panel de contenido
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
        }
    }
}
