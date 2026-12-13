using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using SGCP.BE;

namespace SGCP.DAL
{
    public class SGCPDbContext : DbContext
    {
        public DbSet<EstadoUsuario_BE> EstadosUsuario { get; set; }
        public DbSet<Usuario_BE> Usuarios { get; set; }
        public DbSet<Grupo_BE> Grupos { get; set; }
        public DbSet<Accion_BE> Acciones { get; set; }
        public DbSet<Categoria_BE> Categorias { get; set; }
        public DbSet<EstadoProducto_BE> EstadosProducto { get; set; }
        public DbSet<Producto_BE> Productos { get; set; }
        public DbSet<Stock_BE> Stocks { get; set; }
        public DbSet<MovimientoStock_BE> MovimientosStock { get; set; }
        public DbSet<EstadoVenta_BE> EstadosVenta { get; set; }
        public DbSet<EstadoPago_BE> EstadosPago { get; set; }
        public DbSet<Venta_BE> Ventas { get; set; }
        public DbSet<DetalleVenta_BE> DetallesVenta { get; set; }
        public DbSet<Cliente_BE> Clientes { get; set; }
        public DbSet<MedioPago_BE> MediosPago { get; set; }
        public DbSet<Pago_BE> Pagos { get; set; }
        public DbSet<CuentaCorriente_BE> CuentasCorrientes { get; set; }
        public DbSet<MovimientoCuenta_BE> MovimientosCuenta { get; set; }
        public DbSet<Carrito_BE> Carritos { get; set; }
        public DbSet<ItemCarrito_BE> ItemsCarrito { get; set; }
        public DbSet<Proveedor_BE> Proveedores { get; set; }
        public DbSet<EstadoOrdenCompra_BE> EstadosOrdenCompra { get; set; }
        public DbSet<OrdenCompra_BE> OrdenesCompra { get; set; }
        public DbSet<ItemOrdenCompra_BE> ItemsOrdenCompra { get; set; }
        public DbSet<RecepcionMercaderia_BE> Recepciones { get; set; }
        public DbSet<DetalleRecepcion_BE> DetallesRecepcion { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(Conexion_DAL.ObtenerCadena());
        }

        public override int SaveChanges()
        {
            AplicarContextoAuditoria();
            return base.SaveChanges();
        }

        // Guarda todos los cambios en una sola transacción e informa los conflictos en lugar de lanzar excepciones.
        // Si algo falla no se guarda nada (SaveChanges es todo o nada).
        public ResultadoGuardado GuardarControlado()
        {
            try
            {
                SaveChanges();
                return ResultadoGuardado.Correcto;
            }
            catch (DbUpdateConcurrencyException)
            {
                return ResultadoGuardado.DatosDesactualizados;
            }
            catch (DbUpdateException ex)
            {
                // 2601 y 2627: SQL Server rechazó un valor repetido en una clave única
                SqlException errorSql = ex.InnerException as SqlException;
                if (errorSql != null && (errorSql.Number == 2601 || errorSql.Number == 2627))
                    return ResultadoGuardado.Duplicado;
                return ResultadoGuardado.Error;
            }
        }

        // Carga el usuario conectado en la conexión para que los triggers de auditoría sepan quién hizo el cambio
        private void AplicarContextoAuditoria()
        {
            if (ContextoAuditoria_DAL.NombreUsuario == null)
                return;
            object idUsuario = DBNull.Value;
            if (ContextoAuditoria_DAL.UsuarioId.HasValue)
                idUsuario = ContextoAuditoria_DAL.UsuarioId.Value;
            Database.OpenConnection();
            Database.ExecuteSqlRaw("EXEC sp_set_session_context @key = N'USU_ID', @value = @id",
                new SqlParameter("@id", idUsuario));
            Database.ExecuteSqlRaw("EXEC sp_set_session_context @key = N'USU_NOMBRE', @value = @nombre",
                new SqlParameter("@nombre", ContextoAuditoria_DAL.NombreUsuario));
        }

        protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
        {
            configurationBuilder.Properties<decimal>().HavePrecision(18, 2);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            MapearSeguridad(modelBuilder);
            MapearInventario(modelBuilder);
            MapearVentas(modelBuilder);
            MapearClientes(modelBuilder);
            MapearAbastecimiento(modelBuilder);

            // Se evita el borrado en cascada para no perder historial
            foreach (var relacion in modelBuilder.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys()))
                relacion.DeleteBehavior = DeleteBehavior.Restrict;
        }

        private void MapearSeguridad(ModelBuilder mb)
        {
            mb.Entity<EstadoUsuario_BE>(e =>
            {
                e.ToTable("T_ESTADO_USUARIO");
                e.HasKey(x => x.Id);
                e.Property(x => x.Id).HasColumnName("EUS_ID");
                e.Property(x => x.Nombre).HasColumnName("EUS_NOMBRE").HasMaxLength(50).IsRequired();
            });

            mb.Entity<Accion_BE>(e =>
            {
                e.ToTable("T_ACCION");
                e.HasKey(x => x.Id);
                e.Property(x => x.Id).HasColumnName("ACC_ID");
                e.Property(x => x.Codigo).HasColumnName("ACC_CODIGO").HasMaxLength(100).IsRequired();
                e.Property(x => x.Nombre).HasColumnName("ACC_NOMBRE").HasMaxLength(100).IsRequired();
                e.Property(x => x.Descripcion).HasColumnName("ACC_DESCRIPCION").HasMaxLength(255);
                e.HasIndex(x => x.Codigo).IsUnique();
            });

            mb.Entity<Grupo_BE>(e =>
            {
                e.ToTable("T_GRUPO");
                e.HasKey(x => x.Id);
                e.Property(x => x.Id).HasColumnName("GRU_ID");
                e.Property(x => x.Nombre).HasColumnName("GRU_NOMBRE").HasMaxLength(100).IsRequired();
                e.Property(x => x.Descripcion).HasColumnName("GRU_DESCRIPCION").HasMaxLength(255);
                e.HasIndex(x => x.Nombre).IsUnique();
                e.HasMany(x => x.Subgrupos).WithMany().UsingEntity<Dictionary<string, object>>(
                    "T_GRUPO_GRUPO",
                    r => r.HasOne<Grupo_BE>().WithMany().HasForeignKey("GRU_ID_HIJO"),
                    l => l.HasOne<Grupo_BE>().WithMany().HasForeignKey("GRU_ID_PADRE"),
                    j =>
                    {
                        j.ToTable("T_GRUPO_GRUPO", t => t.HasCheckConstraint("CK_GRUPO_GRUPO", "GRU_ID_PADRE <> GRU_ID_HIJO"));
                        j.HasKey("GRU_ID_PADRE", "GRU_ID_HIJO");
                    });
                e.HasMany(x => x.Acciones).WithMany().UsingEntity<Dictionary<string, object>>(
                    "T_GRUPO_ACCION",
                    r => r.HasOne<Accion_BE>().WithMany().HasForeignKey("ACC_ID"),
                    l => l.HasOne<Grupo_BE>().WithMany().HasForeignKey("GRU_ID"),
                    j =>
                    {
                        j.ToTable("T_GRUPO_ACCION");
                        j.HasKey("GRU_ID", "ACC_ID");
                    });
            });

            mb.Entity<Usuario_BE>(e =>
            {
                e.ToTable("T_USUARIO");
                e.HasKey(x => x.Id);
                e.Property(x => x.Id).HasColumnName("USU_ID");
                e.Property(x => x.NombreUsuario).HasColumnName("USU_NOMBRE_USUARIO").HasMaxLength(100).IsRequired();
                e.Property(x => x.Correo).HasColumnName("USU_CORREO").HasMaxLength(100).IsRequired();
                e.Property(x => x.PasswordHash).HasColumnName("USU_PASSWORD_HASH").HasMaxLength(255).IsRequired();
                e.Property(x => x.IntentosFallidos).HasColumnName("USU_INTENTOS_FALLIDOS");
                e.Property(x => x.DebeCambiarClave).HasColumnName("USU_DEBE_CAMBIAR_CLAVE");
                e.Property(x => x.FechaAlta).HasColumnName("USU_FECHA_ALTA");
                e.HasIndex(x => x.NombreUsuario).IsUnique();
                e.HasIndex(x => x.Correo).IsUnique();
                e.HasOne(x => x.EstadoUsuario).WithMany().HasForeignKey("EUS_ID").IsRequired();
                e.HasMany(x => x.Grupos).WithMany().UsingEntity<Dictionary<string, object>>(
                    "T_USUARIO_GRUPO",
                    r => r.HasOne<Grupo_BE>().WithMany().HasForeignKey("GRU_ID"),
                    l => l.HasOne<Usuario_BE>().WithMany().HasForeignKey("USU_ID"),
                    j =>
                    {
                        j.ToTable("T_USUARIO_GRUPO");
                        j.HasKey("USU_ID", "GRU_ID");
                    });
            });
        }

