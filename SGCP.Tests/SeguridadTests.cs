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
            string temporal = Encriptador_BLL.GenerarClaveTemporal();
            usuario.EstablecerClaveTemporal(Encriptador_BLL.Hashear(temporal));
            Assert.IsTrue(usuario.DebeCambiarClave);
            Assert.IsTrue(Encriptador_BLL.Verificar(temporal, usuario.PasswordHash));
            usuario.CambiarClave(Encriptador_BLL.Hashear("Nueva2026"));
            Assert.IsFalse(usuario.DebeCambiarClave);
            Assert.IsTrue(Encriptador_BLL.Verificar("Nueva2026", usuario.PasswordHash));
            Assert.IsFalse(Encriptador_BLL.Verificar(temporal, usuario.PasswordHash));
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
        public void Hashear_GeneraHashBCryptConSaltDistintoCadaVez()
        {
            string hash1 = Encriptador_BLL.Hashear("admin123");
            string hash2 = Encriptador_BLL.Hashear("admin123");
            Assert.IsTrue(hash1.StartsWith("$2"));
            Assert.IsTrue(hash1.Contains("$12$"));      // factor de trabajo 12
            Assert.AreEqual(60, hash1.Length);
            Assert.AreNotEqual(hash1, hash2);           // el salt es aleatorio
            Assert.IsTrue(Encriptador_BLL.Verificar("admin123", hash1));
            Assert.IsTrue(Encriptador_BLL.Verificar("admin123", hash2));
        }

        [TestMethod]
        public void Verificar_RechazaClaveIncorrectaOHashInvalido()
        {
            string hash = Encriptador_BLL.Hashear("Perfume2026");
            Assert.IsFalse(Encriptador_BLL.Verificar("perfume2026", hash));
            Assert.IsFalse(Encriptador_BLL.Verificar("", hash));
            Assert.IsFalse(Encriptador_BLL.Verificar("Perfume2026", "esto-no-es-un-hash"));
        }

        // Hash SHA-256 de "admin123" guardado por la versión anterior del sistema
        [TestMethod]
        public void Verificar_AceptaHashSha256AnteriorYPideMigrarlo()
        {
            const string hashAnterior = "240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9";
            Assert.IsTrue(Encriptador_BLL.EsHashAnterior(hashAnterior));
            Assert.IsTrue(Encriptador_BLL.Verificar("admin123", hashAnterior));
            Assert.IsFalse(Encriptador_BLL.Verificar("admin124", hashAnterior));
            Assert.IsTrue(Encriptador_BLL.NecesitaActualizarse(hashAnterior));

            string hashNuevo = Encriptador_BLL.Hashear("admin123");
            Assert.IsFalse(Encriptador_BLL.EsHashAnterior(hashNuevo));
            Assert.IsFalse(Encriptador_BLL.NecesitaActualizarse(hashNuevo));
        }

        [TestMethod]
        public void Hashear_RechazaClavesDeMasDe72Bytes()
        {
            string clave = new string('ñ', 40) + "1";   // 41 caracteres pero 81 bytes en UTF-8
            Assert.IsFalse(Encriptador_BLL.EsClaveSegura(clave));
            Assert.ThrowsException<ArgumentException>(() => Encriptador_BLL.Hashear(clave));
            Assert.IsFalse(Encriptador_BLL.Verificar(clave, Encriptador_BLL.Hashear("admin123")));
        }

        [TestMethod]
        public void ValidarCambioClave_DetectaLosErroresSinUsarLaBase()
        {
            Assert.AreEqual(0, AuthenticationService_BLL.ValidarCambioClave("Actual2026", "Nueva2026", "Nueva2026").Count);
            Assert.AreEqual(1, AuthenticationService_BLL.ValidarCambioClave("Actual2026", "Nueva2026", "Otra2026").Count);
            Assert.AreEqual(1, AuthenticationService_BLL.ValidarCambioClave("Actual2026", "corta1", "corta1").Count);
            Assert.AreEqual(1, AuthenticationService_BLL.ValidarCambioClave("Actual2026", "Actual2026", "Actual2026").Count);
            Assert.AreEqual(1, AuthenticationService_BLL.ValidarCambioClave("", "Nueva2026", "Nueva2026").Count);
        }
    }
}
