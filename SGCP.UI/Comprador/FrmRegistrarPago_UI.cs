using SGCP.BE;
using SGCP.BLL;

namespace SGCP.UI
{
    public class FrmRegistrarPago_UI : Form
    {
        private FrmPrincipalComprador_UI principal;
        private CtrlCompra_BLL ctrlCompra = new CtrlCompra_BLL();
        private string numeroVenta;
        private Venta_BE compra;
        private List<RadioButton> opcionesPago = new List<RadioButton>();

        private GroupBox grpCompra, grpMedios;
        private NumericUpDown numImporte;
        private DateTimePicker dtpFecha;

        public FrmRegistrarPago_UI(FrmPrincipalComprador_UI principal, string numeroVenta)
        {
            this.principal = principal;
            this.numeroVenta = numeroVenta;
            Controles_UI.ConfigurarPantalla(this);
            Controles_UI.Titulo(this, "Registrar pago");

            grpCompra = Controles_UI.Grupo(this, "Datos de la compra", 20, 50, 1040, 95);
            grpMedios = Controles_UI.Grupo(this, "Seleccionar medio de pago", 20, 155, 1040, 90);

            GroupBox grpPago = Controles_UI.Grupo(this, "Datos del pago", 20, 255, 1040, 100);
            Controles_UI.Etiqueta(grpPago, "Importe a pagar *", 15, 35);
            numImporte = Controles_UI.Numero(grpPago, 140, 31, 160, 2, 100000000);
            Controles_UI.Etiqueta(grpPago, "Fecha del pago *", 340, 35);
            dtpFecha = Controles_UI.Fecha(grpPago, 450, 31, 130);
            dtpFecha.MaxDate = DateTime.Today.AddDays(1).AddTicks(-1);
            Controles_UI.Etiqueta(grpPago, "El importe no puede superar el saldo pendiente de la compra.", 15, 68);
            Controles_UI.LetraNormal(grpPago);

            Button btnConfirmar = Controles_UI.Boton(this, "Confirmar pago", 20, 370, 150, Controles_UI.ColorPrimario);
            Button btnCancelar = Controles_UI.Boton(this, "Cancelar", 180, 370, 110);
            btnConfirmar.Click += BtnConfirmar_Click;
            btnCancelar.Click += (s, e) => principal.AbrirPantalla(new FrmMisCompras_UI(principal));
            Load += (s, e) => Cargar();
        }

        private void Cargar()
        {
            compra = ctrlCompra.ObtenerCompra(numeroVenta);
            if (compra == null)
            {
                Controles_UI.Aviso("No se encontró la compra.");
                return;
            }
            string[] titulos = { "Nº compra", "Fecha", "Total", "Pagado", "Saldo pendiente", "Estado de pago" };
            string[] valores = { compra.NumeroVenta, compra.Fecha.ToString("dd/MM/yyyy"), compra.Total.ToString("C2"),
                                 compra.ImporteAbonado.ToString("C2"), compra.SaldoPendiente.ToString("C2"), compra.EstadoPago.Nombre };
            for (int i = 0; i < titulos.Length; i++)
            {
                Controles_UI.Etiqueta(grpCompra, titulos[i], 15 + i * 170, 30);
                Controles_UI.Etiqueta(grpCompra, valores[i], 15 + i * 170, 52, true);
            }
            Controles_UI.LetraNormal(grpCompra);

            int x = 15;
            foreach (MedioPago_BE medio in ctrlCompra.ListarMediosPago())
            {
                RadioButton opcion = new RadioButton { Text = medio.Nombre, Tag = medio, Location = new Point(x, 38), AutoSize = true, Font = new Font("Segoe UI", 10F), ForeColor = Color.Black };
                grpMedios.Controls.Add(opcion);
                opcionesPago.Add(opcion);
                x += 230;
            }
            if (opcionesPago.Count > 0)
                opcionesPago[0].Checked = true;

            numImporte.Value = compra.SaldoPendiente;
        }

        private void BtnConfirmar_Click(object sender, EventArgs e)
        {
            if (compra == null)
                return;
            RadioButton elegido = opcionesPago.FirstOrDefault(o => o.Checked);
            MedioPago_BE medio = elegido != null ? (MedioPago_BE)elegido.Tag : null;
            if (!Controles_UI.Confirmar("¿Confirma el pago de " + numImporte.Value.ToString("C2") + " para la compra " + compra.NumeroVenta + "?"))
                return;

            ResultadoOperacion resultado = ctrlCompra.RegistrarPago(compra.NumeroVenta, medio, numImporte.Value, dtpFecha.Value);
            Controles_UI.MostrarResultado(resultado);
            if (resultado.Exitoso)
                principal.AbrirPantalla(new FrmMisCompras_UI(principal));
        }
    }
}
