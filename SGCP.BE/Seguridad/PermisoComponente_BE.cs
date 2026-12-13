namespace SGCP.BE
{
    // Patrón Composite: componente común a las acciones (hojas) y a los grupos (compuestos)
    public abstract class PermisoComponente_BE
    {
        public string Nombre { get; set; }

        public string ObtenerNombre()
        {
            return Nombre;
        }

        public abstract List<Accion_BE> ObtenerAcciones();

        public abstract bool TieneAccion(string codigo);

        public abstract bool EsCompuesto();
    }
}
