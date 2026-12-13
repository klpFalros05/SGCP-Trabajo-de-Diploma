using Microsoft.EntityFrameworkCore;
using SGCP.BE;

namespace SGCP.DAL
{
    public class RepositorioCliente_DAL
    {
        private SGCPDbContext context;

        public RepositorioCliente_DAL(SGCPDbContext context)
        {
            this.context = context;
        }

        public Cliente_BE ObtenerPorUsuario(int idUsuario)
        {
            return context.Clientes.Include(c => c.Usuario).FirstOrDefault(c => c.Usuario.Id == idUsuario);
        }

        public Cliente_BE ObtenerPorId(int id)
        {
            return context.Clientes.Include(c => c.Usuario).ThenInclude(u => u.EstadoUsuario).FirstOrDefault(c => c.Id == id);
        }

        public List<Cliente_BE> Listar(string texto)
        {
            IQueryable<Cliente_BE> consulta = context.Clientes.Include(c => c.Usuario).ThenInclude(u => u.EstadoUsuario);
            if (!string.IsNullOrWhiteSpace(texto))
                consulta = consulta.Where(c => c.Nombre.Contains(texto) || c.Apellido.Contains(texto) || c.Usuario.Correo.Contains(texto));
            return consulta.OrderBy(c => c.Apellido).ThenBy(c => c.Nombre).ToList();
        }

        public Carrito_BE ObtenerCarrito(Cliente_BE cliente)
        {
            Carrito_BE carrito = context.Carritos
                .Include(c => c.Items).ThenInclude(i => i.Producto).ThenInclude(p => p.Stock)
                .Include(c => c.Items).ThenInclude(i => i.Producto).ThenInclude(p => p.EstadoProducto)
                .Include(c => c.Items).ThenInclude(i => i.Producto).ThenInclude(p => p.Categoria)
                .FirstOrDefault(c => c.Cliente.Id == cliente.Id);

            if (carrito == null)
            {
                carrito = new Carrito_BE { Cliente = cliente, FechaCreacion = DateTime.Now, Total = 0 };
                context.Carritos.Add(carrito);
            }
            return carrito;
        }

        public CuentaCorriente_BE ObtenerCuenta(Cliente_BE cliente)
        {
            CuentaCorriente_BE cuenta = context.CuentasCorrientes
                .Include(c => c.Movimientos).ThenInclude(m => m.Venta)
                .Include(c => c.Movimientos).ThenInclude(m => m.Pago).ThenInclude(p => p.MedioPago)
                .Include(c => c.Movimientos).ThenInclude(m => m.Pago).ThenInclude(p => p.Venta)
                .FirstOrDefault(c => c.Cliente.Id == cliente.Id);

            if (cuenta == null)
            {
                cuenta = new CuentaCorriente_BE { Cliente = cliente, SaldoActual = 0 };
                context.CuentasCorrientes.Add(cuenta);
            }
            return cuenta;
        }

        public void Agregar(Cliente_BE cliente, CuentaCorriente_BE cuenta, Carrito_BE carrito)
        {
            context.Clientes.Add(cliente);
            context.CuentasCorrientes.Add(cuenta);
            context.Carritos.Add(carrito);
        }

        public void QuitarItemCarrito(Carrito_BE carrito, ItemCarrito_BE item)
        {
            carrito.Items.Remove(item);
            context.ItemsCarrito.Remove(item);
            carrito.CalcularTotal();
        }

        public void VaciarCarrito(Carrito_BE carrito)
        {
            foreach (ItemCarrito_BE item in carrito.Items.ToList())
                context.ItemsCarrito.Remove(item);
            carrito.Items.Clear();
            carrito.Total = 0;
        }

        public void Guardar()
        {
            context.SaveChanges();
        }
    }
}
