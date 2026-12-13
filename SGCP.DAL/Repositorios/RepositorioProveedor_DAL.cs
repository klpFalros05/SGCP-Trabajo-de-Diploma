using SGCP.BE;

namespace SGCP.DAL
{
    public class RepositorioProveedor_DAL
    {
        private SGCPDbContext context;

        public RepositorioProveedor_DAL(SGCPDbContext context)
        {
            this.context = context;
        }

        public List<Proveedor_BE> Listar(string texto, bool soloActivos)
        {
            IQueryable<Proveedor_BE> consulta = context.Proveedores.AsQueryable();
            if (!string.IsNullOrWhiteSpace(texto))
                consulta = consulta.Where(p => p.RazonSocial.Contains(texto) || p.Cuit.Contains(texto) || p.Codigo.Contains(texto));
            if (soloActivos)
                consulta = consulta.Where(p => p.Activo);
            return consulta.OrderBy(p => p.RazonSocial).ToList();
        }

        public Proveedor_BE ObtenerPorId(int id)
        {
            return context.Proveedores.FirstOrDefault(p => p.Id == id);
        }

        public bool ExisteCuit(string cuit, int idExcluir)
        {
            return context.Proveedores.Any(p => p.Cuit == cuit && p.Id != idExcluir);
        }

        public string GenerarCodigo()
        {
            int cantidad = context.Proveedores.Count() + 1;
            return "PRV-" + cantidad.ToString("000");
        }

        public void Agregar(Proveedor_BE proveedor)
        {
            context.Proveedores.Add(proveedor);
        }

        public void Guardar()
        {
            context.SaveChanges();
        }
    }
}
