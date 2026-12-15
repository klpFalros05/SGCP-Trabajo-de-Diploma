using SGCP.BE;
using SGCP.DAL;

namespace SGCP.BLL
{
    public class CtrlCarrito_BLL
    {
        private MovimientoStockFactory_BLL fabricaMovimientos = new MovimientoStockFactory_BLL();

        public const string RequiereLogin = "REQUIERE_LOGIN";

        // Carrito del visitante: vive en memoria hasta que inicia sesión o cierra el programa
        private static Carrito_BE carritoVisitante = new Carrito_BE { FechaCreacion = DateTime.Now };

        private Cliente_BE ClienteActual()
        {
            return SesionActual_BLL.ObtenerInstancia().ObtenerCliente();
        }

        public bool EsVisitante()
        {
            return ClienteActual() == null;
        }

        // El visitante puede usar el carrito; un usuario con sesión necesita la acción de cada operación
        private bool PuedeUsarCarrito(string accion)
        {
            return EsVisitante() || SesionActual_BLL.ObtenerInstancia().TienePermiso(accion);
        }

        public Carrito_BE ObtenerCarrito()
        {
            if (EsVisitante())
                return carritoVisitante;
            using (SGCPDbContext context = new SGCPDbContext())
            {
                RepositorioCliente_DAL repo = new RepositorioCliente_DAL(context);
                Carrito_BE carrito = repo.ObtenerCarrito(repo.ObtenerPorUsuario(ClienteActual().Usuario.Id));
                repo.Guardar();
                return carrito;
            }
        }

        public ResultadoOperacion AgregarProducto(int idProducto, int cantidad)
        {
            if (!PuedeUsarCarrito("CAR_AGREGAR"))
                return ResultadoOperacion.Error("No tiene permiso para usar el carrito.");
            if (cantidad <= 0)
                return ResultadoOperacion.Error("La cantidad debe ser mayor a cero.");

            using (SGCPDbContext context = new SGCPDbContext())
            {
                RepositorioCliente_DAL repoClientes = new RepositorioCliente_DAL(context);
                Producto_BE producto = new RepositorioProducto_DAL(context).ObtenerPorId(idProducto);
                if (producto == null || !producto.EstaActivo())
                    return ResultadoOperacion.Error("El producto no está disponible.");

                Carrito_BE carrito = EsVisitante() ? carritoVisitante : repoClientes.ObtenerCarrito(repoClientes.ObtenerPorUsuario(ClienteActual().Usuario.Id));
                ItemCarrito_BE existente = carrito.Items.FirstOrDefault(i => i.Producto.Id == idProducto);
                int cantidadTotal = cantidad + (existente != null ? existente.Cantidad : 0);
                if (!producto.Stock.TieneDisponible(cantidadTotal))
                    return ResultadoOperacion.Error("No hay stock suficiente. Disponible: " + producto.Stock.CantidadDisponible + " unidades.");

                carrito.AgregarProducto(producto, cantidad);
                if (!EsVisitante())
                    repoClientes.Guardar();
                return ResultadoOperacion.Ok("El producto fue agregado al carrito.");
            }
        }

        public ResultadoOperacion ModificarCantidad(int idProducto, int cantidad)
        {
            if (!PuedeUsarCarrito("CAR_MODIFICAR"))
                return ResultadoOperacion.Error("No tiene permiso para usar el carrito.");
            if (cantidad <= 0)
                return ResultadoOperacion.Error("La cantidad debe ser mayor a cero.");
            using (SGCPDbContext context = new SGCPDbContext())
            {
                RepositorioCliente_DAL repo = new RepositorioCliente_DAL(context);
                Carrito_BE carrito = EsVisitante() ? carritoVisitante : repo.ObtenerCarrito(repo.ObtenerPorUsuario(ClienteActual().Usuario.Id));
                ItemCarrito_BE item = carrito.Items.FirstOrDefault(i => i.Producto.Id == idProducto);
                if (item == null)
                    return ResultadoOperacion.Error("El producto no está en el carrito.");
                // El stock se consulta de nuevo porque el carrito del visitante puede tener datos viejos
                Producto_BE producto = new RepositorioProducto_DAL(context).ObtenerPorId(idProducto);
                if (!producto.Stock.TieneDisponible(cantidad))
                    return ResultadoOperacion.Error("No hay stock suficiente. Disponible: " + producto.Stock.CantidadDisponible + " unidades.");
                carrito.ModificarCantidad(item, cantidad);
                if (!EsVisitante())
                    repo.Guardar();
                return ResultadoOperacion.Ok("Cantidad actualizada.");
            }
        }

