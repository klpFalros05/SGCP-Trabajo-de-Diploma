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

        public Cliente ObtenerPorUsuario(int idUsuario)
        {
            return context.Clientes.Include(c => c.Usuario).FirstOrDefault(c => c.Usuario.Id == idUsuario);
        }

        public List<Cliente> Listar()
        {
            return context.Clientes.OrderBy(c => c.Apellido).ToList();
        }

        public Carrito ObtenerCarrito(Cliente cliente)
        {
            Carrito carrito = context.Carritos
                .Include(c => c.Items).ThenInclude(i => i.Producto).ThenInclude(p => p.Stock)
                .Include(c => c.Items).ThenInclude(i => i.Producto).ThenInclude(p => p.EstadoProducto)
                .Include(c => c.Items).ThenInclude(i => i.Producto).ThenInclude(p => p.Categoria)
                .FirstOrDefault(c => c.Cliente.Id == cliente.Id);

            if (carrito == null)
            {
                carrito = new Carrito { Cliente = cliente, FechaCreacion = DateTime.Now, Total = 0 };
                context.Carritos.Add(carrito);
            }
            return carrito;
        }

        public CuentaCorriente ObtenerCuenta(Cliente cliente)
        {
            CuentaCorriente cuenta = context.CuentasCorrientes
                .Include(c => c.Movimientos).ThenInclude(m => m.Venta)
                .Include(c => c.Movimientos).ThenInclude(m => m.Pago).ThenInclude(p => p.MedioPago)
                .Include(c => c.Movimientos).ThenInclude(m => m.Pago).ThenInclude(p => p.Venta)
                .FirstOrDefault(c => c.Cliente.Id == cliente.Id);

            if (cuenta == null)
            {
                cuenta = new CuentaCorriente { Cliente = cliente, SaldoActual = 0 };
                context.CuentasCorrientes.Add(cuenta);
            }
            return cuenta;
        }

        public void Agregar(Cliente cliente, CuentaCorriente cuenta, Carrito carrito)
        {
            context.Clientes.Add(cliente);
            context.CuentasCorrientes.Add(cuenta);
            context.Carritos.Add(carrito);
        }

        public void QuitarItemCarrito(Carrito carrito, ItemCarrito item)
        {
            carrito.Items.Remove(item);
            context.ItemsCarrito.Remove(item);
            carrito.CalcularTotal();
        }

        public void VaciarCarrito(Carrito carrito)
        {
            foreach (ItemCarrito item in carrito.Items.ToList())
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
