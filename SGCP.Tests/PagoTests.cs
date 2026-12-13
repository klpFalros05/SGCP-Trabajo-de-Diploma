using SGCP.BE;

namespace SGCP.Tests
{
    [TestClass]
    public class PagoTests
    {
        [TestMethod]
        public void EsValido_AceptaPagoParcialYTotal()
        {
            Assert.IsTrue(new Pago_BE { Importe = 500m }.EsValido(1000m));
            Assert.IsTrue(new Pago_BE { Importe = 1000m }.EsValido(1000m));
        }

        [TestMethod]
        public void EsValido_RechazaImporteMayorAlSaldoOCero()
        {
            Assert.IsFalse(new Pago_BE { Importe = 1500m }.EsValido(1000m));
            Assert.IsFalse(new Pago_BE { Importe = 0m }.EsValido(1000m));
        }
    }
}
