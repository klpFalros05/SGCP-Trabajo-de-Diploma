namespace SGCP.BE
{
    public class EstadoOrdenCompra_BE
    {
        public int Id { get; set; }
        public string Codigo { get; set; }
        public string Nombre { get; set; }

        public bool EsCerrada()
        {
            return Codigo == "CERRADA";
        }

        public override string ToString()
        {
            return Nombre;
        }
    }
}
