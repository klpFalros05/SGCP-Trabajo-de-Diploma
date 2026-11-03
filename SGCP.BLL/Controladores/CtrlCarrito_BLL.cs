using SGCP.BE;
using SGCP.DAL;

namespace SGCP.BLL
{
    public class CtrlCarrito_BLL
    {
        private MovimientoStockFactory_BLL fabricaMovimientos = new MovimientoStockFactory_BLL();

        private Cliente ClienteActual()
        {
            return SesionActual_BLL.ObtenerInstancia().ObtenerCliente();
        }

        public Carrito ObtenerCarrito()
        {
            using (SGCPDbContext context = new SGCPDbContext())
            {
                RepositorioCliente_DAL repo = new RepositorioCliente_DAL(context);
                Carrito carrito = repo.ObtenerCarrito(repo.ObtenerPorUsuario(ClienteActual().Usuario.Id));
                repo.Guardar();
                return carrito;
            }
        }

        public ResultadoOperacion AgregarProducto(int idProducto, int cantidad)
        {
            if (!SesionActual_BLL.ObtenerInstancia().TienePermiso("CAR_GESTIONAR"))
                return ResultadoOperacion.Error("Debe iniciar sesión como comprador.");
            if (cantidad <= 0)
                return ResultadoOperacion.Error("La cantidad debe ser mayor a cero.");

            using (SGCPDbContext context = new SGCPDbContext())
            {
                RepositorioCliente_DAL repoClientes = new RepositorioCliente_DAL(context);
                Producto producto = new RepositorioProducto_DAL(context).ObtenerPorId(idProducto);
                if (producto == null || !producto.EstaActivo())
                    return ResultadoOperacion.Error("El producto no está disponible.");

                Carrito carrito = repoClientes.ObtenerCarrito(repoClientes.ObtenerPorUsuario(ClienteActual().Usuario.Id));
                ItemCarrito existente = carrito.Items.FirstOrDefault(i => i.Producto.Id == idProducto);
                int cantidadTotal = cantidad + (existente != null ? existente.Cantidad : 0);
                if (cantidadTotal > producto.Stock.CantidadDisponible)
                    return ResultadoOperacion.Error("No hay stock suficiente. Disponible: " + producto.Stock.CantidadDisponible + " unidades.");

                carrito.AgregarProducto(producto, cantidad);
                repoClientes.Guardar();
                return ResultadoOperacion.Ok("El producto fue agregado al carrito.");
            }
        }

        public ResultadoOperacion ModificarCantidad(int idItem, int cantidad)
        {
            if (cantidad <= 0)
                return ResultadoOperacion.Error("La cantidad debe ser mayor a cero.");
            using (SGCPDbContext context = new SGCPDbContext())
            {
                RepositorioCliente_DAL repo = new RepositorioCliente_DAL(context);
                Carrito carrito = repo.ObtenerCarrito(repo.ObtenerPorUsuario(ClienteActual().Usuario.Id));
                ItemCarrito item = carrito.Items.FirstOrDefault(i => i.Id == idItem);
                if (item == null)
                    return ResultadoOperacion.Error("El producto no está en el carrito.");
                if (cantidad > item.Producto.Stock.CantidadDisponible)
                    return ResultadoOperacion.Error("No hay stock suficiente. Disponible: " + item.Producto.Stock.CantidadDisponible + " unidades.");
                carrito.ModificarCantidad(item, cantidad);
                repo.Guardar();
                return ResultadoOperacion.Ok("Cantidad actualizada.");
            }
        }

        public ResultadoOperacion QuitarItem(int idItem)
        {
            using (SGCPDbContext context = new SGCPDbContext())
            {
                RepositorioCliente_DAL repo = new RepositorioCliente_DAL(context);
                Carrito carrito = repo.ObtenerCarrito(repo.ObtenerPorUsuario(ClienteActual().Usuario.Id));
                ItemCarrito item = carrito.Items.FirstOrDefault(i => i.Id == idItem);
                if (item == null)
                    return ResultadoOperacion.Error("El producto no está en el carrito.");
                repo.QuitarItemCarrito(carrito, item);
                repo.Guardar();
                return ResultadoOperacion.Ok("Producto quitado del carrito.");
            }
        }

