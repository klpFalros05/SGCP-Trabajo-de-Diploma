namespace SGCP.BE
{
    public class Proveedor_BE
    {
        public int Id { get; set; }
        public string Codigo { get; set; }
        public string RazonSocial { get; set; }
        public string Cuit { get; set; }
        public string Telefono { get; set; }
        public string CorreoElectronico { get; set; }
        public string Direccion { get; set; }
        public string Ciudad { get; set; }
        public string Provincia { get; set; }
        public string NombreContacto { get; set; }
        public string Observaciones { get; set; }
        public bool Activo { get; set; }

        public bool EstaActivo()
        {
            return Activo;
        }

        public void Desactivar()
        {
            Activo = false;
        }

        public override string ToString()
        {
            return RazonSocial;
        }
    }
}
