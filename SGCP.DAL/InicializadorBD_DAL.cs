using Microsoft.EntityFrameworkCore;
using SGCP.BE;

namespace SGCP.DAL
{
    public static class InicializadorBD_DAL
    {
        // Hashes BCrypt (factor 12) de las claves de demostración: admin123, Venta2026, Deposito2026 y Compra2026.
        // Se guardan ya calculados para que la DAL no dependa de la BLL.
        private const string HashAdmin = "$2a$12$F8J8jsOYdnUOb6.ltwesh.I4J4ca8xBfbegesf/CmKXrlqbCeSzNW";
        private const string HashVendedor = "$2a$12$XTdwb1CzkJNKuxtMUYLnoO55YvmN8srJb2rzj07A0PwSyJ5iE3xka";
        private const string HashDeposito = "$2a$12$kIMBqTn.UBnGOcmtrViaFO/BgpJdtMlBEEp/JuX077j.3gOBz0TXS";
        private const string HashComprador = "$2a$12$eu0lwW7LG7AVtiPa4K/Mr.62Ujv8JrLn8AMianfva4Hf/p1xfvg0e";

        // Crea la base si no existe y carga datos de ejemplo la primera vez.
        // Devuelve false si la base existe pero es de una versión anterior del sistema.
        public static bool Inicializar()
        {
            using (SGCPDbContext context = new SGCPDbContext())
            {
                bool creada = context.Database.EnsureCreated();
                if (creada)
                {
                    ScriptsBD_DAL.EjecutarScriptsAuditoria(context);
                    ContextoAuditoria_DAL.Establecer(null, "Carga inicial");
                    CargarDatos(context);
                    ContextoAuditoria_DAL.Limpiar();
                    return true;
                }
                if (!EsVersionActual(context))
                    return false;
                // EnsureCreated no modifica una base existente: las columnas nuevas se agregan con un script
                ScriptsBD_DAL.EjecutarActualizacion(context);
                AgregarAccionesNuevas(context);
                return true;
            }
        }

        // Permisos granulares: cada acción "gestionar" de las versiones anteriores se reemplaza
        // por acciones separadas (consultar, agregar, modificar, dar de baja)
        private static readonly Dictionary<string, string[,]> Reemplazos = new Dictionary<string, string[,]>
        {
            { "PRO_GESTIONAR", new string[,] { { "PRO_CONSULTAR", "Consultar productos" }, { "PRO_AGREGAR", "Agregar productos" }, { "PRO_MODIFICAR", "Modificar productos" }, { "PRO_BAJA", "Dar de baja y reactivar productos" } } },
            { "CTG_GESTIONAR", new string[,] { { "CTG_CONSULTAR", "Consultar categorías" }, { "CTG_AGREGAR", "Agregar categorías" }, { "CTG_MODIFICAR", "Modificar categorías" }, { "CTG_ELIMINAR", "Eliminar categorías" } } },
            { "MPA_GESTIONAR", new string[,] { { "MPA_CONSULTAR", "Consultar medios de pago" }, { "MPA_AGREGAR", "Agregar medios de pago" }, { "MPA_MODIFICAR", "Modificar medios de pago" }, { "MPA_BAJA", "Deshabilitar y habilitar medios de pago" } } },
            { "CLI_GESTIONAR", new string[,] { { "CLI_CONSULTAR", "Consultar clientes" }, { "CLI_AGREGAR", "Agregar clientes" }, { "CLI_MODIFICAR", "Modificar clientes" }, { "CLI_BAJA", "Dar de baja y reactivar clientes" } } },
            { "PRV_GESTIONAR", new string[,] { { "PRV_CONSULTAR", "Consultar proveedores" }, { "PRV_AGREGAR", "Agregar proveedores" }, { "PRV_MODIFICAR", "Modificar proveedores" }, { "PRV_BAJA", "Dar de baja y reactivar proveedores" } } },
            { "SEG_USUARIOS", new string[,] { { "USU_CONSULTAR", "Consultar usuarios" }, { "USU_AGREGAR", "Agregar usuarios" }, { "USU_MODIFICAR", "Modificar usuarios" }, { "USU_BAJA", "Dar de baja usuarios" }, { "USU_RESETEAR_CLAVE", "Resetear la clave de usuarios" } } },
            { "SEG_GRUPOS", new string[,] { { "GRU_CONSULTAR", "Consultar grupos y permisos" }, { "GRU_AGREGAR", "Agregar grupos" }, { "GRU_MODIFICAR", "Modificar grupos" }, { "GRU_ELIMINAR", "Eliminar grupos" } } },
            { "AUD_CONSULTAR", new string[,] { { "AUD_SESIONES", "Consultar auditoría de sesiones" }, { "AUD_PRODUCTOS", "Consultar auditoría de productos" }, { "AUD_PAGOS", "Consultar auditoría de pagos" } } },
            { "BKP_GESTIONAR", new string[,] { { "BKP_REALIZAR", "Realizar resguardos" } } },
            { "CAR_GESTIONAR", new string[,] { { "CAR_AGREGAR", "Agregar productos al carrito" }, { "CAR_MODIFICAR", "Modificar cantidades del carrito" }, { "CAR_QUITAR", "Quitar productos y vaciar el carrito" }, { "COM_CONFIRMAR", "Confirmar compras" } } }
        };

