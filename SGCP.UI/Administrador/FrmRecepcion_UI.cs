using SGCP.BE;
using SGCP.BLL;

namespace SGCP.UI
{
    public class FrmRecepcion_UI : Form
    {
        private CtrlRecepcion_BLL ctrlRecepcion = new CtrlRecepcion_BLL();
        private OrdenCompra_BE ordenSeleccionada;
        private string ordenInicial;
        private bool cargando;

        private ComboBox cmbOrden;
        private Label lblProveedor, lblFecha, lblEstado;
        private DataGridView dgvItems;
        private DateTimePicker dtpFechaRecepcion;
        private TextBox txtComprobante, txtObservaciones;
        private Button btnRegistrar;

        public FrmRecepcion_UI(string numeroOrden)
        {
            ordenInicial = numeroOrden;
            Controles_UI.ConfigurarPantalla(this);
            Controles_UI.Titulo(this, "Registrar recepción de mercadería");

            GroupBox grpOrden = Controles_UI.Grupo(this, "Seleccionar orden de compra", 20, 50, 1040, 95);
            Controles_UI.Etiqueta(grpOrden, "Orden de compra *", 15, 32);
            cmbOrden = Controles_UI.Combo(grpOrden, 130, 28, 380);
            Controles_UI.Etiqueta(grpOrden, "Proveedor:", 15, 65);
            lblProveedor = Controles_UI.Etiqueta(grpOrden, "-", 90, 65, true);
            Controles_UI.Etiqueta(grpOrden, "Fecha de la orden:", 420, 65);
            lblFecha = Controles_UI.Etiqueta(grpOrden, "-", 535, 65, true);
            Controles_UI.Etiqueta(grpOrden, "Estado:", 680, 65);
            lblEstado = Controles_UI.Etiqueta(grpOrden, "-", 730, 65, true);
            Controles_UI.LetraNormal(grpOrden);

            Controles_UI.Etiqueta(this, "Productos de la orden (ingrese la cantidad recibida en esta entrega)", 20, 155, true);
            dgvItems = Controles_UI.Grilla(this, 20, 175, 1040, 260);
            dgvItems.ReadOnly = false;
            dgvItems.AutoGenerateColumns = false;
            dgvItems.Columns.Add(new DataGridViewTextBoxColumn { Name = "Producto", HeaderText = "Producto", ReadOnly = true, FillWeight = 200 });
            dgvItems.Columns.Add(new DataGridViewTextBoxColumn { Name = "Solicitada", HeaderText = "Cantidad solicitada", ReadOnly = true });
            dgvItems.Columns.Add(new DataGridViewTextBoxColumn { Name = "Recibida", HeaderText = "Recibida acumulada", ReadOnly = true });
            dgvItems.Columns.Add(new DataGridViewTextBoxColumn { Name = "Pendiente", HeaderText = "Pendiente", ReadOnly = true });
            dgvItems.Columns.Add(new DataGridViewTextBoxColumn { Name = "Precio", HeaderText = "Precio de costo", ReadOnly = true });
            dgvItems.Columns.Add(new DataGridViewTextBoxColumn { Name = "ARecibir", HeaderText = "Cantidad a recibir" });
            dgvItems.Columns["Precio"].DefaultCellStyle.Format = "C2";
            dgvItems.Columns["ARecibir"].DefaultCellStyle.BackColor = Color.FromArgb(254, 249, 195);

            GroupBox grpDatos = Controles_UI.Grupo(this, "Datos de la recepción", 20, 445, 1040, 130);
            Controles_UI.Etiqueta(grpDatos, "Fecha de recepción *", 15, 33);
            dtpFechaRecepcion = Controles_UI.Fecha(grpDatos, 145, 29, 130);
            dtpFechaRecepcion.MaxDate = DateTime.Today.AddDays(1).AddTicks(-1);
            Controles_UI.Etiqueta(grpDatos, "Nº de comprobante / remito *", 310, 33);
            txtComprobante = Controles_UI.Texto(grpDatos, 485, 29, 200);
            Controles_UI.Etiqueta(grpDatos, "Observaciones", 15, 72);
            txtObservaciones = Controles_UI.TextoMultilinea(grpDatos, 145, 68, 870, 45);
            Controles_UI.LetraNormal(grpDatos);

            btnRegistrar = Controles_UI.Boton(this, "Registrar recepción", 20, 590, 170, Controles_UI.ColorPrimario);
            Button btnCancelar = Controles_UI.Boton(this, "Cancelar", 200, 590, 110);

            cmbOrden.SelectedIndexChanged += (s, e) => SeleccionarOrden();
            btnRegistrar.Click += BtnRegistrar_Click;
            btnCancelar.Click += (s, e) => LimpiarDatos();
            Load += (s, e) => CargarOrdenes();
        }

