using SGCP.BE;
using SGCP.BLL;

namespace SGCP.UI
{
    public class FrmInicio_UI : Form
    {
        public FrmInicio_UI()
        {
            Controles_UI.ConfigurarPantalla(this);
            Controles_UI.Titulo(this, "Inicio");
            Controles_UI.Etiqueta(this, "Bienvenido al Sistema de Gestión Comercial para Perfumería.", 22, 50).ForeColor = Color.DimGray;
            Load += (s, e) => CargarResumen();
        }

        private void CargarResumen()
        {
            List<Producto_BE> productos = new CtrlProducto_BLL().ListarProductosActivos();
            int bajoStock = productos.Count(p => p.TieneBajoStock());
            List<OrdenCompra_BE> ordenes = new CtrlOrdenCompra_BLL().ConsultarOrdenes(null, null, DateTime.Today.AddYears(-5), DateTime.Today);
            int abiertas = ordenes.Count(o => !o.EstadoOrdenCompra.EsCerrada());
            DateTime inicioMes = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            decimal ventasMes = new CtrlVenta_BLL().ConsultarVentas(inicioMes, DateTime.Today, null).Sum(v => v.Total);

            CrearTarjeta("Productos activos", productos.Count.ToString(), 20, Controles_UI.ColorPrimario);
            CrearTarjeta("Productos con bajo stock", bajoStock.ToString(), 280, Controles_UI.ColorPeligro);
            CrearTarjeta("Órdenes de compra abiertas", abiertas.ToString(), 540, Color.FromArgb(245, 158, 11));
            CrearTarjeta("Ventas del mes", ventasMes.ToString("C2"), 800, Controles_UI.ColorExito);

            Controles_UI.Etiqueta(this, "Productos que requieren reposición", 22, 200, true);
            DataGridView dgv = Controles_UI.Grilla(this, 20, 225, 1020, 300);
            dgv.DataSource = productos.Where(p => p.TieneBajoStock()).Select(p => new
            {
                Código = p.Codigo,
                Producto = p.Nombre,
                Categoría = p.Categoria.Nombre,
                Disponible = p.Stock.CantidadDisponible,
                Mínimo = p.Stock.StockMinimo
            }).ToList();
        }

        private void CrearTarjeta(string titulo, string valor, int x, Color color)
        {
            Panel tarjeta = new Panel { Location = new Point(x, 85), Size = new Size(240, 95), BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
            tarjeta.Controls.Add(new Panel { Location = new Point(0, 0), Size = new Size(6, 95), BackColor = color });
            tarjeta.Controls.Add(new Label { Text = titulo, Location = new Point(18, 15), AutoSize = true, ForeColor = Color.DimGray });
            tarjeta.Controls.Add(new Label { Text = valor, Location = new Point(18, 42), AutoSize = true, Font = new Font("Segoe UI", 18F, FontStyle.Bold), ForeColor = color });
            Controls.Add(tarjeta);
        }
    }
}
