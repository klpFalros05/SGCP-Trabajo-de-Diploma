using SGCP.BE;

namespace SGCP.DAL
{
    public static class InicializadorBD_DAL
    {
        private const string HashAdmin = "240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9";
        private const string Hash1234 = "03ac674216f3e15c761ee1a5e255f067953623c8b388b4459e13f978d7c846f4";

        // Crea la base si no existe y carga datos de ejemplo la primera vez
        public static void Inicializar()
        {
            using (SGCPDbContext context = new SGCPDbContext())
            {
                context.Database.EnsureCreated();
                if (context.Usuarios.Any())
                    return;
                CargarDatos(context);
            }
        }

        private static void CargarDatos(SGCPDbContext c)
        {
            EstadoUsuario activo = new EstadoUsuario { Nombre = "Activo" };
            c.EstadosUsuario.AddRange(activo, new EstadoUsuario { Nombre = "Bloqueado" });

            string[,] accionesAdmin =
            {
                { "PRO_GESTIONAR", "Gestionar productos" }, { "VEN_CONSULTAR", "Consultar ventas" },
                { "REP_GENERAR", "Generar reportes" }, { "PRV_GESTIONAR", "Gestionar proveedores" },
                { "ORC_REGISTRAR", "Registrar órdenes de compra" }, { "ORC_CONSULTAR", "Consultar órdenes de compra" },
                { "ORC_CERRAR", "Cerrar órdenes de compra" }, { "REC_REGISTRAR", "Registrar recepción de mercadería" },
                { "MOV_CONSULTAR", "Consultar movimientos de stock" }, { "REP_AVANZADOS", "Generar reportes avanzados" }
            };
            string[,] accionesComprador =
            {
                { "CAT_CONSULTAR", "Consultar catálogo" }, { "CAR_GESTIONAR", "Gestionar carrito" },
                { "COM_CONSULTAR", "Consultar mis compras" }, { "PAG_REGISTRAR", "Registrar pagos" },
                { "CTA_CONSULTAR", "Consultar cuenta corriente" }
            };

            Grupo administrador = new Grupo { Nombre = "Administrador", Descripcion = "Administración del negocio" };
            Grupo comprador = new Grupo { Nombre = "Comprador", Descripcion = "Clientes de la perfumería" };
            for (int i = 0; i < accionesAdmin.GetLength(0); i++)
                administrador.Acciones.Add(new Accion { Codigo = accionesAdmin[i, 0], Nombre = accionesAdmin[i, 1] });
            for (int i = 0; i < accionesComprador.GetLength(0); i++)
                comprador.Acciones.Add(new Accion { Codigo = accionesComprador[i, 0], Nombre = accionesComprador[i, 1] });
            c.Grupos.AddRange(administrador, comprador);

            Usuario admin = new Usuario { NombreUsuario = "admin", Correo = "admin@sgcp.com", PasswordHash = HashAdmin, EstadoUsuario = activo };
            admin.Grupos.Add(administrador);
            c.Usuarios.Add(admin);

            Categoria acuatico = new Categoria { Codigo = "ACU", Nombre = "Acuático" };
            Categoria amaderado = new Categoria { Codigo = "AMA", Nombre = "Amaderado" };
            Categoria oriental = new Categoria { Codigo = "ORI", Nombre = "Oriental" };
            Categoria floral = new Categoria { Codigo = "FLO", Nombre = "Floral" };
            Categoria citrico = new Categoria { Codigo = "CIT", Nombre = "Cítrico" };
            c.Categorias.AddRange(acuatico, amaderado, oriental, floral, citrico);

            EstadoProducto prodActivo = new EstadoProducto { Codigo = "ACTIVO", Nombre = "Activo" };
            c.EstadosProducto.AddRange(prodActivo, new EstadoProducto { Codigo = "INACTIVO", Nombre = "Inactivo" });

            Producto acqua = NuevoProducto("P001", "Acqua di Gio", "Fragancia fresca y marina para el día a día.", acuatico, 30000, 45000, 7, 5, prodActivo);
            Producto sauvage = NuevoProducto("P002", "Sauvage Dior", "Aroma intenso y elegante para ocasiones especiales.", amaderado, 35000, 52000, 11, 5, prodActivo);
            Producto vip = NuevoProducto("P003", "212 VIP", "Fragancia moderna y sofisticada con notas de especias y vainilla.", oriental, 32000, 48500, 9, 5, prodActivo);
            Producto invictus = NuevoProducto("P004", "Invictus", "Perfume fresco y masculino de larga duración.", amaderado, 28000, 43000, 4, 5, prodActivo);
            Producto lightBlue = NuevoProducto("P005", "Light Blue", "Cítrico y luminoso, ideal para verano.", citrico, 24000, 36000, 0, 6, prodActivo);
            Producto million = NuevoProducto("P006", "One Million", "Especiado y dulce con notas de canela.", oriental, 31000, 47000, 4, 5, prodActivo);
            Producto vieBelle = NuevoProducto("P007", "La Vie Est Belle", "Floral dulce con notas de iris y vainilla.", floral, 33000, 50000, 10, 4, prodActivo);
            Producto goodGirl = NuevoProducto("P008", "Good Girl", "Floral oriental con notas de jazmín y cacao.", oriental, 34000, 51000, 6, 4, prodActivo);
            c.Productos.AddRange(acqua, sauvage, vip, invictus, lightBlue, million, vieBelle, goodGirl);

            EstadoVenta confirmada = new EstadoVenta { Codigo = "CONFIRMADA", Nombre = "Confirmada" };
            c.EstadosVenta.AddRange(new EstadoVenta { Codigo = "PENDIENTE", Nombre = "Pendiente" }, confirmada, new EstadoVenta { Codigo = "CANCELADA", Nombre = "Cancelada" });

            EstadoPago pagoPendiente = new EstadoPago { Codigo = "PENDIENTE", Nombre = "Pendiente" };
            EstadoPago pagoParcial = new EstadoPago { Codigo = "PARCIAL", Nombre = "Parcialmente pagada" };
            EstadoPago pagada = new EstadoPago { Codigo = "PAGADA", Nombre = "Pagada" };
            c.EstadosPago.AddRange(pagoPendiente, pagoParcial, pagada);

            MedioPago efectivo = new MedioPago { Nombre = "Efectivo", Activo = true };
            MedioPago transferencia = new MedioPago { Nombre = "Transferencia bancaria", Activo = true };
            MedioPago debito = new MedioPago { Nombre = "Tarjeta de débito", Activo = true };
            c.MediosPago.AddRange(efectivo, transferencia, debito);

            EstadoOrdenCompra ocPendiente = new EstadoOrdenCompra { Codigo = "PENDIENTE", Nombre = "Pendiente" };
            EstadoOrdenCompra ocParcial = new EstadoOrdenCompra { Codigo = "PARCIALMENTE_RECIBIDA", Nombre = "Parcialmente recibida" };
            EstadoOrdenCompra ocCerrada = new EstadoOrdenCompra { Codigo = "CERRADA", Nombre = "Cerrada" };
            c.EstadosOrdenCompra.AddRange(ocPendiente, ocParcial, ocCerrada);

            Proveedor prv1 = new Proveedor { Codigo = "PRV-001", RazonSocial = "Fragancias del Sur S.A.", Cuit = "30-71234567-8", Telefono = "(011) 15-1234-5678", CorreoElectronico = "ventas@fraganciasdelsur.com.ar", Direccion = "Av. Corrientes 1234", Ciudad = "CABA", Provincia = "Buenos Aires", NombreContacto = "María Fernández", Activo = true };
            Proveedor prv2 = new Proveedor { Codigo = "PRV-002", RazonSocial = "Esencias y Aromas SRL", Cuit = "30-71567890-1", Telefono = "(0351) 456-7890", CorreoElectronico = "contacto@esenciasyaromas.com", Direccion = "Bv. San Juan 850", Ciudad = "Córdoba", Provincia = "Córdoba", NombreContacto = "Lucas Gómez", Activo = true };
            Proveedor prv3 = new Proveedor { Codigo = "PRV-003", RazonSocial = "Belleza Global S.A.", Cuit = "30-71234569-9", Telefono = "(0341) 425-1122", CorreoElectronico = "info@bellezaglobal.com", Direccion = "Av. Pellegrini 1500", Ciudad = "Rosario", Provincia = "Santa Fe", NombreContacto = "Sofía Martínez", Activo = true };
            c.Proveedores.AddRange(prv1, prv2, prv3);

            Cliente juan = NuevoCliente(c, "Juan", "Pérez", "341-5551234", "jperez", "juan.perez@mail.com", activo, comprador);
            Cliente maria = NuevoCliente(c, "María", "López", "341-5559876", "mlopez", "maria.lopez@mail.com", activo, comprador);
            CuentaCorriente cuentaJuan = new CuentaCorriente { Cliente = juan };
            CuentaCorriente cuentaMaria = new CuentaCorriente { Cliente = maria };
            c.CuentasCorrientes.AddRange(cuentaJuan, cuentaMaria);
            c.Carritos.Add(new Carrito { Cliente = juan, FechaCreacion = DateTime.Now });
            c.Carritos.Add(new Carrito { Cliente = maria, FechaCreacion = DateTime.Now });

            DateTime hoy = DateTime.Now;

            OrdenCompra oc1 = NuevaOrden(c, "OC-000001", hoy.AddDays(-25), prv1, ocPendiente);
            oc1.AgregarItem(acqua, 10, 30000);
            oc1.AgregarItem(invictus, 10, 28000);
            Recibir(c, oc1, hoy.AddDays(-22), "R-0001", new[] { 10, 10 });
            oc1.EstablecerEstado(ocCerrada);

            Venta v1 = Vender(c, "V-00001", juan, cuentaJuan, hoy.AddDays(-20), confirmada, pagoPendiente, new[] { acqua, invictus }, new[] { 2, 1 });
            Pagar(c, v1, cuentaJuan, transferencia, hoy.AddDays(-19), v1.Total, pagada);
            Venta v2 = Vender(c, "V-00002", maria, cuentaMaria, hoy.AddDays(-15), confirmada, pagoPendiente, new[] { invictus, sauvage }, new[] { 1, 1 });
            Pagar(c, v2, cuentaMaria, efectivo, hoy.AddDays(-14), v2.Total, pagada);
            Venta v3 = Vender(c, "V-00003", juan, cuentaJuan, hoy.AddDays(-10), confirmada, pagoPendiente, new[] { vip, vieBelle }, new[] { 1, 1 });
            Pagar(c, v3, cuentaJuan, debito, hoy.AddDays(-8), 40000, pagoParcial);

            OrdenCompra oc2 = NuevaOrden(c, "OC-000002", hoy.AddDays(-7), prv2, ocPendiente);
            oc2.AgregarItem(lightBlue, 10, 24000);
            oc2.AgregarItem(million, 6, 31000);
            Recibir(c, oc2, hoy.AddDays(-5), "R-0002", new[] { 5, 0 });
            oc2.EstablecerEstado(ocParcial);

            Vender(c, "V-00004", juan, cuentaJuan, hoy.AddDays(-3), confirmada, pagoPendiente, new[] { sauvage }, new[] { 1 });

            OrdenCompra oc3 = NuevaOrden(c, "OC-000003", hoy.AddDays(-1), prv3, ocPendiente);
            oc3.AgregarItem(vip, 8, 32000);
            oc3.AgregarItem(goodGirl, 6, 34000);

            c.SaveChanges();
        }

