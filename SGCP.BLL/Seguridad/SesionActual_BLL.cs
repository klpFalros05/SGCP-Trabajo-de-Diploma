using SGCP.BE;

namespace SGCP.BLL
{
    // Patrón Singleton: una única sesión para toda la aplicación
    public class SesionActual_BLL
    {
        private static SesionActual_BLL instancia;
        private Usuario_BE usuario;
        private Cliente_BE cliente;
        private List<Accion_BE> permisos = new List<Accion_BE>();

        private SesionActual_BLL()
        {
        }

        public static SesionActual_BLL ObtenerInstancia()
        {
            if (instancia == null)
                instancia = new SesionActual_BLL();
            return instancia;
        }

        public void Iniciar(Usuario_BE usuario, List<Accion_BE> permisos, Cliente_BE cliente)
        {
            this.usuario = usuario;
            this.permisos = permisos;
            this.cliente = cliente;
        }

        public void Cerrar()
        {
            usuario = null;
            cliente = null;
            permisos = new List<Accion_BE>();
        }

        public bool EstaIniciada()
        {
            return usuario != null;
        }

        public Usuario_BE ObtenerUsuario()
        {
            return usuario;
        }

        public Cliente_BE ObtenerCliente()
        {
            return cliente;
        }

        public List<Accion_BE> ObtenerPermisos()
        {
            return permisos;
        }

        // Los compradores tienen un cliente asociado; el personal del local no
        public bool EsComprador()
        {
            return cliente != null;
        }

        public bool EsAdministrador()
        {
            return usuario != null && cliente == null;
        }

        public bool TienePermiso(string codigoAccion)
        {
            return permisos.Any(p => p.Codigo == codigoAccion);
        }
    }
}