        // Actualiza una base creada con una versión anterior sin recrearla ni perder datos:
        // los grupos que tenían la acción vieja reciben las acciones nuevas que la reemplazan
        private static void AgregarAccionesNuevas(SGCPDbContext context)
        {
            List<Grupo_BE> grupos = context.Grupos.Include(g => g.Acciones).ToList();
            Grupo_BE ventas = grupos.FirstOrDefault(g => g.Nombre == "Ventas y reportes");
            // Bases anteriores a la gestión de clientes: se agregan las acciones de clientes
            if (ventas != null && !context.Acciones.Any(a => a.Codigo == "CLI_GESTIONAR" || a.Codigo == "CLI_CONSULTAR"))
            {
                string[,] clientes = Reemplazos["CLI_GESTIONAR"];
                for (int i = 0; i < clientes.GetLength(0); i++)
                    ventas.Agregar(new Accion_BE { Codigo = clientes[i, 0], Nombre = clientes[i, 1] });
            }

            foreach (KeyValuePair<string, string[,]> reemplazo in Reemplazos)
            {
                Accion_BE vieja = context.Acciones.FirstOrDefault(a => a.Codigo == reemplazo.Key);
                if (vieja == null)
                    continue;
                List<Accion_BE> nuevas = new List<Accion_BE>();
                for (int i = 0; i < reemplazo.Value.GetLength(0); i++)
                {
                    string codigo = reemplazo.Value[i, 0];
                    Accion_BE nueva = context.Acciones.FirstOrDefault(a => a.Codigo == codigo)
                        ?? new Accion_BE { Codigo = codigo, Nombre = reemplazo.Value[i, 1] };
                    nuevas.Add(nueva);
                }
                foreach (Grupo_BE grupo in grupos.Where(g => g.Acciones.Contains(vieja)))
                {
                    grupo.Quitar(vieja);
                    foreach (Accion_BE nueva in nuevas)
                        grupo.Agregar(nueva);
                }
                context.Acciones.Remove(vieja);
            }
            context.SaveChanges();
        }

        public static void Recrear()
        {
            using (SGCPDbContext context = new SGCPDbContext())
                context.Database.EnsureDeleted();
            Inicializar();
        }

        private static bool EsVersionActual(SGCPDbContext context)
        {
            int tablas = context.Database.SqlQueryRaw<int>(
                "SELECT COUNT(*) AS Value FROM sys.tables WHERE name IN ('T_AUDITORIA_SESION', 'T_AUDITORIA_PRODUCTO', 'T_AUDITORIA_PAGO', 'T_GRUPO_GRUPO')").AsEnumerable().First();
            return tablas == 4;
        }

