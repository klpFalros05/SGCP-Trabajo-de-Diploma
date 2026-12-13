using SGCP.BE;
using SGCP.BLL;

namespace SGCP.Tests
{
    [TestClass]
    public class CompraTests
    {
        private Producto_BE Producto(int id, decimal precio)
        {
            return new Producto_BE { Id = id, Nombre = "Perfume " + id, PrecioVentaActual = precio };
        }

        [TestMethod]
        public void AgregarProducto_NuevoProductoCreaUnItem()
        {
            Carrito_BE carrito = new Carrito_BE();
            carrito.AgregarProducto(Producto(1, 1000m), 2);
            Assert.AreEqual(1, carrito.Items.Count);
            Assert.AreEqual(2000m, carrito.Total);
        }

        [TestMethod]
        public void AgregarProducto_ProductoRepetidoSumaCantidad()
        {
            Carrito_BE carrito = new Carrito_BE();
            Producto_BE producto = Producto(1, 1000m);
            carrito.AgregarProducto(producto, 2);
            carrito.AgregarProducto(producto, 3);
            Assert.AreEqual(1, carrito.Items.Count);
            Assert.AreEqual(5, carrito.Items[0].Cantidad);
            Assert.AreEqual(5000m, carrito.Total);
        }

        [TestMethod]
        public void ModificarCantidad_RecalculaElTotal()
        {
            Carrito_BE carrito = new Carrito_BE();
            carrito.AgregarProducto(Producto(1, 1000m), 2);
            carrito.AgregarProducto(Producto(2, 500m), 1);
            carrito.ModificarCantidad(carrito.Items[0], 1);
            Assert.AreEqual(1500m, carrito.Total);
            Assert.AreEqual(2, carrito.CantidadProductos());
        }

        [TestMethod]
        public void AplicarPago_ParcialDejaSaldoPendiente()
        {
            Venta_BE venta = new Venta_BE { Total = 10000m };
            venta.RecalcularSaldoPendiente();
            venta.AplicarPago(4000m);
            Assert.AreEqual(6000m, venta.SaldoPendiente);
            venta.AplicarPago(6000m);
            Assert.AreEqual(0m, venta.SaldoPendiente);
        }

        [TestMethod]
        public void CuentaCorriente_DebitoPorCompraYCreditoPorPago()
        {
            CuentaCorriente_BE cuenta = new CuentaCorriente_BE();
            Venta_BE venta = new Venta_BE { Total = 10000m, Fecha = DateTime.Now };
            cuenta.RegistrarDebito(venta);
            cuenta.RegistrarCredito(new Pago_BE { Venta = venta, Importe = 4000m, Fecha = DateTime.Now });
            Assert.AreEqual(6000m, cuenta.CalcularSaldo());
            Assert.AreEqual(2, cuenta.Movimientos.Count);
            Assert.AreEqual(6000m, cuenta.Movimientos[1].SaldoResultante);
        }

        // Factory: el egreso de stock de una venta se crea siempre igual
        [TestMethod]
        public void CrearEgreso_GeneraMovimientoDeEgreso()
        {
            DetalleVenta_BE detalle = new DetalleVenta_BE { Producto = Producto(1, 1000m), Cantidad = 3 };
            MovimientoStock_BE movimiento = new MovimientoStockFactory_BLL().CrearEgreso(detalle, 7);
            Assert.AreEqual(TipoMovimiento.Egreso, movimiento.TipoMovimiento);
            Assert.AreEqual(3, movimiento.Cantidad);
            Assert.AreEqual(7, movimiento.StockResultante);
        }
    }
}
