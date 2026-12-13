using Microsoft.EntityFrameworkCore;
using SGCP.BE;

namespace SGCP.DAL
{
    public class RepositorioMovimientoStock_DAL
    {
        private SGCPDbContext context;

        public RepositorioMovimientoStock_DAL(SGCPDbContext context)
        {
            this.context = context;
        }

        public List<MovimientoStock_BE> Consultar(Producto_BE producto, string tipo, DateTime desde, DateTime hasta)
        {
            DateTime hastaFin = hasta.Date.AddDays(1);
            IQueryable<MovimientoStock_BE> consulta = context.MovimientosStock
                .Include(m => m.Producto).ThenInclude(p => p.Categoria)
                .Include(m => m.DetalleRecepcion).ThenInclude(d => d.Recepcion)
                .Include(m => m.DetalleVenta).ThenInclude(d => d.Venta)
                .Where(m => m.FechaHora >= desde.Date && m.FechaHora < hastaFin);
            if (producto != null)
                consulta = consulta.Where(m => m.Producto.Id == producto.Id);
            if (tipo == "Ingreso")
                consulta = consulta.Where(m => m.TipoMovimiento == TipoMovimiento.Ingreso);
            if (tipo == "Egreso")
                consulta = consulta.Where(m => m.TipoMovimiento == TipoMovimiento.Egreso);
            return consulta.OrderByDescending(m => m.FechaHora).ToList();
        }

        public void AgregarMovimientos(List<MovimientoStock_BE> movimientos)
        {
            context.MovimientosStock.AddRange(movimientos);
        }
    }
}