        private static void CargarDatos(SGCPDbContext c)
        {
            EstadoUsuario_BE activo = new EstadoUsuario_BE { Nombre = "Activo" };
            c.EstadosUsuario.AddRange(activo, new EstadoUsuario_BE { Nombre = "Bloqueado" }, new EstadoUsuario_BE { Nombre = "Inactivo" });

            Grupo_BE ventas = NuevoGrupo("Ventas y reportes", "Productos, categorías, medios de pago, ventas y reportes", new string[,]
            {
                { "PRO_CONSULTAR", "Consultar productos" }, { "PRO_AGREGAR", "Agregar productos" },
                { "PRO_MODIFICAR", "Modificar productos" }, { "PRO_BAJA", "Dar de baja y reactivar productos" },
                { "CTG_CONSULTAR", "Consultar categorías" }, { "CTG_AGREGAR", "Agregar categorías" },
                { "CTG_MODIFICAR", "Modificar categorías" }, { "CTG_ELIMINAR", "Eliminar categorías" },
                { "MPA_CONSULTAR", "Consultar medios de pago" }, { "MPA_AGREGAR", "Agregar medios de pago" },
                { "MPA_MODIFICAR", "Modificar medios de pago" }, { "MPA_BAJA", "Deshabilitar y habilitar medios de pago" },
                { "CLI_CONSULTAR", "Consultar clientes" }, { "CLI_AGREGAR", "Agregar clientes" },
                { "CLI_MODIFICAR", "Modificar clientes" }, { "CLI_BAJA", "Dar de baja y reactivar clientes" },
                { "VEN_CONSULTAR", "Consultar ventas" },
                { "REP_GENERAR", "Generar reportes básicos" }, { "REP_AVANZADOS", "Generar reportes avanzados" }
            });
            Grupo_BE abastecimiento = NuevoGrupo("Abastecimiento", "Proveedores, órdenes de compra, recepciones y stock", new string[,]
            {
                { "PRV_CONSULTAR", "Consultar proveedores" }, { "PRV_AGREGAR", "Agregar proveedores" },
                { "PRV_MODIFICAR", "Modificar proveedores" }, { "PRV_BAJA", "Dar de baja y reactivar proveedores" },
                { "ORC_REGISTRAR", "Registrar órdenes de compra" },
                { "ORC_CONSULTAR", "Consultar órdenes de compra" }, { "ORC_CERRAR", "Cerrar órdenes de compra" },
                { "REC_REGISTRAR", "Registrar recepción de mercadería" }, { "MOV_CONSULTAR", "Consultar movimientos de stock" }
            });
            Grupo_BE seguridad = NuevoGrupo("Seguridad", "Usuarios, grupos, auditoría y resguardos", new string[,]
            {
                { "USU_CONSULTAR", "Consultar usuarios" }, { "USU_AGREGAR", "Agregar usuarios" },
                { "USU_MODIFICAR", "Modificar usuarios" }, { "USU_BAJA", "Dar de baja usuarios" },
                { "USU_RESETEAR_CLAVE", "Resetear la clave de usuarios" },
                { "GRU_CONSULTAR", "Consultar grupos y permisos" }, { "GRU_AGREGAR", "Agregar grupos" },
                { "GRU_MODIFICAR", "Modificar grupos" }, { "GRU_ELIMINAR", "Eliminar grupos" },
                { "AUD_SESIONES", "Consultar auditoría de sesiones" }, { "AUD_PRODUCTOS", "Consultar auditoría de productos" },
                { "AUD_PAGOS", "Consultar auditoría de pagos" }, { "BKP_REALIZAR", "Realizar resguardos" }
            });
            Grupo_BE comprador = NuevoGrupo("Comprador", "Clientes de la perfumería", new string[,]
            {
                { "CAT_CONSULTAR", "Consultar catálogo" }, { "CAR_AGREGAR", "Agregar productos al carrito" },
                { "CAR_MODIFICAR", "Modificar cantidades del carrito" }, { "CAR_QUITAR", "Quitar productos y vaciar el carrito" },
                { "COM_CONFIRMAR", "Confirmar compras" },
                { "COM_CONSULTAR", "Consultar mis compras" }, { "PAG_REGISTRAR", "Registrar pagos" },
                { "CTA_CONSULTAR", "Consultar cuenta corriente" }
            });
            // Composite: el grupo Administrador se arma con otros grupos
            Grupo_BE administrador = new Grupo_BE { Nombre = "Administrador", Descripcion = "Dueño del negocio: incluye todos los grupos del personal" };
            administrador.Agregar(ventas);
            administrador.Agregar(abastecimiento);
            administrador.Agregar(seguridad);
            c.Grupos.AddRange(ventas, abastecimiento, seguridad, comprador, administrador);

            c.Usuarios.Add(NuevoUsuario("admin", "admin@sgcp.com", HashAdmin, activo, administrador));
            c.Usuarios.Add(NuevoUsuario("vendedor", "vendedor@sgcp.com", HashVendedor, activo, ventas));
            c.Usuarios.Add(NuevoUsuario("deposito", "deposito@sgcp.com", HashDeposito, activo, abastecimiento));

            Categoria_BE acuatico = new Categoria_BE { Codigo = "ACU", Nombre = "Acuático" };
            Categoria_BE amaderado = new Categoria_BE { Codigo = "AMA", Nombre = "Amaderado" };
            Categoria_BE oriental = new Categoria_BE { Codigo = "ORI", Nombre = "Oriental" };
            Categoria_BE floral = new Categoria_BE { Codigo = "FLO", Nombre = "Floral" };
            Categoria_BE citrico = new Categoria_BE { Codigo = "CIT", Nombre = "Cítrico" };
            c.Categorias.AddRange(acuatico, amaderado, oriental, floral, citrico);

            EstadoProducto_BE prodActivo = new EstadoProducto_BE { Codigo = "ACTIVO", Nombre = "Activo" };
            c.EstadosProducto.AddRange(prodActivo, new EstadoProducto_BE { Codigo = "INACTIVO", Nombre = "Inactivo" });

            Producto_BE acqua = NuevoProducto("P001", "Acqua di Gio", "Fragancia fresca y marina para el día a día.", acuatico, 30000, 45000, 7, 5, prodActivo);
            Producto_BE sauvage = NuevoProducto("P002", "Sauvage Dior", "Aroma intenso y elegante para ocasiones especiales.", amaderado, 35000, 52000, 11, 5, prodActivo);
            Producto_BE vip = NuevoProducto("P003", "212 VIP", "Fragancia moderna y sofisticada con notas de especias y vainilla.", oriental, 32000, 48500, 9, 5, prodActivo);
            Producto_BE invictus = NuevoProducto("P004", "Invictus", "Perfume fresco y masculino de larga duración.", amaderado, 28000, 43000, 4, 5, prodActivo);
            Producto_BE lightBlue = NuevoProducto("P005", "Light Blue", "Cítrico y luminoso, ideal para verano.", citrico, 24000, 36000, 0, 6, prodActivo);
            Producto_BE million = NuevoProducto("P006", "One Million", "Especiado y dulce con notas de canela.", oriental, 31000, 47000, 4, 5, prodActivo);
            Producto_BE vieBelle = NuevoProducto("P007", "La Vie Est Belle", "Floral dulce con notas de iris y vainilla.", floral, 33000, 50000, 10, 4, prodActivo);
            Producto_BE goodGirl = NuevoProducto("P008", "Good Girl", "Floral oriental con notas de jazmín y cacao.", oriental, 34000, 51000, 6, 4, prodActivo);
            c.Productos.AddRange(acqua, sauvage, vip, invictus, lightBlue, million, vieBelle, goodGirl);

            EstadoVenta_BE confirmada = new EstadoVenta_BE { Codigo = "CONFIRMADA", Nombre = "Confirmada" };
            c.EstadosVenta.AddRange(new EstadoVenta_BE { Codigo = "PENDIENTE", Nombre = "Pendiente" }, confirmada, new EstadoVenta_BE { Codigo = "CANCELADA", Nombre = "Cancelada" });

            EstadoPago_BE pagoPendiente = new EstadoPago_BE { Codigo = "PENDIENTE", Nombre = "Pendiente" };
            EstadoPago_BE pagoParcial = new EstadoPago_BE { Codigo = "PARCIAL", Nombre = "Parcialmente pagada" };
            EstadoPago_BE pagada = new EstadoPago_BE { Codigo = "PAGADA", Nombre = "Pagada" };
            c.EstadosPago.AddRange(pagoPendiente, pagoParcial, pagada);

            MedioPago_BE efectivo = new MedioPago_BE { Nombre = "Efectivo", Activo = true };
            MedioPago_BE transferencia = new MedioPago_BE { Nombre = "Transferencia bancaria", Activo = true };
            MedioPago_BE debito = new MedioPago_BE { Nombre = "Tarjeta de débito", Activo = true };
            c.MediosPago.AddRange(efectivo, transferencia, debito);

            EstadoOrdenCompra_BE ocPendiente = new EstadoOrdenCompra_BE { Codigo = "PENDIENTE", Nombre = "Pendiente" };
            EstadoOrdenCompra_BE ocParcial = new EstadoOrdenCompra_BE { Codigo = "PARCIALMENTE_RECIBIDA", Nombre = "Parcialmente recibida" };
            EstadoOrdenCompra_BE ocCerrada = new EstadoOrdenCompra_BE { Codigo = "CERRADA", Nombre = "Cerrada" };
            c.EstadosOrdenCompra.AddRange(ocPendiente, ocParcial, ocCerrada);

            Proveedor_BE prv1 = new Proveedor_BE { Codigo = "PRV-001", RazonSocial = "Fragancias del Sur S.A.", Cuit = "30-71234567-8", Telefono = "(011) 15-1234-5678", CorreoElectronico = "ventas@fraganciasdelsur.com.ar", Direccion = "Av. Corrientes 1234", Ciudad = "CABA", Provincia = "Buenos Aires", NombreContacto = "María Fernández", Activo = true };
            Proveedor_BE prv2 = new Proveedor_BE { Codigo = "PRV-002", RazonSocial = "Esencias y Aromas SRL", Cuit = "30-71567890-1", Telefono = "(0351) 456-7890", CorreoElectronico = "contacto@esenciasyaromas.com", Direccion = "Bv. San Juan 850", Ciudad = "Córdoba", Provincia = "Córdoba", NombreContacto = "Lucas Gómez", Activo = true };
            Proveedor_BE prv3 = new Proveedor_BE { Codigo = "PRV-003", RazonSocial = "Belleza Global S.A.", Cuit = "30-71234569-9", Telefono = "(0341) 425-1122", CorreoElectronico = "info@bellezaglobal.com", Direccion = "Av. Pellegrini 1500", Ciudad = "Rosario", Provincia = "Santa Fe", NombreContacto = "Sofía Martínez", Activo = true };
            c.Proveedores.AddRange(prv1, prv2, prv3);

            Cliente_BE juan = NuevoCliente(c, "Juan", "Pérez", "341-5551234", "jperez", "juan.perez@mail.com", activo, comprador);
            Cliente_BE maria = NuevoCliente(c, "María", "López", "341-5559876", "mlopez", "maria.lopez@mail.com", activo, comprador);
            CuentaCorriente_BE cuentaJuan = new CuentaCorriente_BE { Cliente = juan };
            CuentaCorriente_BE cuentaMaria = new CuentaCorriente_BE { Cliente = maria };
            c.CuentasCorrientes.AddRange(cuentaJuan, cuentaMaria);
            c.Carritos.Add(new Carrito_BE { Cliente = juan, FechaCreacion = DateTime.Now });
            c.Carritos.Add(new Carrito_BE { Cliente = maria, FechaCreacion = DateTime.Now });

            DateTime hoy = DateTime.Now;

            OrdenCompra_BE oc1 = NuevaOrden(c, "OC-000001", hoy.AddDays(-25), prv1, ocPendiente);
            oc1.AgregarItem(acqua, 10, 30000);
            oc1.AgregarItem(invictus, 10, 28000);
            Recibir(c, oc1, hoy.AddDays(-22), "R-0001", new[] { 10, 10 });
            oc1.EstablecerEstado(ocCerrada);

            Venta_BE v1 = Vender(c, "V-00001", juan, cuentaJuan, hoy.AddDays(-20), confirmada, pagoPendiente, new[] { acqua, invictus }, new[] { 2, 1 });
            Pagar(c, v1, cuentaJuan, transferencia, hoy.AddDays(-19), v1.Total, pagada);
            Venta_BE v2 = Vender(c, "V-00002", maria, cuentaMaria, hoy.AddDays(-15), confirmada, pagoPendiente, new[] { invictus, sauvage }, new[] { 1, 1 });
            Pagar(c, v2, cuentaMaria, efectivo, hoy.AddDays(-14), v2.Total, pagada);
            Venta_BE v3 = Vender(c, "V-00003", juan, cuentaJuan, hoy.AddDays(-10), confirmada, pagoPendiente, new[] { vip, vieBelle }, new[] { 1, 1 });
            Pagar(c, v3, cuentaJuan, debito, hoy.AddDays(-8), 40000, pagoParcial);

            OrdenCompra_BE oc2 = NuevaOrden(c, "OC-000002", hoy.AddDays(-7), prv2, ocPendiente);
            oc2.AgregarItem(lightBlue, 10, 24000);
            oc2.AgregarItem(million, 6, 31000);
            Recibir(c, oc2, hoy.AddDays(-5), "R-0002", new[] { 5, 0 });
            oc2.EstablecerEstado(ocParcial);

            Vender(c, "V-00004", juan, cuentaJuan, hoy.AddDays(-3), confirmada, pagoPendiente, new[] { sauvage }, new[] { 1 });

            OrdenCompra_BE oc3 = NuevaOrden(c, "OC-000003", hoy.AddDays(-1), prv3, ocPendiente);
            oc3.AgregarItem(vip, 8, 32000);
            oc3.AgregarItem(goodGirl, 6, 34000);

            c.SaveChanges();
        }

