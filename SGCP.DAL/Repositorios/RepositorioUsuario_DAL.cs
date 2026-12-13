using Microsoft.EntityFrameworkCore;
using SGCP.BE;

namespace SGCP.DAL
{
    public class RepositorioUsuario_DAL
    {
        private SGCPDbContext context;

        public RepositorioUsuario_DAL(SGCPDbContext context)
        {
            this.context = context;
        }

        // Carga todos los grupos para que EF complete los subgrupos en cualquier nivel
        private void CargarGrupos()
        {
            context.Grupos.Include(g => g.Acciones).Include(g => g.Subgrupos).Load();
        }

        public Usuario_BE ObtenerPorNombreOCorreo(string texto)
        {
            CargarGrupos();
            return context.Usuarios
                .Include(u => u.EstadoUsuario)
                .Include(u => u.Grupos)
                .FirstOrDefault(u => u.NombreUsuario == texto || u.Correo == texto);
        }

        public Usuario_BE ObtenerPorId(int id)
        {
            CargarGrupos();
            return context.Usuarios
                .Include(u => u.EstadoUsuario)
                .Include(u => u.Grupos)
                .FirstOrDefault(u => u.Id == id);
        }

        public List<Usuario_BE> Listar(string texto)
        {
            IQueryable<Usuario_BE> consulta = context.Usuarios.Include(u => u.EstadoUsuario).Include(u => u.Grupos).AsQueryable();
            if (!string.IsNullOrWhiteSpace(texto))
                consulta = consulta.Where(u => u.NombreUsuario.Contains(texto) || u.Correo.Contains(texto));
            return consulta.OrderBy(u => u.NombreUsuario).ToList();
        }

        public bool ExisteCorreo(string correo)
        {
            return context.Usuarios.Any(u => u.Correo == correo || u.NombreUsuario == correo);
        }

        public bool ExisteNombreOCorreo(string nombreUsuario, string correo, int idExcluir)
        {
            return context.Usuarios.Any(u => u.Id != idExcluir && (u.NombreUsuario == nombreUsuario || u.Correo == correo || u.NombreUsuario == correo || u.Correo == nombreUsuario));
        }

        // Cantidad de usuarios activos del grupo, sin contar al usuario indicado
        public int ContarActivosEnGrupo(string nombreGrupo, int idExcluir)
        {
            return context.Usuarios.Count(u => u.Id != idExcluir && u.EstadoUsuario.Nombre == "Activo" && u.Grupos.Any(g => g.Nombre == nombreGrupo));
        }

        public Grupo_BE ObtenerGrupo(string nombre)
        {
            return context.Grupos.FirstOrDefault(g => g.Nombre == nombre);
        }

        public List<Grupo_BE> ObtenerGrupos(List<int> ids)
        {
            return context.Grupos.Where(g => ids.Contains(g.Id)).ToList();
        }

        public EstadoUsuario_BE ObtenerEstado(string nombre)
        {
            return context.EstadosUsuario.FirstOrDefault(e => e.Nombre == nombre);
        }

        public List<EstadoUsuario_BE> ListarEstados()
        {
            return context.EstadosUsuario.OrderBy(e => e.Id).ToList();
        }

        public void Agregar(Usuario_BE usuario)
        {
            context.Usuarios.Add(usuario);
        }

        public void Guardar()
        {
            context.SaveChanges();
        }
    }
}