        public ResultadoOperacion QuitarItem(int idProducto)
        {
            if (!PuedeUsarCarrito("CAR_QUITAR"))
                return ResultadoOperacion.Error("No tiene permiso para usar el carrito.");
            if (EsVisitante())
            {
                ItemCarrito_BE itemVisitante = carritoVisitante.Items.FirstOrDefault(i => i.Producto.Id == idProducto);
                if (itemVisitante != null)
                {
                    carritoVisitante.Items.Remove(itemVisitante);
                    carritoVisitante.CalcularTotal();
                }
                return ResultadoOperacion.Ok("Producto quitado del carrito.");
            }
            using (SGCPDbContext context = new SGCPDbContext())
            {
                RepositorioCliente_DAL repo = new RepositorioCliente_DAL(context);
                Carrito_BE carrito = repo.ObtenerCarrito(repo.ObtenerPorUsuario(ClienteActual().Usuario.Id));
                ItemCarrito_BE item = carrito.Items.FirstOrDefault(i => i.Producto.Id == idProducto);
                if (item == null)
                    return ResultadoOperacion.Error("El producto no está en el carrito.");
                repo.QuitarItemCarrito(carrito, item);
                repo.Guardar();
                return ResultadoOperacion.Ok("Producto quitado del carrito.");
            }
        }

        public ResultadoOperacion Vaciar()
        {
            if (!PuedeUsarCarrito("CAR_QUITAR"))
                return ResultadoOperacion.Error("No tiene permiso para usar el carrito.");
            if (EsVisitante())
            {
                carritoVisitante.Items.Clear();
                carritoVisitante.CalcularTotal();
                return ResultadoOperacion.Ok("El carrito fue vaciado.");
            }
            using (SGCPDbContext context = new SGCPDbContext())
            {
                RepositorioCliente_DAL repo = new RepositorioCliente_DAL(context);
                Carrito_BE carrito = repo.ObtenerCarrito(repo.ObtenerPorUsuario(ClienteActual().Usuario.Id));
                repo.VaciarCarrito(carrito);
                repo.Guardar();
                return ResultadoOperacion.Ok("El carrito fue vaciado.");
            }
        }

        // Al iniciar sesión, lo que el visitante eligió pasa al carrito del comprador
        public void TransferirCarritoVisitante()
        {
            if (EsVisitante() || carritoVisitante.Items.Count == 0)
                return;
            using (SGCPDbContext context = new SGCPDbContext())
            {
                RepositorioCliente_DAL repo = new RepositorioCliente_DAL(context);
                RepositorioProducto_DAL repoProductos = new RepositorioProducto_DAL(context);
                Carrito_BE carrito = repo.ObtenerCarrito(repo.ObtenerPorUsuario(ClienteActual().Usuario.Id));
                foreach (ItemCarrito_BE itemVisitante in carritoVisitante.Items)
                {
                    Producto_BE producto = repoProductos.ObtenerPorId(itemVisitante.Producto.Id);
                    if (producto == null || !producto.EstaActivo())
                        continue;
                    ItemCarrito_BE existente = carrito.Items.FirstOrDefault(i => i.Producto.Id == producto.Id);
                    int yaTiene = existente != null ? existente.Cantidad : 0;
                    int cantidad = Math.Min(itemVisitante.Cantidad, producto.Stock.CantidadDisponible - yaTiene);
                    if (cantidad > 0)
                        carrito.AgregarProducto(producto, cantidad);
                }
                repo.Guardar();
            }
            carritoVisitante.Items.Clear();
            carritoVisitante.CalcularTotal();
        }

