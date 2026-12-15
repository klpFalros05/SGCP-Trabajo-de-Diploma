using SGCP.BE;
using SGCP.DAL;

namespace SGCP.BLL
{
    public class CtrlUsuario_BLL
    {
        // Cada operación pide su propia acción (permisos granulares)
        private ResultadoOperacion VerificarPermiso(string codigo, string operacion)
        {
            if (!SesionActual_BLL.ObtenerInstancia().TienePermiso(codigo))
                return ResultadoOperacion.Error("No tiene permiso para " + operacion + ".");
            return null;
        }

        public List<Usuario_BE> Listar(string texto)
        {
            using (SGCPDbContext context = new SGCPDbContext())
                return new RepositorioUsuario_DAL(context).Listar(texto);
        }

        public List<Grupo_BE> ListarGrupos()
        {
            using (SGCPDbContext context = new SGCPDbContext())
                return new RepositorioGrupo_DAL(context).Listar();
        }

        public List<EstadoUsuario_BE> ListarEstados()
        {
            using (SGCPDbContext context = new SGCPDbContext())
                return new RepositorioUsuario_DAL(context).ListarEstados();
        }

        private List<string> Validar(string nombreUsuario, string correo, List<int> idsGrupos)
        {
            List<string> errores = new List<string>();
            if (string.IsNullOrWhiteSpace(nombreUsuario)) errores.Add("Ingrese el nombre de usuario.");
            if (string.IsNullOrWhiteSpace(correo) || !correo.Contains("@") || !correo.Contains(".")) errores.Add("Ingrese un correo electrónico válido.");
            if (idsGrupos == null || idsGrupos.Count == 0) errores.Add("El usuario debe pertenecer al menos a un grupo.");
            return errores;
        }

        public ResultadoOperacion Agregar(string nombreUsuario, string correo, List<int> idsGrupos)
        {
            ResultadoOperacion sinPermiso = VerificarPermiso("USU_AGREGAR", "agregar usuarios");
            if (sinPermiso != null)
                return sinPermiso;
            List<string> errores = Validar(nombreUsuario, correo, idsGrupos);
            if (errores.Count > 0)
                return ResultadoOperacion.Error(errores);

            using (SGCPDbContext context = new SGCPDbContext())
            {
                RepositorioUsuario_DAL repo = new RepositorioUsuario_DAL(context);
                if (repo.ExisteNombreOCorreo(nombreUsuario.Trim(), correo.Trim(), 0))
                    return ResultadoOperacion.Error("Ya existe un usuario con ese nombre o correo.");

                string claveTemporal = Encriptador_BLL.GenerarClaveTemporal();
                Usuario_BE usuario = new Usuario_BE
                {
                    NombreUsuario = nombreUsuario.Trim(),
                    Correo = correo.Trim(),
                    FechaAlta = DateTime.Now,
                    EstadoUsuario = repo.ObtenerEstado("Activo")
                };
                usuario.EstablecerClaveTemporal(Encriptador_BLL.Hashear(claveTemporal));
                usuario.Grupos.AddRange(repo.ObtenerGrupos(idsGrupos));
                repo.Agregar(usuario);
                repo.Guardar();
                return ResultadoOperacion.Ok("El usuario fue creado." + Environment.NewLine + Environment.NewLine +
                    "Clave temporal: " + claveTemporal + Environment.NewLine + "Deberá cambiarla en su primer inicio de sesión.");
            }
        }

