namespace SGCP.BE
{
    public class AuditoriaPago_BE
    {
        public int Id { get; set; }
        public int IdPago { get; set; }
        public string NumeroVenta { get; set; }
        public string Operacion { get; set; }
        public DateTime FechaHora { get; set; }
        public string NombreUsuario { get; set; }
        public string Equipo { get; set; }
        public string MedioPagoAnterior { get; set; }
        public string MedioPagoNuevo { get; set; }
        public DateTime? FechaAnterior { get; set; }
        public DateTime? FechaNueva { get; set; }
        public decimal? ImporteAnterior { get; set; }
        public decimal? ImporteNuevo { get; set; }

        public List<string> ObtenerCambios()
        {
            List<string> cambios = new List<string>();
            if (Operacion == "ALTA")
            {
                cambios.Add("Pago de " + Moneda(ImporteNuevo) + " con " + MedioPagoNuevo);
                return cambios;
            }
            if (Operacion == "BAJA")
            {
                cambios.Add("Baja del pago de " + Moneda(ImporteAnterior));
                return cambios;
            }
            if (MedioPagoAnterior != MedioPagoNuevo)
                cambios.Add("Medio de pago: " + MedioPagoAnterior + " → " + MedioPagoNuevo);
            if (FechaAnterior != FechaNueva)
                cambios.Add("Fecha: " + Fecha(FechaAnterior) + " → " + Fecha(FechaNueva));
            if (ImporteAnterior != ImporteNuevo)
                cambios.Add("Importe: " + Moneda(ImporteAnterior) + " → " + Moneda(ImporteNuevo));
            return cambios;
        }

        private string Moneda(decimal? valor)
        {
            return valor.HasValue ? valor.Value.ToString("C2") : "";
        }

        private string Fecha(DateTime? valor)
        {
            return valor.HasValue ? valor.Value.ToString("dd/MM/yyyy HH:mm") : "";
        }
    }
}