        private void CargarOrdenes()
        {
            ResultadoOperacion resultado = ctrlRecepcion.ObtenerOrdenesDisponibles();
            if (!resultado.Exitoso)
            {
                Controles_UI.MostrarResultado(resultado);
                btnRegistrar.Enabled = false;
                return;
            }
            List<OrdenCompra_BE> ordenes = (List<OrdenCompra_BE>)resultado.Dato;
            cargando = true;
            cmbOrden.DisplayMember = "NumeroOrden";
            cmbOrden.DataSource = ordenes;
            cmbOrden.SelectedIndex = -1;
            cargando = false;

            int indice = ordenes.FindIndex(o => o.NumeroOrden == ordenInicial);
            if (indice >= 0)
                cmbOrden.SelectedIndex = indice;
            else
                MostrarOrden(null);
        }

        private void SeleccionarOrden()
        {
            if (cargando)
                return;
            OrdenCompra_BE orden = cmbOrden.SelectedItem as OrdenCompra_BE;
            MostrarOrden(orden == null ? null : ctrlRecepcion.ObtenerDetalleOrden(orden.NumeroOrden));
        }

        private void MostrarOrden(OrdenCompra_BE orden)
        {
            ordenSeleccionada = orden;
            dgvItems.Rows.Clear();
            if (orden == null)
            {
                lblProveedor.Text = lblFecha.Text = lblEstado.Text = "-";
                return;
            }
            lblProveedor.Text = orden.Proveedor.RazonSocial;
            lblFecha.Text = orden.FechaEmision.ToString("dd/MM/yyyy");
            lblEstado.Text = orden.EstadoOrdenCompra.Nombre;
            foreach (ItemOrdenCompra_BE item in orden.Items)
            {
                int fila = dgvItems.Rows.Add(item.Producto.Nombre, item.CantidadSolicitada, item.CantidadRecibidaAcumulada, item.CantidadPendiente, item.PrecioCosto, 0);
                dgvItems.Rows[fila].Tag = item;
                if (!item.TienePendiente())
                {
                    dgvItems.Rows[fila].ReadOnly = true;
                    dgvItems.Rows[fila].DefaultCellStyle.ForeColor = Color.Gray;
                }
            }
        }

        private bool ValidarCamposObligatorios(out List<CantidadRecibidaDTO> cantidades)
        {
            cantidades = new List<CantidadRecibidaDTO>();
            if (ordenSeleccionada == null)
            {
                Controles_UI.Aviso("Seleccione una orden de compra.");
                return false;
            }
            if (txtComprobante.Text.Trim() == "")
            {
                Controles_UI.Aviso("Ingrese el número de comprobante o remito.");
                return false;
            }
            dgvItems.EndEdit();
            foreach (DataGridViewRow fila in dgvItems.Rows)
            {
                string texto = Convert.ToString(fila.Cells["ARecibir"].Value);
                if (!int.TryParse(texto, out int cantidad))
                {
                    Controles_UI.Aviso("La cantidad ingresada para " + fila.Cells["Producto"].Value + " no es un número válido.");
                    return false;
                }
                cantidades.Add(new CantidadRecibidaDTO { Item = (ItemOrdenCompra_BE)fila.Tag, Cantidad = cantidad });
            }
            return true;
        }

        private void BtnRegistrar_Click(object sender, EventArgs e)
        {
            if (!ValidarCamposObligatorios(out List<CantidadRecibidaDTO> cantidades))
                return;

            DatosRecepcionDTO datosRecepcion = new DatosRecepcionDTO
            {
                NumeroOrden = ordenSeleccionada.NumeroOrden,
                FechaRecepcion = dtpFechaRecepcion.Value.Date == DateTime.Today ? DateTime.Now : dtpFechaRecepcion.Value.Date,
                NumeroComprobante = txtComprobante.Text,
                Observaciones = txtObservaciones.Text,
                Cantidades = cantidades
            };

            ResultadoOperacion resultado = ctrlRecepcion.RegistrarRecepcion(datosRecepcion);
            Controles_UI.MostrarResultado(resultado);
            if (resultado.Exitoso)
            {
                ordenInicial = ordenSeleccionada.NumeroOrden;
                LimpiarDatos();
                CargarOrdenes();
            }
            else if (resultado.MensajeCompleto().Contains("modificada por otro usuario"))
                SeleccionarOrden();
        }

        private void LimpiarDatos()
        {
            txtComprobante.Clear();
            txtObservaciones.Clear();
            dtpFechaRecepcion.Value = DateTime.Today;
            foreach (DataGridViewRow fila in dgvItems.Rows)
                fila.Cells["ARecibir"].Value = 0;
        }
    }
}