        private void MapearInventario(ModelBuilder mb)
        {
            mb.Entity<Categoria_BE>(e =>
            {
                e.ToTable("T_CATEGORIA");
                e.HasKey(x => x.Id);
                e.Property(x => x.Id).HasColumnName("CAT_ID");
                e.Property(x => x.Codigo).HasColumnName("CAT_CODIGO").HasMaxLength(20).IsRequired();
                e.Property(x => x.Nombre).HasColumnName("CAT_NOMBRE").HasMaxLength(100).IsRequired();
                e.Property(x => x.Descripcion).HasColumnName("CAT_DESCRIPCION").HasMaxLength(255);
                e.HasIndex(x => x.Codigo).IsUnique();
            });

            mb.Entity<EstadoProducto_BE>(e =>
            {
                e.ToTable("T_ESTADO_PRODUCTO");
                e.HasKey(x => x.Id);
                e.Property(x => x.Id).HasColumnName("EPR_ID");
                e.Property(x => x.Codigo).HasColumnName("EPR_CODIGO").HasMaxLength(30).IsRequired();
                e.Property(x => x.Nombre).HasColumnName("EPR_NOMBRE").HasMaxLength(50).IsRequired();
            });

            mb.Entity<Producto_BE>(e =>
            {
                e.ToTable("T_PRODUCTO", t => t.HasTrigger("TR_PRODUCTO_AUDITORIA"));
                e.HasKey(x => x.Id);
                e.Property(x => x.Id).HasColumnName("PRO_ID");
                e.Property(x => x.Codigo).HasColumnName("PRO_CODIGO").HasMaxLength(30).IsRequired();
                e.Property(x => x.Nombre).HasColumnName("PRO_NOMBRE").HasMaxLength(100).IsRequired();
                e.Property(x => x.Descripcion).HasColumnName("PRO_DESCRIPCION").HasMaxLength(255);
                e.Property(x => x.PrecioCostoActual).HasColumnName("PRO_PRECIO_COSTO_ACTUAL");
                e.Property(x => x.PrecioVentaActual).HasColumnName("PRO_PRECIO_VENTA_ACTUAL");
                e.HasIndex(x => x.Codigo).IsUnique();
                e.HasOne(x => x.Categoria).WithMany().HasForeignKey("CAT_ID").IsRequired();
                e.HasOne(x => x.EstadoProducto).WithMany().HasForeignKey("EPR_ID").IsRequired();
                e.HasOne(x => x.Stock).WithOne(s => s.Producto).HasForeignKey<Stock_BE>("PRO_ID").IsRequired();
            });

            mb.Entity<Stock_BE>(e =>
            {
                e.ToTable("T_STOCK");
                e.HasKey(x => x.Id);
                e.Property(x => x.Id).HasColumnName("STO_ID");
                e.Property(x => x.CantidadDisponible).HasColumnName("STO_CANTIDAD_DISPONIBLE");
                e.Property(x => x.StockMinimo).HasColumnName("STO_STOCK_MINIMO");
                e.Property(x => x.Version).HasColumnName("STO_VERSION").IsRowVersion();
            });

            mb.Entity<MovimientoStock_BE>(e =>
            {
                e.ToTable("T_MOVIMIENTO_STOCK");
                e.HasKey(x => x.Id);
                e.Property(x => x.Id).HasColumnName("MOV_ID");
                e.Property(x => x.FechaHora).HasColumnName("MOV_FECHA_HORA");
                e.Property(x => x.TipoMovimiento).HasColumnName("MOV_TIPO").HasConversion<string>().HasMaxLength(10);
                e.Property(x => x.Cantidad).HasColumnName("MOV_CANTIDAD");
                e.Property(x => x.StockResultante).HasColumnName("MOV_STOCK_RESULTANTE");
                e.HasOne(x => x.Producto).WithMany().HasForeignKey("PRO_ID").IsRequired();
                e.HasOne(x => x.DetalleRecepcion).WithOne().HasForeignKey<MovimientoStock_BE>("DRE_ID").IsRequired(false);
                e.HasOne(x => x.DetalleVenta).WithOne().HasForeignKey<MovimientoStock_BE>("DEV_ID").IsRequired(false);
            });
        }

