using SGCP.BE;
using SGCP.BLL;

namespace SGCP.UI
{
    // Métodos para crear los controles con el mismo estilo en todas las pantallas
    public static class Controles_UI
    {
        public static readonly Color ColorFondo = Color.FromArgb(244, 246, 249);
        public static readonly Color ColorPrimario = Color.FromArgb(37, 99, 235);
        public static readonly Color ColorExito = Color.FromArgb(22, 163, 74);
        public static readonly Color ColorPeligro = Color.FromArgb(220, 38, 38);
        public static readonly Color ColorMenu = Color.FromArgb(17, 30, 50);
        public static readonly Color ColorTitulo = Color.FromArgb(30, 41, 59);

        public static void ConfigurarPantalla(Form pantalla)
        {
            pantalla.BackColor = ColorFondo;
            pantalla.Font = new Font("Segoe UI", 9F);
            pantalla.ClientSize = new Size(1080, 660);
            pantalla.AutoScroll = true;
        }

        public static Label Titulo(Control padre, string texto)
        {
            Label lbl = new Label { Text = texto, Location = new Point(20, 12), AutoSize = true, Font = new Font("Segoe UI", 15F, FontStyle.Bold), ForeColor = ColorTitulo };
            padre.Controls.Add(lbl);
            return lbl;
        }

        public static Label Etiqueta(Control padre, string texto, int x, int y, bool negrita = false)
        {
            Label lbl = new Label { Text = texto, Location = new Point(x, y), AutoSize = true };
            if (negrita)
                lbl.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            padre.Controls.Add(lbl);
            return lbl;
        }

        public static TextBox Texto(Control padre, int x, int y, int ancho, bool soloLectura = false)
        {
            TextBox txt = new TextBox { Location = new Point(x, y), Width = ancho, ReadOnly = soloLectura };
            padre.Controls.Add(txt);
            return txt;
        }

        public static TextBox TextoMultilinea(Control padre, int x, int y, int ancho, int alto, bool soloLectura = false)
        {
            TextBox txt = new TextBox { Location = new Point(x, y), Size = new Size(ancho, alto), Multiline = true, ScrollBars = ScrollBars.Vertical, ReadOnly = soloLectura };
            padre.Controls.Add(txt);
            return txt;
        }

        public static ComboBox Combo(Control padre, int x, int y, int ancho)
        {
            ComboBox cmb = new ComboBox { Location = new Point(x, y), Width = ancho, DropDownStyle = ComboBoxStyle.DropDownList };
            padre.Controls.Add(cmb);
            return cmb;
        }

        public static NumericUpDown Numero(Control padre, int x, int y, int ancho, int decimales, decimal maximo)
        {
            NumericUpDown num = new NumericUpDown { Location = new Point(x, y), Width = ancho, DecimalPlaces = decimales, Maximum = maximo, ThousandsSeparator = true, TextAlign = HorizontalAlignment.Right };
            padre.Controls.Add(num);
            return num;
        }

        public static DateTimePicker Fecha(Control padre, int x, int y, int ancho)
        {
            DateTimePicker dtp = new DateTimePicker { Location = new Point(x, y), Width = ancho, Format = DateTimePickerFormat.Short };
            padre.Controls.Add(dtp);
            return dtp;
        }

        public static Button Boton(Control padre, string texto, int x, int y, int ancho, Color? color = null)
        {
            Button btn = new Button { Text = texto, Location = new Point(x, y), Size = new Size(ancho, 32), FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            if (color.HasValue)
            {
                btn.BackColor = color.Value;
                btn.ForeColor = Color.White;
                btn.FlatAppearance.BorderSize = 0;
            }
            else
            {
                btn.BackColor = Color.White;
                btn.FlatAppearance.BorderColor = Color.Silver;
            }
            padre.Controls.Add(btn);
            return btn;
        }

        // Permisos granulares: el botón queda deshabilitado si el usuario no tiene ninguna de las acciones.
        // Se mantiene deshabilitado aunque la pantalla intente habilitarlo después (por ejemplo al seleccionar una fila).
        // El controlador vuelve a verificar el permiso, así que esto es una ayuda visual, no el único control.
        public static void RequierePermiso(Button boton, params string[] acciones)
        {
            SesionActual_BLL sesion = SesionActual_BLL.ObtenerInstancia();
            if (acciones.Any(a => sesion.TienePermiso(a)))
                return;
            boton.Enabled = false;
            boton.BackColor = Color.Gainsboro;
            boton.ForeColor = Color.Gray;
            boton.FlatAppearance.BorderColor = Color.Silver;
            boton.Cursor = Cursors.No;
            boton.EnabledChanged += (s, e) =>
            {
                if (boton.Enabled)
                    boton.Enabled = false;
            };
        }

        public static GroupBox Grupo(Control padre, string texto, int x, int y, int ancho, int alto)
        {
            GroupBox grp = new GroupBox { Text = texto, Location = new Point(x, y), Size = new Size(ancho, alto), BackColor = Color.White, Font = new Font("Segoe UI", 9F, FontStyle.Bold), ForeColor = ColorTitulo };
            padre.Controls.Add(grp);
            return grp;
        }

        // Los controles dentro de un GroupBox heredan la negrita; con esto vuelven a la letra normal
        public static void LetraNormal(GroupBox grupo)
        {
            foreach (Control c in grupo.Controls)
            {
                if (!(c is Label lbl && lbl.Font.Bold))
                    c.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
                if (!(c is Button))
                    c.ForeColor = Color.Black;
            }
        }

        public static DataGridView Grilla(Control padre, int x, int y, int ancho, int alto)
        {
            DataGridView dgv = new DataGridView
            {
                Location = new Point(x, y),
                Size = new Size(ancho, alto),
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 9F, FontStyle.Regular)
            };
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(226, 232, 240);
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(191, 219, 254);
            dgv.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgv.DataBindingComplete += (s, e) => FormatearColumnas(dgv);
            padre.Controls.Add(dgv);
            return dgv;
        }

        // Da formato de moneda y fecha según el tipo de dato de cada columna
        public static void FormatearColumnas(DataGridView dgv)
        {
            foreach (DataGridViewColumn col in dgv.Columns)
            {
                if (col.ValueType == typeof(decimal))
                {
                    // Si el formulario ya definió un formato (por ejemplo, tamaño en MB) se respeta
                    if (string.IsNullOrEmpty(col.DefaultCellStyle.Format))
                        col.DefaultCellStyle.Format = "C2";
                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
                else if (col.ValueType == typeof(int))
                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                else if (col.ValueType == typeof(DateTime))
                    col.DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            }
        }

        public static void MostrarResultado(ResultadoOperacion resultado)
        {
            if (resultado.Exitoso)
                MessageBox.Show(resultado.MensajeCompleto(), "SGCP", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
                MessageBox.Show(resultado.MensajeCompleto(), "SGCP", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public static void Aviso(string mensaje)
        {
            MessageBox.Show(mensaje, "SGCP", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public static bool Confirmar(string mensaje)
        {
            return MessageBox.Show(mensaje, "SGCP", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }
    }
}
