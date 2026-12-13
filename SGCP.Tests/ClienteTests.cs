using SGCP.BE;
using SGCP.BLL;

namespace SGCP.Tests
{
    [TestClass]
    public class ClienteTests
    {
        [TestMethod]
        public void ModificarDatos_QuitaEspaciosDeMas()
        {
            Cliente_BE cliente = new Cliente_BE { Nombre = "Ana", Apellido = "Pérez" };
            cliente.ModificarDatos("  Ana María ", " Pérez ", null);

            Assert.AreEqual("Ana María", cliente.Nombre);
            Assert.AreEqual("Pérez", cliente.Apellido);
            Assert.AreEqual("", cliente.Telefono);
        }

        // Si el comprador se registró solo, su nombre de usuario es el correo
        [TestMethod]
        public void CambiarCorreo_ActualizaTambienElNombreDeUsuario()
        {
            Cliente_BE cliente = new Cliente_BE { Usuario = new Usuario_BE { NombreUsuario = "viejo@mail.com", Correo = "viejo@mail.com" } };
            cliente.CambiarCorreo(" nuevo@mail.com ");

            Assert.AreEqual("nuevo@mail.com", cliente.Usuario.Correo);
            Assert.AreEqual("nuevo@mail.com", cliente.Usuario.NombreUsuario);
        }

        [TestMethod]
        public void CambiarCorreo_RespetaUnNombreDeUsuarioDistinto()
        {
            Cliente_BE cliente = new Cliente_BE { Usuario = new Usuario_BE { NombreUsuario = "jperez", Correo = "juan.perez@mail.com" } };
            cliente.CambiarCorreo("juanp@mail.com");

            Assert.AreEqual("juanp@mail.com", cliente.Usuario.Correo);
            Assert.AreEqual("jperez", cliente.Usuario.NombreUsuario);
        }

        [TestMethod]
        public void ValidarDatos_PideNombreYApellido()
        {
            List<string> errores = CtrlCliente_BLL.ValidarDatos("", " ", "");
            Assert.AreEqual(2, errores.Count);
        }

        [TestMethod]
        public void ValidarDatos_AceptaTelefonoVacioOConFormato()
        {
            Assert.AreEqual(0, CtrlCliente_BLL.ValidarDatos("Ana", "Pérez", "").Count);
            Assert.AreEqual(0, CtrlCliente_BLL.ValidarDatos("Ana", "Pérez", "+54 (341) 555-1234").Count);
        }

        [TestMethod]
        public void ValidarDatos_RechazaTelefonoConLetras()
        {
            List<string> errores = CtrlCliente_BLL.ValidarDatos("Ana", "Pérez", "341-ABC");
            Assert.AreEqual(1, errores.Count);
        }
    }
}