        private void MapearVentas(ModelBuilder mb)
        {
            mb.Entity<EstadoVenta_BE>(e =>
            {
                e.ToTable("T_ESTADO_VENTA");
                e.HasKey(x => x.Id);
                e.Property(x => x.Id).HasColumnName("EVE_ID");
                e.Property(x => x.Codigo).HasColumnName("EVE_CODIGO").HasMaxLength(30).IsRequired();
                e.Property(x => x.Nombre).HasColumnName("EVE_NOMBRE").HasMaxLength(50).IsRequired();
            });

            mb.Entity<EstadoPago_BE>(e =>
            {
                e.ToTable("T_ESTADO_PAGO");
                e.HasKey(x => x.Id);
                e.Property(x => x.Id).HasColumnName("EPA_ID");
                e.Property(x => x.Codigo).HasColumnName("EPA_CODIGO").HasMaxLength(30).IsRequired();
                e.Property(x => x.Nombre).HasColumnName("EPA_NOMBRE").HasMaxLength(60).IsRequired();
            });

            mb.Entity<Venta_BE>(e =>
            {
                e.ToTable("T_VENTA");
                e.HasKey(x => x.Id);
                e.Property(x => x.Id).HasColumnName("VEN_ID");
                e.Property(x => x.NumeroVenta).HasColumnName("VEN_NUMERO").HasMaxLength(30).IsRequired();
                e.Property(x => x.Version).HasColumnName("VEN_VERSION").IsRowVersion();
                e.Property(x => x.Fecha).HasColumnName("VEN_FECHA");
                e.Property(x => x.Total).HasColumnName("VEN_TOTAL");
                e.Property(x => x.MetodoPago).HasColumnName("VEN_METODO_PAGO").HasMaxLength(30);
                e.Property(x => x.ImporteAbonado).HasColumnName("VEN_IMPORTE_ABONADO");
                e.Property(x => x.SaldoPendiente).HasColumnName("VEN_SALDO_PENDIENTE");
                e.HasIndex(x => x.NumeroVenta).IsUnique();
                e.HasOne(x => x.Cliente).WithMany().HasForeignKey("CLI_ID").IsRequired();
                e.HasOne(x => x.EstadoVenta).WithMany().HasForeignKey("EVE_ID").IsRequired();
                e.HasOne(x => x.EstadoPago).WithMany().HasForeignKey("EPA_ID").IsRequired();
                e.HasMany(x => x.Detalles).WithOne(d => d.Venta).HasForeignKey("VEN_ID").IsRequired();
                e.HasMany(x => x.Pagos).WithOne(p => p.Venta).HasForeignKey("VEN_ID").IsRequired();
            });

            mb.Entity<DetalleVenta_BE>(e =>
            {
                e.ToTable("T_DETALLE_VENTA");
                e.HasKey(x => x.Id);
                e.Property(x => x.Id).HasColumnName("DEV_ID");
                e.Property(x => x.Cantidad).HasColumnName("DEV_CANTIDAD");
                e.Property(x => x.PrecioVentaUnitario).HasColumnName("DEV_PRECIO_VENTA_UNITARIO");
                e.Property(x => x.CostoUnitario).HasColumnName("DEV_COSTO_UNITARIO");
                e.Property(x => x.Subtotal).HasColumnName("DEV_SUBTOTAL");
                e.HasOne(x => x.Producto).WithMany().HasForeignKey("PRO_ID").IsRequired();
            });
        }

