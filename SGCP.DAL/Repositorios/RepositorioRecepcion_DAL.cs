using Microsoft.EntityFrameworkCore;
using SGCP.BE;

namespace SGCP.DAL
{
    public class RepositorioRecepcion_DAL
    {
        private SGCPDbContext context;

        public RepositorioRecepcion_DAL(SGCPDbContext context)
        {
            this.context = context;
        }

        // Guarda recepción, orden, stock y movimientos en un solo SaveChanges (una única transacción)
        public ResultadoGuardado GuardarRecepcion(RecepcionMercaderia_BE recepcion, OrdenCompra_BE orden, List<MovimientoStock_BE> movimientos)
        {
            context.Recepciones.Add(recepcion);
            context.Entry(orden).Property(o => o.Total).IsModified = true;
            context.MovimientosStock.AddRange(movimientos);
            try
            {
                context.SaveChanges();
                return ResultadoGuardado.Correcto;
            }
            catch (DbUpdateConcurrencyException)
            {
                return ResultadoGuardado.DatosDesactualizados;
            }
            catch (DbUpdateException)
            {
                return ResultadoGuardado.Error;
            }
        }

        public List<RecepcionMercaderia_BE> ListarPorOrden(OrdenCompra_BE orden)
        {
            return context.Recepciones
                .Include(r => r.Detalles).ThenInclude(d => d.ItemOrdenCompra).ThenInclude(i => i.Producto)
                .Where(r => r.OrdenCompra.Id == orden.Id)
                .OrderBy(r => r.FechaRecepcion)
                .ToList();
        }
    }
}