        private static Producto NuevoProducto(string codigo, string nombre, string descripcion, Categoria categoria, decimal costo, decimal venta, int stock, int minimo, EstadoProducto estado)
        {
            Producto p = new Producto { Codigo = codigo, Nombre = nombre, Descripcion = descripcion, Categoria = categoria, PrecioCostoActual = costo, PrecioVentaActual = venta, EstadoProducto = estado };
            p.Stock = new Stock { Producto = p, CantidadDisponible = stock, StockMinimo = minimo };
            return p;
        }

        private static Cliente NuevoCliente(SGCPDbContext c, string nombre, string apellido, string telefono, string usuario, string correo, EstadoUsuario estado, Grupo grupo)
        {
            Usuario u = new Usuario { NombreUsuario = usuario, Correo = correo, PasswordHash = Hash1234, EstadoUsuario = estado };
            u.Grupos.Add(grupo);
            Cliente cliente = new Cliente { Nombre = nombre, Apellido = apellido, Telefono = telefono, Usuario = u };
            c.Clientes.Add(cliente);
            return cliente;
        }

        private static OrdenCompra NuevaOrden(SGCPDbContext c, string numero, DateTime fecha, Proveedor proveedor, EstadoOrdenCompra estado)
        {
            OrdenCompra orden = new OrdenCompra { NumeroOrden = numero, FechaEmision = fecha, Proveedor = proveedor, EstadoOrdenCompra = estado };
            c.OrdenesCompra.Add(orden);
            return orden;
        }

