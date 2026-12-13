namespace SGCP.BE
{
    public class Cliente_BE
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Telefono { get; set; }
        public Usuario_BE Usuario { get; set; }

        public void ModificarDatos(string nombre, string apellido, string telefono)
        {
            Nombre = nombre.Trim();
            Apellido = apellido.Trim();
            Telefono = telefono == null ? "" : telefono.Trim();
        }

        // Los compradores que se registran usan el correo como nombre de usuario,
        // en ese caso los dos cambian juntos
        public void CambiarCorreo(string correo)
        {
            if (Usuario.NombreUsuario == Usuario.Correo)
                Usuario.NombreUsuario = correo.Trim();
            Usuario.Correo = correo.Trim();
        }

        public override string ToString()
        {
            return Apellido + ", " + Nombre;
        }
    }
}