        private static Producto_BE NuevoProducto(string codigo, string nombre, string descripcion, Categoria_BE categoria, decimal costo, decimal venta, int stock, int minimo, EstadoProducto_BE estado)
        {
            Producto_BE p = new Producto_BE { Codigo = codigo, Nombre = nombre, Descripcion = descripcion, Categoria = categoria, PrecioCostoActual = costo, PrecioVentaActual = venta, EstadoProducto = estado };
            p.Stock = new Stock_BE { Producto = p, CantidadDisponible = stock, StockMinimo = minimo };
            return p;
        }

        private static Grupo_BE NuevoGrupo(string nombre, string descripcion, string[,] acciones)
        {
            Grupo_BE grupo = new Grupo_BE { Nombre = nombre, Descripcion = descripcion };
            for (int i = 0; i < acciones.GetLength(0); i++)
                grupo.Agregar(new Accion_BE { Codigo = acciones[i, 0], Nombre = acciones[i, 1] });
            return grupo;
        }

        private static Usuario_BE NuevoUsuario(string nombre, string correo, string hash, EstadoUsuario_BE estado, Grupo_BE grupo)
        {
            Usuario_BE usuario = new Usuario_BE { NombreUsuario = nombre, Correo = correo, PasswordHash = hash, EstadoUsuario = estado, FechaAlta = DateTime.Now };
            usuario.Grupos.Add(grupo);
            return usuario;
        }