        private static void Recibir(SGCPDbContext c, OrdenCompra orden, DateTime fecha, string comprobante, int[] cantidades)
        {
            RecepcionMercaderia recepcion = new RecepcionMercaderia(orden, fecha, comprobante, "");
            for (int i = 0; i < cantidades.Length; i++)
            {
                if (cantidades[i] == 0)
                    continue;
                ItemOrdenCompra item = orden.Items[i];
                orden.RegistrarCantidadRecibida(item, cantidades[i]);
                DetalleRecepcion detalle = recepcion.AgregarDetalle(item, cantidades[i]);
                int resultante = item.Producto.Stock.AumentarCantidad(cantidades[i]);
                MovimientoStock mov = new MovimientoStock(item.Producto, TipoMovimiento.Ingreso, cantidades[i], resultante, detalle);
                mov.FechaHora = fecha;
                c.MovimientosStock.Add(mov);
            }
            c.Recepciones.Add(recepcion);
        }

        private static Venta Vender(SGCPDbContext c, string numero, Cliente cliente, CuentaCorriente cuenta, DateTime fecha, EstadoVenta estado, EstadoPago estadoPago, Producto[] productos, int[] cantidades)
        {
            Venta venta = new Venta { NumeroVenta = numero, Fecha = fecha, Cliente = cliente, EstadoVenta = estado, EstadoPago = estadoPago, MetodoPago = "Sin definir" };
            for (int i = 0; i < productos.Length; i++)
            {
                DetalleVenta d = new DetalleVenta { Producto = productos[i], Cantidad = cantidades[i], PrecioVentaUnitario = productos[i].PrecioVentaActual, CostoUnitario = productos[i].PrecioCostoActual };
                d.CalcularSubtotal();
                venta.AgregarDetalle(d);
                int resultante = productos[i].Stock.DisminuirCantidad(cantidades[i]);
                MovimientoStock mov = new MovimientoStock(productos[i], TipoMovimiento.Egreso, cantidades[i], resultante, d);
                mov.FechaHora = fecha;
                c.MovimientosStock.Add(mov);
            }
            venta.CalcularTotal();
            venta.RecalcularSaldoPendiente();
            cuenta.RegistrarDebito(venta);
            c.Ventas.Add(venta);
            return venta;
        }

        private static void Pagar(SGCPDbContext c, Venta venta, CuentaCorriente cuenta, MedioPago medio, DateTime fecha, decimal importe, EstadoPago estado)
        {
            Pago pago = new Pago { Venta = venta, MedioPago = medio, Fecha = fecha, Importe = importe };
            venta.Pagos.Add(pago);
            venta.AplicarPago(importe);
            venta.ActualizarEstadoPago(estado);
            venta.MetodoPago = medio.Nombre;
            cuenta.RegistrarCredito(pago);
            c.Pagos.Add(pago);
        }
    }
}
