namespace SGCP.BE
{
    public class Grupo
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public List<Accion> Acciones { get; set; } = new List<Accion>();

        public bool Permite(string codigoAccion)
        {
            return Acciones.Any(a => a.Codigo == codigoAccion);
        }
    }
}
