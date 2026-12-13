namespace SGCP.BE
{
    public class DatosRecepcionDTO
    {
        public string NumeroOrden { get; set; }
        public DateTime FechaRecepcion { get; set; }
        public string NumeroComprobante { get; set; }
        public string Observaciones { get; set; }
        public List<CantidadRecibidaDTO> Cantidades { get; set; } = new List<CantidadRecibidaDTO>();
    }

    public class CantidadRecibidaDTO
    {
        public ItemOrdenCompra_BE Item { get; set; }
        public int Cantidad { get; set; }
    }
}
