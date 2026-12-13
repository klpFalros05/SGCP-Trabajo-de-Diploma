namespace SGCP.DAL
{
    // Guarda el usuario conectado para enviarlo a SQL Server antes de cada guardado
    public static class ContextoAuditoria_DAL
    {
        public static int? UsuarioId { get; private set; }
        public static string NombreUsuario { get; private set; }

        public static void Establecer(int? usuarioId, string nombreUsuario)
        {
            UsuarioId = usuarioId;
            NombreUsuario = nombreUsuario;
        }

        public static void Limpiar()
        {
            UsuarioId = null;
            NombreUsuario = null;
        }
    }
}
