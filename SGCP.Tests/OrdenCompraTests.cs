using SGCP.BE;

namespace SGCP.Tests
{
    [TestClass]
    public class OrdenCompraTests
    {
        private OrdenCompra_BE CrearOrden()
        {
            OrdenCompra_BE orden = new OrdenCompra_BE
            {
                NumeroOrden = "OC-0001",
                EstadoOrdenCompra = new EstadoOrdenCompra_BE { Codigo = "PENDIENTE", Nombre = "Pendiente" }
            };
            orden.AgregarItem(new Producto_BE { Id = 1, Nombre = "Perfume A" }, 10, 1000m);
            orden.Items[0].Id = 1;
            return orden;
        }

        private DatosRecepcionDTO Recepcion(OrdenCompra_BE orden, int cantidad)
        {
            DatosRecepcionDTO datos = new DatosRecepcionDTO { NumeroOrden = orden.NumeroOrden, NumeroComprobante = "R-0001-00000001" };
            datos.Cantidades.Add(new CantidadRecibidaDTO { Item = orden.Items[0], Cantidad = cantidad });
            return datos;
        }

        [TestMethod]
        public void AgregarItem_CalculaElTotal()
        {
            Assert.AreEqual(10000m, CrearOrden().Total);
        }

        [TestMethod]
        public void ValidarRecepcion_AceptaCantidadDentroDeLoPendiente()
        {
            OrdenCompra_BE orden = CrearOrden();
            Assert.IsTrue(orden.ValidarRecepcion(Recepcion(orden, 6)).EsValido());
        }

        [TestMethod]
        public void ValidarRecepcion_RechazaCantidadMayorALaPendiente()
        {
            OrdenCompra_BE orden = CrearOrden();
            Assert.IsFalse(orden.ValidarRecepcion(Recepcion(orden, 11)).EsValido());
        }

        [TestMethod]
        public void ValidarRecepcion_RechazaOrdenCerrada()
        {
            OrdenCompra_BE orden = CrearOrden();
            orden.EstablecerEstado(new EstadoOrdenCompra_BE { Codigo = "CERRADA", Nombre = "Cerrada" });
            Assert.IsFalse(orden.ValidarRecepcion(Recepcion(orden, 1)).EsValido());
        }

        [TestMethod]
        public void RecepcionParcial_DejaCantidadPendiente()
        {
            OrdenCompra_BE orden = CrearOrden();
            orden.RegistrarCantidadRecibida(orden.Items[0], 4);
            Assert.AreEqual(6, orden.Items[0].CantidadPendiente);
            Assert.IsTrue(orden.ExistenCantidadesPendientes());
            orden.RegistrarCantidadRecibida(orden.Items[0], 6);
            Assert.IsFalse(orden.ExistenCantidadesPendientes());
        }

        [TestMethod]
        public void ValidarRecepcion_RechazaComprobanteVacio()
        {
            OrdenCompra_BE orden = CrearOrden();
            DatosRecepcionDTO datos = Recepcion(orden, 2);
            datos.NumeroComprobante = "";
            Assert.IsFalse(orden.ValidarRecepcion(datos).EsValido());
        }

        [TestMethod]
        public void ValidarRecepcion_RechazaSinCantidadesRecibidas()
        {
            OrdenCompra_BE orden = CrearOrden();
            ResultadoValidacion resultado = orden.ValidarRecepcion(Recepcion(orden, 0));
            Assert.IsFalse(resultado.EsValido());
            Assert.AreEqual(1, resultado.ObtenerErrores().Count);
        }

        [TestMethod]
        public void PuedeRecibir_AceptaExactamenteLoPendiente()
        {
            OrdenCompra_BE orden = CrearOrden();
            Assert.IsTrue(orden.Items[0].PuedeRecibir(10));
            Assert.IsFalse(orden.Items[0].PuedeRecibir(11));
        }

        [TestMethod]
        public void RecepcionTotal_NoDejaCantidadesPendientes()
        {
            OrdenCompra_BE orden = CrearOrden();
            orden.RegistrarCantidadRecibida(orden.Items[0], 6);
            Assert.IsTrue(orden.ExistenCantidadesPendientes());     // recepción parcial
            orden.RegistrarCantidadRecibida(orden.Items[0], 4);
            Assert.AreEqual(0, orden.Items[0].CantidadPendiente);
            Assert.IsFalse(orden.ExistenCantidadesPendientes());    // recepción total: la orden se puede cerrar
        }
    }
}