        public ResultadoOperacion Modificar(int idUsuario, string correo, List<int> idsGrupos, EstadoUsuario_BE estado)
        {
            ResultadoOperacion sinPermiso = VerificarPermiso("USU_MODIFICAR", "modificar usuarios");
            if (sinPermiso != null)
                return sinPermiso;

            using (SGCPDbContext context = new SGCPDbContext())
            {
                RepositorioUsuario_DAL repo = new RepositorioUsuario_DAL(context);
                Usuario_BE usuario = repo.ObtenerPorId(idUsuario);
                if (usuario == null)
                    return ResultadoOperacion.Error("El usuario no existe.");
                List<string> errores = Validar(usuario.NombreUsuario, correo, idsGrupos);
                if (estado == null) errores.Add("Seleccione el estado del usuario.");
                if (errores.Count > 0)
                    return ResultadoOperacion.Error(errores);
                if (repo.ExisteNombreOCorreo(usuario.NombreUsuario, correo.Trim(), usuario.Id))
                    return ResultadoOperacion.Error("Ya existe otro usuario con ese correo.");
                if (EsUsuarioActual(usuario) && estado.Nombre != "Activo")
                    return ResultadoOperacion.Error("No puede bloquear ni desactivar su propio usuario.");

                List<Grupo_BE> grupos = repo.ObtenerGrupos(idsGrupos);
                bool siguiendoAdmin = estado.Nombre == "Activo" && grupos.Any(g => g.Nombre == "Administrador");
                if (usuario.PerteneceAGrupo("Administrador") && !siguiendoAdmin && repo.ContarActivosEnGrupo("Administrador", usuario.Id) == 0)
                    return ResultadoOperacion.Error("Debe quedar al menos un usuario activo en el grupo Administrador.");

                // En los compradores el nombre de usuario es el correo, por eso cambian juntos
                if (usuario.NombreUsuario == usuario.Correo)
                    usuario.NombreUsuario = correo.Trim();
                usuario.Correo = correo.Trim();
                usuario.EstadoUsuario = repo.ObtenerEstado(estado.Nombre);
                if (usuario.EstaActivo())
                    usuario.ReiniciarIntentos();
                foreach (Grupo_BE grupo in usuario.Grupos.Where(g => !idsGrupos.Contains(g.Id)).ToList())
                    usuario.Grupos.Remove(grupo);
                foreach (Grupo_BE grupo in grupos.Where(g => !usuario.Grupos.Contains(g)))
                    usuario.Grupos.Add(grupo);
                repo.Guardar();
                return ResultadoOperacion.Ok("Los cambios fueron guardados. Los permisos se aplican en el próximo inicio de sesión del usuario.");
            }
        }

        // Baja lógica: el usuario queda inactivo y se conserva su historial
        public ResultadoOperacion Eliminar(int idUsuario)
        {
            ResultadoOperacion sinPermiso = VerificarPermiso("USU_BAJA", "dar de baja usuarios");
            if (sinPermiso != null)
                return sinPermiso;

            using (SGCPDbContext context = new SGCPDbContext())
            {
                RepositorioUsuario_DAL repo = new RepositorioUsuario_DAL(context);
                Usuario_BE usuario = repo.ObtenerPorId(idUsuario);
                if (usuario == null)
                    return ResultadoOperacion.Error("El usuario no existe.");
                if (EsUsuarioActual(usuario))
                    return ResultadoOperacion.Error("No puede eliminar su propio usuario.");
                if (usuario.PerteneceAGrupo("Administrador") && repo.ContarActivosEnGrupo("Administrador", usuario.Id) == 0)
                    return ResultadoOperacion.Error("Debe quedar al menos un usuario activo en el grupo Administrador.");
                usuario.EstadoUsuario = repo.ObtenerEstado("Inactivo");
                repo.Guardar();
                return ResultadoOperacion.Ok("El usuario " + usuario.NombreUsuario + " fue dado de baja. Su historial se conserva.");
            }
        }

        public ResultadoOperacion ResetearClave(int idUsuario)
        {
            ResultadoOperacion sinPermiso = VerificarPermiso("USU_RESETEAR_CLAVE", "resetear claves de usuarios");
            if (sinPermiso != null)
                return sinPermiso;

            using (SGCPDbContext context = new SGCPDbContext())
            {
                RepositorioUsuario_DAL repo = new RepositorioUsuario_DAL(context);
                Usuario_BE usuario = repo.ObtenerPorId(idUsuario);
                if (usuario == null)
                    return ResultadoOperacion.Error("El usuario no existe.");
                string claveTemporal = Encriptador_BLL.GenerarClaveTemporal();
                usuario.EstablecerClaveTemporal(Encriptador_BLL.Hashear(claveTemporal));
                usuario.EstadoUsuario = repo.ObtenerEstado("Activo");
                repo.Guardar();
                return ResultadoOperacion.Ok("La clave de " + usuario.NombreUsuario + " fue reseteada y el usuario quedó activo." + Environment.NewLine + Environment.NewLine +
                    "Clave temporal: " + claveTemporal + Environment.NewLine + "Deberá cambiarla en su próximo inicio de sesión.");
            }
        }

        private bool EsUsuarioActual(Usuario_BE usuario)
        {
            Usuario_BE actual = SesionActual_BLL.ObtenerInstancia().ObtenerUsuario();
            return actual != null && actual.Id == usuario.Id;
        }
    }
}
