using Microsoft.EntityFrameworkCore;
using SGCP.BE;

namespace SGCP.DAL
{
    public class RepositorioGrupo_DAL
    {
        private SGCPDbContext context;

        public RepositorioGrupo_DAL(SGCPDbContext context)
        {
            this.context = context;
        }

        public List<Grupo_BE> Listar()
        {
            return context.Grupos.Include(g => g.Acciones).Include(g => g.Subgrupos).OrderBy(g => g.Nombre).ToList();
        }

        public Grupo_BE ObtenerPorId(int id)
        {
            return Listar().FirstOrDefault(g => g.Id == id);
        }

        public List<Accion_BE> ListarAcciones()
        {
            return context.Acciones.OrderBy(a => a.Codigo).ToList();
        }

        public List<Accion_BE> ObtenerAcciones(List<int> ids)
        {
            return context.Acciones.Where(a => ids.Contains(a.Id)).ToList();
        }

        public bool ExisteNombre(string nombre, int idExcluir)
        {
            return context.Grupos.Any(g => g.Nombre == nombre && g.Id != idExcluir);
        }

        public bool TieneUsuarios(int idGrupo)
        {
            return context.Usuarios.Any(u => u.Grupos.Any(g => g.Id == idGrupo));
        }

        public bool EsSubgrupoDeOtro(int idGrupo)
        {
            return context.Grupos.Any(g => g.Subgrupos.Any(s => s.Id == idGrupo));
        }

        public void Agregar(Grupo_BE grupo)
        {
            context.Grupos.Add(grupo);
        }

        public void Eliminar(Grupo_BE grupo)
        {
            grupo.Acciones.Clear();
            grupo.Subgrupos.Clear();
            context.Grupos.Remove(grupo);
        }

        public void Guardar()
        {
            context.SaveChanges();
        }
    }
}