        private void MapearClientes(ModelBuilder mb)
        {
            mb.Entity<Cliente_BE>(e =>
            {
                e.ToTable("T_CLIENTE");
                e.HasKey(x => x.Id);
                e.Property(x => x.Id).HasColumnName("CLI_ID");
                e.Property(x => x.Nombre).HasColumnName("CLI_NOMBRE").HasMaxLength(80).IsRequired();
                e.Property(x => x.Apellido).HasColumnName("CLI_APELLIDO").HasMaxLength(80).IsRequired();
                e.Property(x => x.Telefono).HasColumnName("CLI_TELEFONO").HasMaxLength(30);
                e.HasOne(x => x.Usuario).WithOne().HasForeignKey<Cliente_BE>("USU_ID").IsRequired();
            });

            mb.Entity<MedioPago_BE>(e =>
            {
                e.ToTable("T_MEDIO_PAGO");
                e.HasKey(x => x.Id);
                e.Property(x => x.Id).HasColumnName("MPA_ID");
                e.Property(x => x.Nombre).HasColumnName("MPA_NOMBRE").HasMaxLength(60).IsRequired();
                e.Property(x => x.Activo).HasColumnName("MPA_ACTIVO");
            });

            mb.Entity<Pago_BE>(e =>
            {
                e.ToTable("T_PAGO", t => t.HasTrigger("TR_PAGO_AUDITORIA"));
                e.HasKey(x => x.Id);
                e.Property(x => x.Id).HasColumnName("PAG_ID");
                e.Property(x => x.Fecha).HasColumnName("PAG_FECHA");
                e.Property(x => x.Importe).HasColumnName("PAG_IMPORTE");
                e.HasOne(x => x.MedioPago).WithMany().HasForeignKey("MPA_ID").IsRequired();
            });

            mb.Entity<CuentaCorriente_BE>(e =>
            {
                e.ToTable("T_CUENTA_CORRIENTE");
                e.HasKey(x => x.Id);
                e.Property(x => x.Id).HasColumnName("CCO_ID");
                e.Property(x => x.SaldoActual).HasColumnName("CCO_SALDO_ACTUAL");
                e.Property(x => x.Version).HasColumnName("CCO_VERSION").IsRowVersion();
                e.HasOne(x => x.Cliente).WithOne().HasForeignKey<CuentaCorriente_BE>("CLI_ID").IsRequired();
                e.HasMany(x => x.Movimientos).WithOne().HasForeignKey("CCO_ID").IsRequired();
            });

            mb.Entity<MovimientoCuenta_BE>(e =>
            {
                e.ToTable("T_MOVIMIENTO_CUENTA");
                e.HasKey(x => x.Id);
                e.Property(x => x.Id).HasColumnName("MCU_ID");
                e.Property(x => x.Fecha).HasColumnName("MCU_FECHA");
                e.Property(x => x.TipoMovimiento).HasColumnName("MCU_TIPO").HasMaxLength(10).IsRequired();
                e.Property(x => x.Importe).HasColumnName("MCU_IMPORTE");
                e.Property(x => x.SaldoResultante).HasColumnName("MCU_SALDO_RESULTANTE");
                e.HasOne(x => x.Venta).WithMany().HasForeignKey("VEN_ID").IsRequired(false);
                e.HasOne(x => x.Pago).WithMany().HasForeignKey("PAG_ID").IsRequired(false);
            });

            mb.Entity<Carrito_BE>(e =>
            {
                e.ToTable("T_CARRITO");
                e.HasKey(x => x.Id);
                e.Property(x => x.Id).HasColumnName("CAR_ID");
                e.Property(x => x.FechaCreacion).HasColumnName("CAR_FECHA_CREACION");
                e.Property(x => x.Total).HasColumnName("CAR_TOTAL");
                e.HasOne(x => x.Cliente).WithOne().HasForeignKey<Carrito_BE>("CLI_ID").IsRequired(false);
                e.HasMany(x => x.Items).WithOne().HasForeignKey("CAR_ID").IsRequired();
            });

            mb.Entity<ItemCarrito_BE>(e =>
            {
                e.ToTable("T_ITEM_CARRITO");
                e.HasKey(x => x.Id);
                e.Property(x => x.Id).HasColumnName("ICA_ID");
                e.Property(x => x.Cantidad).HasColumnName("ICA_CANTIDAD");
                e.Property(x => x.PrecioUnitario).HasColumnName("ICA_PRECIO_UNITARIO");
                e.Property(x => x.Subtotal).HasColumnName("ICA_SUBTOTAL");
                e.HasOne(x => x.Producto).WithMany().HasForeignKey("PRO_ID").IsRequired();
            });
        }

