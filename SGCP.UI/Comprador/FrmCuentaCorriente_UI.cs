using SGCP.BE;
using SGCP.BLL;

namespace SGCP.UI
{
    public class FrmCuentaCorriente_UI : Form
    {
        private CtrlCuentaCorriente_BLL ctrlCuenta = new CtrlCuentaCorriente_BLL();
        private Label lblSaldo, lblComprado, lblPagado;
        private DataGridView dgvMovimientos;
        private GraficoControl_UI grafico;

        public FrmCuentaCorriente_UI()
        {
            Controles_UI.ConfigurarPantalla(this);
            Controles_UI.Titulo(this, "Mi cuenta corriente");

            lblSaldo = CrearTarjeta("Saldo pendiente total", 20, Controles_UI.ColorPeligro);
            lblComprado = CrearTarjeta("Total comprado", 280, Controles_UI.ColorPrimario);
            lblPagado = CrearTarjeta("Total abonado", 540, Controles_UI.ColorExito);

            Controles_UI.Etiqueta(this, "Movimientos de la cuenta corriente", 20, 160, true);
            dgvMovimientos = Controles_UI.Grilla(this, 20, 180, 620, 440);
            Controles_UI.Etiqueta(this, "Reporte de compras y pagos", 655, 160, true);
            grafico = new GraficoControl_UI { Location = new Point(655, 180), Size = new Size(405, 440) };
            Controls.Add(grafico);

            Load += (s, e) => Cargar();
        }

        private Label CrearTarjeta(string titulo, int x, Color color)
        {
            Panel tarjeta = new Panel { Location = new Point(x, 55), Size = new Size(240, 90), BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
            tarjeta.Controls.Add(new Panel { Location = new Point(0, 0), Size = new Size(6, 90), BackColor = color });
            tarjeta.Controls.Add(new Label { Text = titulo, Location = new Point(18, 12), AutoSize = true, ForeColor = Color.DimGray });
            Label valor = new Label { Text = "$ 0,00", Location = new Point(18, 38), AutoSize = true, Font = new Font("Segoe UI", 16F, FontStyle.Bold), ForeColor = color };
            tarjeta.Controls.Add(valor);
            Controls.Add(tarjeta);
            return valor;
        }

        private void Cargar()
        {
            CuentaCorriente_BE cuenta = ctrlCuenta.ObtenerCuenta();
            decimal comprado = ctrlCuenta.TotalComprado(cuenta);
            decimal pagado = ctrlCuenta.TotalPagado(cuenta);
            lblSaldo.Text = cuenta.CalcularSaldo().ToString("C2");
            lblComprado.Text = comprado.ToString("C2");
            lblPagado.Text = pagado.ToString("C2");

            dgvMovimientos.DataSource = cuenta.Movimientos.OrderBy(m => m.Fecha).ThenBy(m => m.Id).Select(m => new
            {
                Fecha = m.Fecha,
                Tipo = m.TipoMovimiento == "Débito" ? "Compra" : "Pago",
                Operación = m.Venta != null ? m.Venta.NumeroVenta : (m.Pago != null ? m.Pago.Venta.NumeroVenta + " - " + m.Pago.MedioPago.Nombre : ""),
                Débito = m.TipoMovimiento == "Débito" ? m.Importe : 0m,
                Crédito = m.TipoMovimiento == "Crédito" ? m.Importe : 0m,
                Saldo = m.SaldoResultante
            }).ToList();

            grafico.Mostrar(new List<string> { "Comprado", "Pagado", "Pendiente" },
                            new List<decimal> { comprado, pagado, cuenta.CalcularSaldo() }, TipoGrafico.Barras, true);
        }
    }
}
