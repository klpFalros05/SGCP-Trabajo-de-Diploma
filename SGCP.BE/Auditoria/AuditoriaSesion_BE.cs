namespace SGCP.BE
{
    public class AuditoriaSesion_BE
    {
        public int Id { get; set; }
        public Usuario_BE Usuario { get; set; }
        public string NombreUsuario { get; set; }
        public string Tipo { get; set; }
        public DateTime FechaHora { get; set; }
        public string Equipo { get; set; }

        public AuditoriaSesion_BE()
        {
        }

        public AuditoriaSesion_BE(Usuario_BE usuario, string nombreUsuario, string tipo)
        {
            Usuario = usuario;
            NombreUsuario = nombreUsuario;
            Tipo = tipo;
            FechaHora = DateTime.Now;
            Equipo = Environment.MachineName;
        }

        public bool EsExitoso()
        {
            return Tipo == "LOGIN";
        }
    }
}
