using SGCP.BE;
using SGCP.DAL;

namespace SGCP.BLL
{
    public class CtrlGrupo_BLL
    {
        private static readonly string[] GruposDelSistema = { "Administrador", "Comprador" };

        // Cada operación pide su propia acción (permisos granulares)
        private ResultadoOperacion VerificarPermiso(string codigo, string operacion)
        {
            if (!SesionActual_BLL.ObtenerInstancia().TienePermiso(codigo))
                return ResultadoOperacion.Error("No tiene permiso para " + operacion + ".");
            return null;
        }

        public List<Grupo_BE> Listar()
        {
            using (SGCPDbContext context = new SGCPDbContext())
                return new RepositorioGrupo_DAL(context).Listar();
        }

        public List<Accion_BE> ListarAcciones()
        {
            using (SGCPDbContext context = new SGCPDbContext())
                return new RepositorioGrupo_DAL(context).ListarAcciones();
        }

        public ResultadoOperacion Agregar(string nombre, string descripcion, List<int> idsAcciones, List<int> idsSubgrupos)
        {
            return Guardar(0, nombre, descripcion, idsAcciones, idsSubgrupos);
        }

        public ResultadoOperacion Modificar(int idGrupo, string nombre, string descripcion, List<int> idsAcciones, List<int> idsSubgrupos)
        {
            return Guardar(idGrupo, nombre, descripcion, idsAcciones, idsSubgrupos);
        }

        private ResultadoOperacion Guardar(int idGrupo, string nombre, string descripcion, List<int> idsAcciones, List<int> idsSubgrupos)
        {
            ResultadoOperacion sinPermiso = idGrupo == 0
                ? VerificarPermiso("GRU_AGREGAR", "agregar grupos")
                : VerificarPermiso("GRU_MODIFICAR", "modificar grupos");
            if (sinPermiso != null)
                return sinPermiso;
            List<string> errores = new List<string>();
            if (string.IsNullOrWhiteSpace(nombre)) errores.Add("Ingrese el nombre del grupo.");
            if (idsAcciones.Count + idsSubgrupos.Count == 0) errores.Add("El grupo debe tener al menos una acción o un subgrupo.");
            if (errores.Count > 0)
                return ResultadoOperacion.Error(errores);

            using (SGCPDbContext context = new SGCPDbContext())
            {
                RepositorioGrupo_DAL repo = new RepositorioGrupo_DAL(context);
                if (repo.ExisteNombre(nombre.Trim(), idGrupo))
                    return ResultadoOperacion.Error("Ya existe un grupo con el nombre " + nombre.Trim() + ".");

                List<Grupo_BE> todos = repo.Listar();
                Grupo_BE grupo;
                if (idGrupo == 0)
                {
                    grupo = new Grupo_BE();
                    repo.Agregar(grupo);
                }
                else
                {
                    grupo = todos.FirstOrDefault(g => g.Id == idGrupo);
                    if (grupo == null)
                        return ResultadoOperacion.Error("El grupo no existe.");
                    if (GruposDelSistema.Contains(grupo.Nombre) && grupo.Nombre != nombre.Trim())
                        return ResultadoOperacion.Error("El grupo " + grupo.Nombre + " es del sistema y no se puede renombrar.");
                }

                // Composite: un grupo no puede contenerse a sí mismo ni directa ni indirectamente
                List<Grupo_BE> subgrupos = todos.Where(g => idsSubgrupos.Contains(g.Id)).ToList();
                foreach (Grupo_BE subgrupo in subgrupos)
                {
                    if (idGrupo != 0 && (subgrupo.Id == grupo.Id || subgrupo.Contiene(grupo)))
                        return ResultadoOperacion.Error("No se puede agregar " + subgrupo.Nombre + ": se formaría un ciclo, porque ese grupo ya contiene a " + grupo.Nombre + ".");
                }

                grupo.Nombre = nombre.Trim();
                grupo.Descripcion = descripcion;
                foreach (PermisoComponente_BE componente in grupo.ObtenerComponentes())
                {
                    bool sigue = componente is Accion_BE accion ? idsAcciones.Contains(accion.Id) : idsSubgrupos.Contains(((Grupo_BE)componente).Id);
                    if (!sigue)
                        grupo.Quitar(componente);
                }
                foreach (Accion_BE accion in repo.ObtenerAcciones(idsAcciones))
                    grupo.Agregar(accion);
                foreach (Grupo_BE subgrupo in subgrupos)
                    grupo.Agregar(subgrupo);
                repo.Guardar();
                return ResultadoOperacion.Ok("El grupo fue guardado. Tiene " + grupo.ObtenerAcciones().Count + " acciones en total (incluyendo las de sus subgrupos).");
            }
        }

        public ResultadoOperacion Eliminar(int idGrupo)
        {
            ResultadoOperacion sinPermiso = VerificarPermiso("GRU_ELIMINAR", "eliminar grupos");
            if (sinPermiso != null)
                return sinPermiso;

            using (SGCPDbContext context = new SGCPDbContext())
            {
                RepositorioGrupo_DAL repo = new RepositorioGrupo_DAL(context);
                Grupo_BE grupo = repo.ObtenerPorId(idGrupo);
                if (grupo == null)
                    return ResultadoOperacion.Error("El grupo no existe.");
                if (GruposDelSistema.Contains(grupo.Nombre))
                    return ResultadoOperacion.Error("El grupo " + grupo.Nombre + " es del sistema y no se puede eliminar.");
                if (repo.TieneUsuarios(idGrupo))
                    return ResultadoOperacion.Error("No se puede eliminar: el grupo tiene usuarios asignados.");
                if (repo.EsSubgrupoDeOtro(idGrupo))
                    return ResultadoOperacion.Error("No se puede eliminar: el grupo forma parte de otro grupo.");
                repo.Eliminar(grupo);
                repo.Guardar();
                return ResultadoOperacion.Ok("El grupo fue eliminado.");
            }
        }
    }
}
