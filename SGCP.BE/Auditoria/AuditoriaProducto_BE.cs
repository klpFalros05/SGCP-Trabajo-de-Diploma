namespace SGCP.BE
{
    public class AuditoriaProducto_BE
    {
        public int Id { get; set; }
        public int IdProducto { get; set; }
        public string Codigo { get; set; }
        public string Operacion { get; set; }
        public DateTime FechaHora { get; set; }
        public string NombreUsuario { get; set; }
        public string Equipo { get; set; }
        public string NombreAnterior { get; set; }
        public string NombreNuevo { get; set; }
        public string DescripcionAnterior { get; set; }
        public string DescripcionNueva { get; set; }
        public string CategoriaAnterior { get; set; }
        public string CategoriaNueva { get; set; }
        public string EstadoAnterior { get; set; }
        public string EstadoNuevo { get; set; }
        public decimal? CostoAnterior { get; set; }
        public decimal? CostoNuevo { get; set; }
        public decimal? PrecioVentaAnterior { get; set; }
        public decimal? PrecioVentaNuevo { get; set; }

        // Arma una descripción de los datos que cambiaron en la operación
        public List<string> ObtenerCambios()
        {
            List<string> cambios = new List<string>();
            if (Operacion == "ALTA")
            {
                cambios.Add("Alta: " + NombreNuevo + ", categoría " + CategoriaNueva + ", costo " + Moneda(CostoNuevo) + ", venta " + Moneda(PrecioVentaNuevo) + ", estado " + EstadoNuevo);
                return cambios;
            }
            if (Operacion == "BAJA")
            {
                cambios.Add("Baja de " + NombreAnterior);
                return cambios;
            }
            Comparar(cambios, "Nombre", NombreAnterior, NombreNuevo);
            Comparar(cambios, "Descripción", DescripcionAnterior, DescripcionNueva);
            Comparar(cambios, "Categoría", CategoriaAnterior, CategoriaNueva);
            Comparar(cambios, "Estado", EstadoAnterior, EstadoNuevo);
            Comparar(cambios, "Costo", Moneda(CostoAnterior), Moneda(CostoNuevo));
            Comparar(cambios, "Precio de venta", Moneda(PrecioVentaAnterior), Moneda(PrecioVentaNuevo));
            return cambios;
        }

        private void Comparar(List<string> cambios, string dato, string anterior, string nuevo)
        {
            if ((anterior ?? "") != (nuevo ?? ""))
                cambios.Add(dato + ": " + anterior + " → " + nuevo);
        }

        private string Moneda(decimal? valor)
        {
            return valor.HasValue ? valor.Value.ToString("C2") : "";
        }
    }
}
