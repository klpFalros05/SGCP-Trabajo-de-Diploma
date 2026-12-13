namespace SGCP.BE
{
    public class Usuario_BE
    {
        public const int MaximoIntentos = 3;

        public int Id { get; set; }
        public string NombreUsuario { get; set; }
        public string Correo { get; set; }
        public string PasswordHash { get; set; }
        public int IntentosFallidos { get; set; }
        public bool DebeCambiarClave { get; set; }
        public DateTime FechaAlta { get; set; }
        public EstadoUsuario_BE EstadoUsuario { get; set; }
        public List<Grupo_BE> Grupos { get; set; } = new List<Grupo_BE>();

        public bool EstaActivo()
        {
            return EstadoUsuario != null && EstadoUsuario.Nombre == "Activo";
        }

        // Reemplaza el hash sin cambiar el resto de los datos (migración de SHA-256 a BCrypt)
        public void ActualizarHash(string hash)
        {
            PasswordHash = hash;
        }

        // Devuelve true si con este intento el usuario debe quedar bloqueado
        public bool RegistrarIntentoFallido()
        {
            IntentosFallidos++;
            return IntentosFallidos >= MaximoIntentos;
        }

        public void ReiniciarIntentos()
        {
            IntentosFallidos = 0;
        }

        public void EstablecerClaveTemporal(string hash)
        {
            PasswordHash = hash;
            DebeCambiarClave = true;
            IntentosFallidos = 0;
        }

        public void CambiarClave(string hash)
        {
            PasswordHash = hash;
            DebeCambiarClave = false;
        }

        public bool PerteneceAGrupo(string nombreGrupo)
        {
            return Grupos.Any(g => g.Nombre == nombreGrupo);
        }

        // Une las acciones de todos los grupos del usuario (incluye los subgrupos)
        public List<Accion_BE> ObtenerAcciones()
        {
            List<Accion_BE> acciones = new List<Accion_BE>();
            foreach (Grupo_BE grupo in Grupos)
            {
                foreach (Accion_BE accion in grupo.ObtenerAcciones())
                {
                    if (!acciones.Any(a => a.Codigo == accion.Codigo))
                        acciones.Add(accion);
                }
            }
            return acciones;
        }

        public bool TienePermiso(string codigo)
        {
            return Grupos.Any(g => g.TieneAccion(codigo));
        }

        public override string ToString()
        {
            return NombreUsuario;
        }
    }
}
