using SGCP.BE;

namespace SGCP.BLL
{
    // Patrón Singleton: una única sesión para toda la aplicación
    public class SesionActual_BLL
    {
        private static SesionActual_BLL instancia;
        private Usuario usuario;
        private Cliente cliente;
        private List<Accion> permisos = new List<Accion>();

        private SesionActual_BLL()
        {
        }

        public static SesionActual_BLL ObtenerInstancia()
        {
            if (instancia == null)
                instancia = new SesionActual_BLL();
            return instancia;
        }

        public void Iniciar(Usuario usuario, List<Accion> permisos, Cliente cliente)
        {
            this.usuario = usuario;
            this.permisos = permisos;
            this.cliente = cliente;
        }

        public void Cerrar()
        {
            usuario = null;
            cliente = null;
            permisos = new List<Accion>();
        }

        public bool EstaIniciada()
        {
            return usuario != null;
        }

        public Usuario ObtenerUsuario()
        {
            return usuario;
        }

        public Cliente ObtenerCliente()
        {
            return cliente;
        }

        public bool EsAdministrador()
        {
            return usuario != null && usuario.PerteneceAGrupo("Administrador");
        }

        public bool TienePermiso(string codigoAccion)
        {
            return permisos.Any(p => p.Codigo == codigoAccion);
        }
    }
}
