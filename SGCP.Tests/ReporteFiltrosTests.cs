using SGCP.BE;
using SGCP.BLL;

namespace SGCP.Tests
{
    // Prueban la combinación de filtros del reporte de ventas (RF05) sin usar la base de datos
    [TestClass]
    public class ReporteFiltrosTests
    {
        private Categoria_BE femeninos = new Categoria_BE { Id = 1, Nombre = "Femeninos" };
        private Categoria_BE masculinos = new Categoria_BE { Id = 2, Nombre = "Masculinos" };
        private EstadoVenta_BE confirmada = new EstadoVenta_BE { Id = 1, Codigo = "CONFIRMADA", Nombre = "Confirmada" };
        private EstadoVenta_BE cancelada = new EstadoVenta_BE { Id = 2, Codigo = "CANCELADA", Nombre = "Cancelada" };
        private Producto_BE perfumeA, perfumeB;

        [TestInitialize]
        public void Preparar()
        {
            perfumeA = new Producto_BE { Id = 1, Nombre = "Perfume A", Categoria = femeninos };
            perfumeB = new Producto_BE { Id = 2, Nombre = "Perfume B", Categoria = masculinos };
        }

        private DetalleVenta_BE Detalle(Producto_BE producto, int cantidad, decimal precio)
        {
            DetalleVenta_BE detalle = new DetalleVenta_BE { Producto = producto, Cantidad = cantidad, PrecioVentaUnitario = precio };
            detalle.CalcularSubtotal();
            return detalle;
        }

        private Venta_BE Venta(string numero, EstadoVenta_BE estado, params DetalleVenta_BE[] detalles)
        {
            Venta_BE venta = new Venta_BE { NumeroVenta = numero, Fecha = DateTime.Today, EstadoVenta = estado, Cliente = new Cliente_BE { Nombre = "Ana", Apellido = "Pérez" } };
            foreach (DetalleVenta_BE detalle in detalles)
                venta.AgregarDetalle(detalle);
            venta.CalcularTotal();
            return venta;
        }

        // V-1: 2 de A ($200) + 1 de B ($50) = $250, confirmada · V-2: 3 de B ($150), cancelada
        private List<Venta_BE> Ventas()
        {
            return new List<Venta_BE>
            {
                Venta("V-1", confirmada, Detalle(perfumeA, 2, 100m), Detalle(perfumeB, 1, 50m)),
                Venta("V-2", cancelada, Detalle(perfumeB, 3, 50m))
            };
        }

        private FiltroReporte_BE Filtro()
        {
            return new FiltroReporte_BE { FechaDesde = DateTime.Today, FechaHasta = DateTime.Today };
        }

        private decimal SumaColumna(ResultadoReporte_BE resultado, string columna)
        {
            decimal suma = 0;
            foreach (System.Data.DataRow fila in resultado.Tabla.Rows)
                suma += (decimal)fila[columna];
            return suma;
        }

        [TestMethod]
        public void SinFiltrosDeProducto_MuestraTodasLasVentasConSuTotal()
        {
            ResultadoReporte_BE resultado = new SalesReportGenerator_BLL().ArmarResultado(Ventas(), Filtro());
            Assert.AreEqual(2, resultado.CantidadResultados);
            Assert.AreEqual(400m, SumaColumna(resultado, "Importe"));
            Assert.AreEqual(400m, resultado.Valores.Sum());
        }

        [TestMethod]
        public void FiltroPorProducto_SoloSumaLosImportesDeEseProducto()
        {
            FiltroReporte_BE filtro = Filtro();
            filtro.Producto = perfumeA;
            ResultadoReporte_BE resultado = new SalesReportGenerator_BLL().ArmarResultado(Ventas(), filtro);
            Assert.AreEqual(1, resultado.CantidadResultados);
            Assert.AreEqual(2, (int)resultado.Tabla.Rows[0]["Unidades"]);
            Assert.AreEqual(200m, (decimal)resultado.Tabla.Rows[0]["Importe"]);
            Assert.AreEqual(250m, (decimal)resultado.Tabla.Rows[0]["Total venta"]);
            Assert.AreEqual(200m, resultado.Valores.Sum());    // el gráfico coincide con la tabla
        }

        [TestMethod]
        public void FiltroPorCategoriaYEstado_SeCombinan()
        {
            FiltroReporte_BE filtro = Filtro();
            filtro.Categoria = masculinos;
            filtro.EstadoVenta = cancelada;
            ResultadoReporte_BE resultado = new SalesReportGenerator_BLL().ArmarResultado(Ventas(), filtro);
            Assert.AreEqual(1, resultado.CantidadResultados);
            Assert.AreEqual("V-2", (string)resultado.Tabla.Rows[0]["Número"]);
            Assert.AreEqual(150m, SumaColumna(resultado, "Importe"));
        }

        [TestMethod]
        public void FiltrosSinCoincidencias_NoDevuelvenResultados()
        {
            FiltroReporte_BE filtro = Filtro();
            filtro.Producto = perfumeA;
            filtro.EstadoVenta = cancelada;
            ResultadoReporte_BE resultado = new SalesReportGenerator_BLL().ArmarResultado(Ventas(), filtro);
            Assert.IsFalse(resultado.TieneResultados());
            Assert.AreEqual(0, resultado.Valores.Count);
        }
    }
}
