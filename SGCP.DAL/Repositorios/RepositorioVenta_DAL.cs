using Microsoft.EntityFrameworkCore;
using SGCP.BE;

namespace SGCP.DAL
{
    public class RepositorioVenta_DAL
    {
        private SGCPDbContext context;

        public RepositorioVenta_DAL(SGCPDbContext context)
        {
            this.context = context;
        }

        private IQueryable<Venta_BE> ConsultaBase()
        {
            return context.Ventas
                .Include(v => v.Cliente)
                .Include(v => v.EstadoVenta)
                .Include(v => v.EstadoPago)
                .Include(v => v.Detalles).ThenInclude(d => d.Producto).ThenInclude(p => p.Categoria)
                .Include(v => v.Pagos).ThenInclude(p => p.MedioPago);
        }

        public List<Venta_BE> Consultar(DateTime desde, DateTime hasta, EstadoVenta_BE estado)
        {
            DateTime hastaFin = hasta.Date.AddDays(1);
            IQueryable<Venta_BE> consulta = ConsultaBase().Where(v => v.Fecha >= desde.Date && v.Fecha < hastaFin);
            if (estado != null)
                consulta = consulta.Where(v => v.EstadoVenta.Id == estado.Id);
            return consulta.OrderByDescending(v => v.Fecha).ToList();
        }

        public List<Venta_BE> ListarPorCliente(Cliente_BE cliente, DateTime desde, DateTime hasta, EstadoPago_BE estado)
        {
            DateTime hastaFin = hasta.Date.AddDays(1);
            IQueryable<Venta_BE> consulta = ConsultaBase().Where(v => v.Cliente.Id == cliente.Id && v.Fecha >= desde.Date && v.Fecha < hastaFin);
            if (estado != null)
                consulta = consulta.Where(v => v.EstadoPago.Id == estado.Id);
            return consulta.OrderByDescending(v => v.Fecha).ToList();
        }

        public List<Venta_BE> ListarTodas()
        {
            return ConsultaBase().ToList();
        }

        public Venta_BE ObtenerPorNumero(string numero)
        {
            return ConsultaBase().FirstOrDefault(v => v.NumeroVenta == numero);
        }

        public string GenerarNumero()
        {
            int cantidad = context.Ventas.Count() + 1;
            return "V-" + cantidad.ToString("00000");
        }

        public List<EstadoVenta_BE> ListarEstadosVenta()
        {
            return context.EstadosVenta.ToList();
        }

        public List<EstadoPago_BE> ListarEstadosPago()
        {
            return context.EstadosPago.ToList();
        }

        public EstadoVenta_BE ObtenerEstadoVenta(string codigo)
        {
            return context.EstadosVenta.FirstOrDefault(e => e.Codigo == codigo);
        }

        public EstadoPago_BE ObtenerEstadoPago(string codigo)
        {
            return context.EstadosPago.FirstOrDefault(e => e.Codigo == codigo);
        }

        public void Agregar(Venta_BE venta)
        {
            context.Ventas.Add(venta);
        }

        public ResultadoGuardado Guardar()
        {
            return context.GuardarControlado();
        }
    }
}