        public ResultadoOperacion Vaciar()
        {
            using (SGCPDbContext context = new SGCPDbContext())
            {
                RepositorioCliente_DAL repo = new RepositorioCliente_DAL(context);
                Carrito carrito = repo.ObtenerCarrito(repo.ObtenerPorUsuario(ClienteActual().Usuario.Id));
                repo.VaciarCarrito(carrito);
                repo.Guardar();
                return ResultadoOperacion.Ok("El carrito fue vaciado.");
            }
        }

        public ResultadoOperacion ConfirmarCompra()
        {
            if (!SesionActual_BLL.ObtenerInstancia().TienePermiso("CAR_GESTIONAR"))
                return ResultadoOperacion.Error("Debe iniciar sesión como comprador.");

            using (SGCPDbContext context = new SGCPDbContext())
            {
                RepositorioCliente_DAL repoClientes = new RepositorioCliente_DAL(context);
                RepositorioVenta_DAL repoVentas = new RepositorioVenta_DAL(context);
                Cliente cliente = repoClientes.ObtenerPorUsuario(ClienteActual().Usuario.Id);
                Carrito carrito = repoClientes.ObtenerCarrito(cliente);

                if (carrito.Items.Count == 0)
                    return ResultadoOperacion.Error("El carrito está vacío.");
                List<string> errores = new List<string>();
                foreach (ItemCarrito item in carrito.Items)
                {
                    if (!item.Producto.EstaActivo())
                        errores.Add(item.Producto.Nombre + " ya no está disponible.");
                    else if (item.Cantidad > item.Producto.Stock.CantidadDisponible)
                        errores.Add(item.Producto.Nombre + ": stock insuficiente (disponible " + item.Producto.Stock.CantidadDisponible + ").");
                }
                if (errores.Count > 0)
                    return ResultadoOperacion.Error(errores);

                Venta venta = new Venta
                {
                    NumeroVenta = repoVentas.GenerarNumero(),
                    Fecha = DateTime.Now,
                    Cliente = cliente,
                    MetodoPago = "Sin definir",
                    EstadoVenta = repoVentas.ObtenerEstadoVenta("CONFIRMADA"),
                    EstadoPago = repoVentas.ObtenerEstadoPago("PENDIENTE")
                };

                List<MovimientoStock> movimientos = new List<MovimientoStock>();
                foreach (ItemCarrito item in carrito.Items)
                {
                    DetalleVenta detalle = new DetalleVenta
                    {
                        Producto = item.Producto,
                        Cantidad = item.Cantidad,
                        PrecioVentaUnitario = item.Producto.PrecioVentaActual,
                        CostoUnitario = item.Producto.PrecioCostoActual
                    };
                    detalle.CalcularSubtotal();
                    venta.AgregarDetalle(detalle);
                    int stockResultante = item.Producto.Stock.DisminuirCantidad(item.Cantidad);
                    movimientos.Add(fabricaMovimientos.CrearEgreso(detalle, stockResultante));
                }
                venta.CalcularTotal();
                venta.RecalcularSaldoPendiente();

                CuentaCorriente cuenta = repoClientes.ObtenerCuenta(cliente);
                cuenta.RegistrarDebito(venta);

                repoVentas.Agregar(venta);
                new RepositorioMovimientoStock_DAL(context).AgregarMovimientos(movimientos);
                repoClientes.VaciarCarrito(carrito);
                repoVentas.Guardar();
                return ResultadoOperacion.Ok("Compra " + venta.NumeroVenta + " confirmada por " + venta.Total.ToString("C2") + ".", venta);
            }
        }
    }
}