        private static Cliente_BE NuevoCliente(SGCPDbContext c, string nombre, string apellido, string telefono, string usuario, string correo, EstadoUsuario_BE estado, Grupo_BE grupo)
        {
            Usuario_BE u = new Usuario_BE { NombreUsuario = usuario, Correo = correo, PasswordHash = HashComprador, EstadoUsuario = estado, FechaAlta = DateTime.Now };
            u.Grupos.Add(grupo);
            Cliente_BE cliente = new Cliente_BE { Nombre = nombre, Apellido = apellido, Telefono = telefono, Usuario = u };
            c.Clientes.Add(cliente);
            return cliente;
        }

        private static OrdenCompra_BE NuevaOrden(SGCPDbContext c, string numero, DateTime fecha, Proveedor_BE proveedor, EstadoOrdenCompra_BE estado)
        {
            OrdenCompra_BE orden = new OrdenCompra_BE { NumeroOrden = numero, FechaEmision = fecha, Proveedor = proveedor, EstadoOrdenCompra = estado };
            c.OrdenesCompra.Add(orden);
            return orden;
        }

        private static void Recibir(SGCPDbContext c, OrdenCompra_BE orden, DateTime fecha, string comprobante, int[] cantidades)
        {
            RecepcionMercaderia_BE recepcion = new RecepcionMercaderia_BE(orden, fecha, comprobante, "");
            for (int i = 0; i < cantidades.Length; i++)
            {
                if (cantidades[i] == 0)
                    continue;
                ItemOrdenCompra_BE item = orden.Items[i];
                orden.RegistrarCantidadRecibida(item, cantidades[i]);
                DetalleRecepcion_BE detalle = recepcion.AgregarDetalle(item, cantidades[i]);
                int resultante = item.Producto.Stock.AumentarCantidad(cantidades[i]);
                MovimientoStock_BE mov = new MovimientoStock_BE(item.Producto, TipoMovimiento.Ingreso, cantidades[i], resultante, detalle);
                mov.FechaHora = fecha;
                c.MovimientosStock.Add(mov);
            }
            c.Recepciones.Add(recepcion);
        }

