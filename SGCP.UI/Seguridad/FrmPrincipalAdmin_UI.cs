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

            panelMenu = new Panel { Dock = DockStyle.Left, Width = 230, BackColor = Controles_UI.ColorMenu, AutoScroll = true };
            Controls.Add(panelMenu);

            Panel encabezado = new Panel { Dock = DockStyle.Top, Height = 56, Width = 1300, BackColor = Color.White };
            encabezado.Controls.Add(new Label { Text = "SGCP – Sistema de Gestión Comercial para Perfumería", Font = new Font("Segoe UI", 14F, FontStyle.Bold), ForeColor = Controles_UI.ColorTitulo, Location = new Point(20, 14), AutoSize = true });
            string grupos = string.Join(", ", sesion.ObtenerUsuario().Grupos.Select(g => g.Nombre));
            Label lblUsuario = new Label { Text = sesion.ObtenerUsuario().NombreUsuario + " (" + grupos + ")", AutoSize = false, Size = new Size(260, 40), TextAlign = ContentAlignment.MiddleRight, ForeColor = Color.DimGray, Anchor = AnchorStyles.Top | AnchorStyles.Right };
            lblUsuario.Location = new Point(encabezado.Width - 560, 8);
            encabezado.Controls.Add(lblUsuario);
            Button btnClave = new Button { Text = "Cambiar contraseña", Size = new Size(140, 32), FlatStyle = FlatStyle.Flat, Anchor = AnchorStyles.Top | AnchorStyles.Right, Cursor = Cursors.Hand };
            btnClave.Location = new Point(encabezado.Width - 290, 12);
            btnClave.Click += (s, e) =>
            {
                using (FrmCambiarClave_UI cambiar = new FrmCambiarClave_UI())
                    cambiar.ShowDialog(this);
            };
            encabezado.Controls.Add(btnClave);
            Button btnSalir = new Button { Text = "Cerrar sesión", Size = new Size(120, 32), FlatStyle = FlatStyle.Flat, ForeColor = Color.White, BackColor = Controles_UI.ColorPeligro, Anchor = AnchorStyles.Top | AnchorStyles.Right, Cursor = Cursors.Hand };
            btnSalir.FlatAppearance.BorderSize = 0;
            btnSalir.Location = new Point(encabezado.Width - 140, 12);
            btnSalir.Click += (s, e) =>
            {
                new AuthenticationService_BLL().Logout();
                DialogResult = DialogResult.Retry;
            };
            encabezado.Controls.Add(btnSalir);
            Controls.Add(encabezado);

            // Cada opción aparece solo si el usuario tiene la acción en alguno de sus grupos
            AgregarBoton("Inicio", "", () => new FrmInicio_UI());
            AgregarSeccion("VENTAS Y REPORTES", "PRO_CONSULTAR", "CTG_CONSULTAR", "VEN_CONSULTAR", "REP_GENERAR", "MPA_CONSULTAR", "CLI_CONSULTAR");
            AgregarBoton("Productos", "PRO_CONSULTAR", () => new FrmProductos_UI());
            AgregarBoton("Categorías", "CTG_CONSULTAR", () => new FrmCategorias_UI());
            AgregarBoton("Ventas", "VEN_CONSULTAR", () => new FrmVentas_UI());
            AgregarBoton("Reportes", "REP_GENERAR", () => new FrmReportes_UI());
            AgregarBoton("Medios de pago", "MPA_CONSULTAR", () => new FrmMediosPago_UI());
            AgregarBoton("Clientes", "CLI_CONSULTAR", () => new FrmClientes_UI());
            AgregarSeccion("ABASTECIMIENTO", "PRV_CONSULTAR", "ORC_REGISTRAR", "ORC_CONSULTAR", "REC_REGISTRAR", "MOV_CONSULTAR");
            AgregarBoton("Proveedores", "PRV_CONSULTAR", () => new FrmProveedores_UI());
            AgregarBoton("Registrar orden de compra", "ORC_REGISTRAR", () => new FrmOrdenCompra_UI());
            AgregarBoton("Órdenes de compra", "ORC_CONSULTAR", () => new FrmOrdenesCompra_UI(this));
            AgregarBoton("Recepción de mercadería", "REC_REGISTRAR", () => new FrmRecepcion_UI(""));
            AgregarBoton("Movimientos de stock", "MOV_CONSULTAR", () => new FrmMovimientosStock_UI());
            AgregarSeccion("SEGURIDAD", "USU_CONSULTAR", "GRU_CONSULTAR", "AUD_SESIONES", "AUD_PRODUCTOS", "AUD_PAGOS", "BKP_REALIZAR");
            AgregarBoton("Usuarios", "USU_CONSULTAR", () => new FrmUsuarios_UI());
            AgregarBoton("Grupos y permisos", "GRU_CONSULTAR", () => new FrmGrupos_UI());
            AgregarBoton("Auditoría de sesiones", "AUD_SESIONES", () => new FrmAuditoriaSesiones_UI());
            AgregarBoton("Auditoría de productos", "AUD_PRODUCTOS", () => new FrmAuditoriaProducto_UI());
            AgregarBoton("Auditoría de pagos", "AUD_PAGOS", () => new FrmAuditoriaPago_UI());
            AgregarBoton("Resguardo", "BKP_REALIZAR", () => new FrmResguardo_UI());

            AbrirPantalla(new FrmInicio_UI());
        }

        private void AgregarSeccion(string texto, params string[] permisos)
        {
            if (!permisos.Any(p => SesionActual_BLL.ObtenerInstancia().TienePermiso(p)))
                return;
            posicionMenu += 6;
            panelMenu.Controls.Add(new Label { Text = texto, Location = new Point(12, posicionMenu), AutoSize = true, ForeColor = Color.FromArgb(148, 163, 184), Font = new Font("Segoe UI", 8F, FontStyle.Bold) });
            posicionMenu += 22;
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
                Size = new Size(212, 38),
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
            posicionMenu += 40;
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
