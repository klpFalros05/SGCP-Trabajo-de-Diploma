namespace SGCP.BE
{
    // Hoja del Composite: es el permiso mínimo del sistema
    public class Accion_BE : PermisoComponente_BE
    {
        public int Id { get; set; }
        public string Codigo { get; set; }
        public string Descripcion { get; set; }

        public override List<Accion_BE> ObtenerAcciones()
        {
            return new List<Accion_BE> { this };
        }

        public override bool TieneAccion(string codigo)
        {
            return Codigo == codigo;
        }

        public override bool EsCompuesto()
        {
            return false;
        }

        public override string ToString()
        {
            return Codigo + " - " + Nombre;
        }
    }
}