        public ResultadoOperacion ConfirmarCompra()
        {
            if (EsVisitante())
                return ResultadoOperacion.Error("Para confirmar la compra debe iniciar sesión o registrarse.", RequiereLogin);
            if (!SesionActual_BLL.ObtenerInstancia().TienePermiso("COM_CONFIRMAR"))
                return ResultadoOperacion.Error("No tiene permiso para confirmar compras.");

            using (SGCPDbContext context = new SGCPDbContext())
            {
                RepositorioCliente_DAL repoClientes = new RepositorioCliente_DAL(context);
                RepositorioVenta_DAL repoVentas = new RepositorioVenta_DAL(context);
                Cliente_BE cliente = repoClientes.ObtenerPorUsuario(ClienteActual().Usuario.Id);
                Carrito_BE carrito = repoClientes.ObtenerCarrito(cliente);

                if (carrito.Items.Count == 0)
                    return ResultadoOperacion.Error("El carrito está vacío.");
                List<string> errores = new List<string>();
                foreach (ItemCarrito_BE item in carrito.Items)
                {
                    if (!item.Producto.EstaActivo())
                        errores.Add(item.Producto.Nombre + " ya no está disponible.");
                    else if (!item.Producto.Stock.TieneDisponible(item.Cantidad))
                        errores.Add(item.Producto.Nombre + ": stock insuficiente (disponible " + item.Producto.Stock.CantidadDisponible + ").");
                }
                if (errores.Count > 0)
                    return ResultadoOperacion.Error(errores);

                Venta_BE venta = new Venta_BE
                {
                    NumeroVenta = repoVentas.GenerarNumero(),
                    Fecha = DateTime.Now,
                    Cliente = cliente,
                    MetodoPago = "Sin definir",
                    EstadoVenta = repoVentas.ObtenerEstadoVenta("CONFIRMADA"),
                    EstadoPago = repoVentas.ObtenerEstadoPago("PENDIENTE")
                };

                List<MovimientoStock_BE> movimientos = new List<MovimientoStock_BE>();
                foreach (ItemCarrito_BE item in carrito.Items)
                {
                    DetalleVenta_BE detalle = new DetalleVenta_BE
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

                CuentaCorriente_BE cuenta = repoClientes.ObtenerCuenta(cliente);
                cuenta.RegistrarDebito(venta);

                repoVentas.Agregar(venta);
                new RepositorioMovimientoStock_DAL(context).AgregarMovimientos(movimientos);
                repoClientes.VaciarCarrito(carrito);
                ResultadoGuardado guardado = repoVentas.Guardar();
                if (guardado == ResultadoGuardado.DatosDesactualizados)
                    return ResultadoOperacion.Error("Otro usuario modificó el stock de un producto o tu cuenta corriente mientras confirmabas la compra." + Environment.NewLine + "No se registró nada: revisá el carrito e intentá nuevamente.");
                if (guardado == ResultadoGuardado.Duplicado)
                    return ResultadoOperacion.Error("Se confirmó otra compra al mismo tiempo y el número de venta se repitió." + Environment.NewLine + "No se registró nada: intentá nuevamente.");
                if (guardado == ResultadoGuardado.Error)
                    return ResultadoOperacion.Error("No fue posible registrar la compra. No se guardó ningún cambio.");
                return ResultadoOperacion.Ok("Compra " + venta.NumeroVenta + " confirmada por " + venta.Total.ToString("C2") + ".", venta);
            }
        }
    }
}
