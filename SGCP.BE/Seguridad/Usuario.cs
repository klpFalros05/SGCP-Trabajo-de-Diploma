namespace SGCP.BE
{
    public class Usuario
    {
        public int Id { get; set; }
        public string NombreUsuario { get; set; }
        public string Correo { get; set; }
        public string PasswordHash { get; set; }
        public EstadoUsuario EstadoUsuario { get; set; }
        public List<Grupo> Grupos { get; set; } = new List<Grupo>();

        public bool EstaActivo()
        {
            return EstadoUsuario != null && EstadoUsuario.Nombre == "Activo";
        }

        public bool PerteneceAGrupo(string nombreGrupo)
        {
            return Grupos.Any(g => g.Nombre == nombreGrupo);
        }
    }
}
