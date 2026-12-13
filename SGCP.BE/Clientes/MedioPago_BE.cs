namespace SGCP.BE
{
    public class MedioPago_BE
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public bool Activo { get; set; }

        public bool EstaHabilitado()
        {
            return Activo;
        }

        public override string ToString()
        {
            return Nombre;
        }
    }
}
