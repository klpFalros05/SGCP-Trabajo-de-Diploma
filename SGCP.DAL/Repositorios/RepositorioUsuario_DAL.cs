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

        public Usuario ObtenerPorNombreOCorreo(string texto)
        {
            return context.Usuarios
                .Include(u => u.EstadoUsuario)
                .Include(u => u.Grupos).ThenInclude(g => g.Acciones)
                .FirstOrDefault(u => u.NombreUsuario == texto || u.Correo == texto);
        }

        public bool ExisteCorreo(string correo)
        {
            return context.Usuarios.Any(u => u.Correo == correo || u.NombreUsuario == correo);
        }

        public Grupo ObtenerGrupo(string nombre)
        {
            return context.Grupos.FirstOrDefault(g => g.Nombre == nombre);
        }

        public EstadoUsuario ObtenerEstado(string nombre)
        {
            return context.EstadosUsuario.FirstOrDefault(e => e.Nombre == nombre);
        }

        public void Agregar(Usuario usuario)
        {
            context.Usuarios.Add(usuario);
        }

        public void Guardar()
        {
            context.SaveChanges();
        }
    }
}
