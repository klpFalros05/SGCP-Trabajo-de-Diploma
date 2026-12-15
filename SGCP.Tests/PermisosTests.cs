using SGCP.BE;
using SGCP.BLL;

namespace SGCP.Tests
{
    // Permisos granulares: cada operación pide su propia acción (consultar, agregar, modificar, dar de baja).
    // Los controladores verifican el permiso antes de tocar la base, por eso se prueban sin base de datos.
    [TestClass]
    public class PermisosTests
    {
        private void IniciarSesionCon(params string[] codigos)
        {
            List<Accion_BE> permisos = codigos.Select(c => new Accion_BE { Codigo = c, Nombre = c }).ToList();
            SesionActual_BLL.ObtenerInstancia().Iniciar(new Usuario_BE { NombreUsuario = "prueba" }, permisos, null);
        }

        [TestCleanup]
        public void CerrarSesion()
        {
            SesionActual_BLL.ObtenerInstancia().Cerrar();
        }

        [TestMethod]
        public void Producto_SoloConsultarNoPuedeAgregarNiModificarNiDarDeBaja()
        {
            IniciarSesionCon("PRO_CONSULTAR");
            CtrlProducto_BLL ctrl = new CtrlProducto_BLL();
            StringAssert.Contains(ctrl.Registrar(new Producto_BE(), 1, 1).MensajeCompleto(), "agregar productos");
            StringAssert.Contains(ctrl.Modificar(new Producto_BE { Id = 1 }, 1).MensajeCompleto(), "modificar productos");
            StringAssert.Contains(ctrl.CambiarEstado(1, false).MensajeCompleto(), "dar de baja");
        }

        [TestMethod]
        public void Producto_RolQueAgregaYModificaNoPuedeDarDeBaja()
        {
            IniciarSesionCon("PRO_CONSULTAR", "PRO_AGREGAR", "PRO_MODIFICAR");
            ResultadoOperacion resultado = new CtrlProducto_BLL().CambiarEstado(1, false);
            Assert.IsFalse(resultado.Exitoso);
            StringAssert.Contains(resultado.MensajeCompleto(), "No tiene permiso para dar de baja o reactivar productos.");
        }

        [TestMethod]
        public void Cliente_ModificarNoHabilitaAgregarNiDarDeBaja()
        {
            IniciarSesionCon("CLI_CONSULTAR", "CLI_MODIFICAR");
            CtrlCliente_BLL ctrl = new CtrlCliente_BLL();
            StringAssert.Contains(ctrl.Agregar("Ana", "Ruiz", "3415550000", "ana@mail.com").MensajeCompleto(), "agregar clientes");
            StringAssert.Contains(ctrl.CambiarEstado(1, false).MensajeCompleto(), "dar de baja o reactivar clientes");
        }

        [TestMethod]
        public void Usuario_AgregarNoHabilitaDarDeBajaNiResetearClave()
        {
            IniciarSesionCon("USU_CONSULTAR", "USU_AGREGAR");
            CtrlUsuario_BLL ctrl = new CtrlUsuario_BLL();
            StringAssert.Contains(ctrl.Eliminar(1).MensajeCompleto(), "dar de baja usuarios");
            StringAssert.Contains(ctrl.ResetearClave(1).MensajeCompleto(), "resetear claves");
        }

        [TestMethod]
        public void Grupo_ModificarNoHabilitaAgregarNiEliminar()
        {
            IniciarSesionCon("GRU_CONSULTAR", "GRU_MODIFICAR");
            CtrlGrupo_BLL ctrl = new CtrlGrupo_BLL();
            StringAssert.Contains(ctrl.Agregar("Nuevo", "", new List<int>(), new List<int>()).MensajeCompleto(), "agregar grupos");
            StringAssert.Contains(ctrl.Eliminar(1).MensajeCompleto(), "eliminar grupos");
        }

        [TestMethod]
        public void Categoria_ConModificarNoPuedeAgregarUnaNueva()
        {
            IniciarSesionCon("CTG_CONSULTAR", "CTG_MODIFICAR");
            ResultadoOperacion resultado = new CtrlCategoria_BLL().Guardar(new Categoria_BE { Id = 0, Codigo = "NUE", Nombre = "Nueva" });
            StringAssert.Contains(resultado.MensajeCompleto(), "agregar categorías");
        }
    }
}