        private static Venta_BE Vender(SGCPDbContext c, string numero, Cliente_BE cliente, CuentaCorriente_BE cuenta, DateTime fecha, EstadoVenta_BE estado, EstadoPago_BE estadoPago, Producto_BE[] productos, int[] cantidades)
        {
            Venta_BE venta = new Venta_BE { NumeroVenta = numero, Fecha = fecha, Cliente = cliente, EstadoVenta = estado, EstadoPago = estadoPago, MetodoPago = "Sin definir" };
            for (int i = 0; i < productos.Length; i++)
            {
                DetalleVenta_BE d = new DetalleVenta_BE { Producto = productos[i], Cantidad = cantidades[i], PrecioVentaUnitario = productos[i].PrecioVentaActual, CostoUnitario = productos[i].PrecioCostoActual };
                d.CalcularSubtotal();
                venta.AgregarDetalle(d);
                int resultante = productos[i].Stock.DisminuirCantidad(cantidades[i]);
                MovimientoStock_BE mov = new MovimientoStock_BE(productos[i], TipoMovimiento.Egreso, cantidades[i], resultante, d);
                mov.FechaHora = fecha;
                c.MovimientosStock.Add(mov);
            }
            venta.CalcularTotal();
            venta.RecalcularSaldoPendiente();
            cuenta.RegistrarDebito(venta);
            c.Ventas.Add(venta);
            return venta;
        }

        private static void Pagar(SGCPDbContext c, Venta_BE venta, CuentaCorriente_BE cuenta, MedioPago_BE medio, DateTime fecha, decimal importe, EstadoPago_BE estado)
        {
            Pago_BE pago = new Pago_BE { Venta = venta, MedioPago = medio, Fecha = fecha, Importe = importe };
            venta.Pagos.Add(pago);
            venta.AplicarPago(importe);
            venta.ActualizarEstadoPago(estado);
            venta.MetodoPago = medio.Nombre;
            cuenta.RegistrarCredito(pago);
            c.Pagos.Add(pago);
        }
    }
}