        private void MapearAbastecimiento(ModelBuilder mb)
        {
            mb.Entity<Proveedor_BE>(e =>
            {
                e.ToTable("T_PROVEEDOR");
                e.HasKey(x => x.Id);
                e.Property(x => x.Id).HasColumnName("PRV_ID");
                e.Property(x => x.Codigo).HasColumnName("PRV_CODIGO").HasMaxLength(20).IsRequired();
                e.Property(x => x.RazonSocial).HasColumnName("PRV_RAZON_SOCIAL").HasMaxLength(150).IsRequired();
                e.Property(x => x.Cuit).HasColumnName("PRV_CUIT").HasMaxLength(13).IsRequired();
                e.Property(x => x.Telefono).HasColumnName("PRV_TELEFONO").HasMaxLength(30);
                e.Property(x => x.CorreoElectronico).HasColumnName("PRV_CORREO").HasMaxLength(100);
                e.Property(x => x.Direccion).HasColumnName("PRV_DIRECCION").HasMaxLength(150);
                e.Property(x => x.Ciudad).HasColumnName("PRV_CIUDAD").HasMaxLength(80);
                e.Property(x => x.Provincia).HasColumnName("PRV_PROVINCIA").HasMaxLength(80);
                e.Property(x => x.NombreContacto).HasColumnName("PRV_NOMBRE_CONTACTO").HasMaxLength(100);
                e.Property(x => x.Observaciones).HasColumnName("PRV_OBSERVACIONES").HasMaxLength(500);
                e.Property(x => x.Activo).HasColumnName("PRV_ACTIVO");
                e.HasIndex(x => x.Codigo).IsUnique();
                e.HasIndex(x => x.Cuit).IsUnique();
            });

            mb.Entity<EstadoOrdenCompra_BE>(e =>
            {
                e.ToTable("T_ESTADO_ORDEN_COMPRA");
                e.HasKey(x => x.Id);
                e.Property(x => x.Id).HasColumnName("EOC_ID");
                e.Property(x => x.Codigo).HasColumnName("EOC_CODIGO").HasMaxLength(30).IsRequired();
                e.Property(x => x.Nombre).HasColumnName("EOC_NOMBRE").HasMaxLength(50).IsRequired();
            });

            mb.Entity<OrdenCompra_BE>(e =>
            {
                e.ToTable("T_ORDEN_COMPRA");
                e.HasKey(x => x.Id);
                e.Property(x => x.Id).HasColumnName("ORC_ID");
                e.Property(x => x.NumeroOrden).HasColumnName("ORC_NUMERO").HasMaxLength(30).IsRequired();
                e.Property(x => x.FechaEmision).HasColumnName("ORC_FECHA_EMISION");
                e.Property(x => x.Total).HasColumnName("ORC_TOTAL");
                e.Property(x => x.Observaciones).HasColumnName("ORC_OBSERVACIONES").HasMaxLength(500);
                e.Property(x => x.Version).HasColumnName("ORC_VERSION").IsRowVersion();
                e.HasIndex(x => x.NumeroOrden).IsUnique();
                e.HasOne(x => x.Proveedor).WithMany().HasForeignKey("PRV_ID").IsRequired();
                e.HasOne(x => x.EstadoOrdenCompra).WithMany().HasForeignKey("EOC_ID").IsRequired();
                e.HasMany(x => x.Items).WithOne().HasForeignKey("ORC_ID").IsRequired();
            });

            mb.Entity<ItemOrdenCompra_BE>(e =>
            {
                e.ToTable("T_ITEM_ORDEN_COMPRA");
                e.HasKey(x => x.Id);
                e.Property(x => x.Id).HasColumnName("IOC_ID");
                e.Property(x => x.CantidadSolicitada).HasColumnName("IOC_CANTIDAD_SOLICITADA");
                e.Property(x => x.PrecioCosto).HasColumnName("IOC_PRECIO_COSTO");
                e.Property(x => x.Subtotal).HasColumnName("IOC_SUBTOTAL");
                e.Property(x => x.CantidadRecibidaAcumulada).HasColumnName("IOC_CANTIDAD_RECIBIDA_ACUMULADA");
                e.Property(x => x.CantidadPendiente).HasColumnName("IOC_CANTIDAD_PENDIENTE");
                e.HasOne(x => x.Producto).WithMany().HasForeignKey("PRO_ID").IsRequired();
            });

            mb.Entity<RecepcionMercaderia_BE>(e =>
            {
                e.ToTable("T_RECEPCION_MERCADERIA");
                e.HasKey(x => x.Id);
                e.Property(x => x.Id).HasColumnName("REC_ID");
                e.Property(x => x.FechaRecepcion).HasColumnName("REC_FECHA_RECEPCION");
                e.Property(x => x.NumeroComprobante).HasColumnName("REC_NUMERO_COMPROBANTE").HasMaxLength(50).IsRequired();
                e.Property(x => x.Observaciones).HasColumnName("REC_OBSERVACIONES").HasMaxLength(500);
                e.HasOne(x => x.OrdenCompra).WithMany().HasForeignKey("ORC_ID").IsRequired();
                e.HasMany(x => x.Detalles).WithOne(d => d.Recepcion).HasForeignKey("REC_ID").IsRequired();
            });

            mb.Entity<DetalleRecepcion_BE>(e =>
            {
                e.ToTable("T_DETALLE_RECEPCION");
                e.HasKey(x => x.Id);
                e.Property(x => x.Id).HasColumnName("DRE_ID");
                e.Property(x => x.CantidadRecibida).HasColumnName("DRE_CANTIDAD_RECIBIDA");
                e.HasOne(x => x.ItemOrdenCompra).WithMany().HasForeignKey("IOC_ID").IsRequired();
            });
        }
    }
}
