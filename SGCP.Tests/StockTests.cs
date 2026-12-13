using SGCP.BE;

namespace SGCP.Tests
{
    [TestClass]
    public class StockTests
    {
        [TestMethod]
        public void DisminuirCantidad_DescuentaLasUnidadesVendidas()
        {
            Stock_BE stock = new Stock_BE { CantidadDisponible = 10, StockMinimo = 3 };
            int resultante = stock.DisminuirCantidad(4);
            Assert.AreEqual(6, resultante);
            Assert.AreEqual(6, stock.CantidadDisponible);
        }

        [TestMethod]
        public void AumentarCantidad_SumaLaMercaderiaRecibida()
        {
            Stock_BE stock = new Stock_BE { CantidadDisponible = 2, StockMinimo = 3 };
            Assert.AreEqual(12, stock.AumentarCantidad(10));
        }

        [TestMethod]
        public void TieneBajoStock_EsVerdaderoCuandoLlegaAlMinimo()
        {
            Assert.IsTrue(new Stock_BE { CantidadDisponible = 3, StockMinimo = 3 }.TieneBajoStock());
            Assert.IsFalse(new Stock_BE { CantidadDisponible = 4, StockMinimo = 3 }.TieneBajoStock());
        }

        [TestMethod]
        public void TieneDisponible_PermiteVenderHastaElStockExacto()
        {
            Stock_BE stock = new Stock_BE { CantidadDisponible = 5 };
            Assert.IsTrue(stock.TieneDisponible(4));
            Assert.IsTrue(stock.TieneDisponible(5));     // valor límite
            Assert.IsFalse(stock.TieneDisponible(6));
        }
    }
}
