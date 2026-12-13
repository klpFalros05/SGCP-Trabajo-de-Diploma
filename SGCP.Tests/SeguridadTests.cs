using SGCP.BE;
using SGCP.BLL;

namespace SGCP.Tests
{
    [TestClass]
    public class SeguridadTests
    {
        private Accion_BE Accion(int id, string codigo)
        {
            return new Accion_BE { Id = id, Codigo = codigo, Nombre = codigo };
        }

        // Composite: el grupo Administrador recibe las acciones de sus subgrupos
        [TestMethod]
        public void Grupo_ObtieneLasAccionesDeSusSubgrupos()
        {
            Grupo_BE ventas = new Grupo_BE { Id = 1, Nombre = "Ventas" };
            ventas.Agregar(Accion(1, "PRO_GESTIONAR"));
            ventas.Agregar(Accion(2, "REP_GENERAR"));
            Grupo_BE seguridad = new Grupo_BE { Id = 2, Nombre = "Seguridad" };
            seguridad.Agregar(Accion(3, "SEG_USUARIOS"));
            Grupo_BE admin = new Grupo_BE { Id = 3, Nombre = "Administrador" };
            admin.Agregar(ventas);
            admin.Agregar(seguridad);

            Assert.AreEqual(3, admin.ObtenerAcciones().Count);
            Assert.IsTrue(admin.TieneAccion("SEG_USUARIOS"));
            Assert.IsFalse(ventas.TieneAccion("SEG_USUARIOS"));
        }

        [TestMethod]
        public void Grupo_NoRepiteAccionesCompartidas()
        {
            Accion_BE comun = Accion(1, "VEN_CONSULTAR");
            Grupo_BE a = new Grupo_BE { Id = 1, Nombre = "A" };
            Grupo_BE b = new Grupo_BE { Id = 2, Nombre = "B" };
            a.Agregar(comun);
            b.Agregar(comun);
            Grupo_BE padre = new Grupo_BE { Id = 3, Nombre = "Padre" };
            padre.Agregar(a);
            padre.Agregar(b);
            Assert.AreEqual(1, padre.ObtenerAcciones().Count);
        }

        [TestMethod]
        public void Grupo_ContieneDetectaSubgruposIndirectos()
        {
            Grupo_BE nieto = new Grupo_BE { Id = 1, Nombre = "Nieto" };
            Grupo_BE hijo = new Grupo_BE { Id = 2, Nombre = "Hijo" };
            Grupo_BE abuelo = new Grupo_BE { Id = 3, Nombre = "Abuelo" };
            hijo.Agregar(nieto);
            abuelo.Agregar(hijo);
            Assert.IsTrue(abuelo.Contiene(nieto));
            Assert.IsFalse(nieto.Contiene(abuelo));
        }

        [TestMethod]
        public void Usuario_SeBloqueaAlTercerIntentoFallido()
        {
            Usuario_BE usuario = new Usuario_BE { NombreUsuario = "prueba" };
            Assert.IsFalse(usuario.RegistrarIntentoFallido());
            Assert.IsFalse(usuario.RegistrarIntentoFallido());
            Assert.IsTrue(usuario.RegistrarIntentoFallido());
            usuario.ReiniciarIntentos();
            Assert.AreEqual(0, usuario.IntentosFallidos);
        }

        [TestMethod]
        public void Usuario_ClaveTemporalObligaACambiarla()
        {
            Usuario_BE usuario = new Usuario_BE();
            usuario.EstablecerClaveTemporal(Encriptador_BLL.Hashear("Temp1234"));
            Assert.IsTrue(usuario.DebeCambiarClave);
            Assert.IsTrue(usuario.VerificarClave(Encriptador_BLL.Hashear("Temp1234")));
            usuario.CambiarClave(Encriptador_BLL.Hashear("Nueva2026"));
            Assert.IsFalse(usuario.DebeCambiarClave);
        }

        [TestMethod]
        public void EsClaveSegura_ExigeOchoCaracteresConLetrasYNumeros()
        {
            Assert.IsTrue(Encriptador_BLL.EsClaveSegura("Perfume2026"));
            Assert.IsFalse(Encriptador_BLL.EsClaveSegura("abc123"));
            Assert.IsFalse(Encriptador_BLL.EsClaveSegura("soloLetras"));
            Assert.IsFalse(Encriptador_BLL.EsClaveSegura("12345678"));
        }

        [TestMethod]
        public void GenerarClaveTemporal_CumpleLaPoliticaDeClaves()
        {
            for (int i = 0; i < 20; i++)
                Assert.IsTrue(Encriptador_BLL.EsClaveSegura(Encriptador_BLL.GenerarClaveTemporal()));
        }

        [TestMethod]
        public void Hashear_NoGuardaLaClaveEnTextoPlano()
        {
            string hash = Encriptador_BLL.Hashear("admin123");
            Assert.AreEqual(64, hash.Length);
            Assert.AreNotEqual("admin123", hash);
            Assert.AreEqual(hash, Encriptador_BLL.Hashear("admin123"));
        }
    }
}
