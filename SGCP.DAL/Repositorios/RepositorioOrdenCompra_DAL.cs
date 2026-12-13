using Microsoft.EntityFrameworkCore;
using SGCP.BE;

namespace SGCP.DAL
{
    public class RepositorioOrdenCompra_DAL
    {
        private SGCPDbContext context;

        public RepositorioOrdenCompra_DAL(SGCPDbContext context)
        {
            this.context = context;
        }

        private IQueryable<OrdenCompra_BE> ConsultaBase()
        {
            return context.OrdenesCompra
                .Include(o => o.Proveedor)
                .Include(o => o.EstadoOrdenCompra)
                .Include(o => o.Items).ThenInclude(i => i.Producto).ThenInclude(p => p.Stock);
        }

        public List<OrdenCompra_BE> ListarOrdenesAbiertas()
        {
            return ConsultaBase().Where(o => o.EstadoOrdenCompra.Codigo != "CERRADA").OrderBy(o => o.NumeroOrden).ToList();
        }

        public OrdenCompra_BE ObtenerOrdenConItems(string numeroOrden)
        {
            return ConsultaBase().FirstOrDefault(o => o.NumeroOrden == numeroOrden);
        }

        public List<OrdenCompra_BE> Consultar(Proveedor_BE proveedor, EstadoOrdenCompra_BE estado, DateTime desde, DateTime hasta)
        {
            DateTime hastaFin = hasta.Date.AddDays(1);
            IQueryable<OrdenCompra_BE> consulta = ConsultaBase().Where(o => o.FechaEmision >= desde.Date && o.FechaEmision < hastaFin);
            if (proveedor != null)
                consulta = consulta.Where(o => o.Proveedor.Id == proveedor.Id);
            if (estado != null)
                consulta = consulta.Where(o => o.EstadoOrdenCompra.Id == estado.Id);
            return consulta.OrderByDescending(o => o.FechaEmision).ToList();
        }

        public EstadoOrdenCompra_BE ObtenerEstado(string codigo)
        {
            return context.EstadosOrdenCompra.FirstOrDefault(e => e.Codigo == codigo);
        }

        public List<EstadoOrdenCompra_BE> ListarEstados()
        {
            return context.EstadosOrdenCompra.ToList();
        }

        public string GenerarNumero()
        {
            int cantidad = context.OrdenesCompra.Count() + 1;
            return "OC-" + cantidad.ToString("000000");
        }

        public void Agregar(OrdenCompra_BE orden)
        {
            context.OrdenesCompra.Add(orden);
        }

        public void Guardar()
        {
            context.SaveChanges();
        }
    }
}
