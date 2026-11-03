namespace SGCP.BE
{
    public class Cliente
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Telefono { get; set; }
        public Usuario Usuario { get; set; }

        public override string ToString()
        {
            return Apellido + ", " + Nombre;
        }
    }
}
