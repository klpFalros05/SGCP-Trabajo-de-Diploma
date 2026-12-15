using SGCP.BE;
using SGCP.DAL;

namespace SGCP.BLL
{
    public class CtrlProducto_BLL
    {
        public List<Producto_BE> ListarProductos(string texto)
        {
            using (SGCPDbContext context = new SGCPDbContext())
                return new RepositorioProducto_DAL(context).Listar(texto);
        }

        public List<Producto_BE> ListarProductosActivos()
        {
            using (SGCPDbContext context = new SGCPDbContext())
                return new RepositorioProducto_DAL(context).ListarActivos();
        }

        public List<Categoria_BE> ListarCategorias()
        {
            using (SGCPDbContext context = new SGCPDbContext())
                return new RepositorioProducto_DAL(context).ListarCategorias();
        }

        private List<string> Validar(Producto_BE datos, int stockDisponible, int stockMinimo)
        {
            List<string> errores = new List<string>();
            if (string.IsNullOrWhiteSpace(datos.Codigo)) errores.Add("Ingrese el código.");
            if (string.IsNullOrWhiteSpace(datos.Nombre)) errores.Add("Ingrese el nombre.");
            if (datos.Categoria == null) errores.Add("Seleccione una categoría.");
            if (datos.PrecioCostoActual <= 0) errores.Add("El precio de costo debe ser mayor a cero.");
            if (datos.PrecioVentaActual <= 0) errores.Add("El precio de venta debe ser mayor a cero.");
            if (stockDisponible < 0) errores.Add("El stock no puede ser negativo.");
            if (stockMinimo < 0) errores.Add("El stock mínimo no puede ser negativo.");
            return errores;
        }

        public ResultadoOperacion Registrar(Producto_BE datos, int stockInicial, int stockMinimo)
        {
            if (!SesionActual_BLL.ObtenerInstancia().TienePermiso("PRO_AGREGAR"))
                return ResultadoOperacion.Error("No tiene permiso para agregar productos.");
            List<string> errores = Validar(datos, stockInicial, stockMinimo);
            if (errores.Count > 0)
                return ResultadoOperacion.Error(errores);

            using (SGCPDbContext context = new SGCPDbContext())
            {
                RepositorioProducto_DAL repo = new RepositorioProducto_DAL(context);
                if (repo.ExisteCodigo(datos.Codigo.Trim(), 0))
                    return ResultadoOperacion.Error("Ya existe un producto con el código " + datos.Codigo + ".");

                Producto_BE producto = new Producto_BE
                {
                    Codigo = datos.Codigo.Trim(),
                    Nombre = datos.Nombre.Trim(),
                    Descripcion = datos.Descripcion,
                    PrecioCostoActual = datos.PrecioCostoActual,
                    PrecioVentaActual = datos.PrecioVentaActual,
                    Categoria = repo.ObtenerCategoria(datos.Categoria.Id),
                    EstadoProducto = repo.ObtenerEstado("ACTIVO")
                };
                producto.Stock = new Stock_BE { Producto = producto, CantidadDisponible = stockInicial, StockMinimo = stockMinimo };
                repo.Agregar(producto);
                repo.Guardar();
                return ResultadoOperacion.Ok("El producto fue registrado correctamente.");
            }
        }

        public ResultadoOperacion Modificar(Producto_BE datos, int stockMinimo)
        {
            if (!SesionActual_BLL.ObtenerInstancia().TienePermiso("PRO_MODIFICAR"))
                return ResultadoOperacion.Error("No tiene permiso para modificar productos.");
            List<string> errores = Validar(datos, 0, stockMinimo);
            if (errores.Count > 0)
                return ResultadoOperacion.Error(errores);

            using (SGCPDbContext context = new SGCPDbContext())
            {
                RepositorioProducto_DAL repo = new RepositorioProducto_DAL(context);
                Producto_BE producto = repo.ObtenerPorId(datos.Id);
                if (producto == null)
                    return ResultadoOperacion.Error("El producto no existe.");
                if (repo.ExisteCodigo(datos.Codigo.Trim(), datos.Id))
                    return ResultadoOperacion.Error("Ya existe otro producto con el código " + datos.Codigo + ".");

                producto.Codigo = datos.Codigo.Trim();
                producto.Nombre = datos.Nombre.Trim();
                producto.Descripcion = datos.Descripcion;
                producto.PrecioCostoActual = datos.PrecioCostoActual;
                producto.PrecioVentaActual = datos.PrecioVentaActual;
                producto.Categoria = repo.ObtenerCategoria(datos.Categoria.Id);
                producto.Stock.StockMinimo = stockMinimo;
                ResultadoGuardado guardado = repo.GuardarControlado();
                if (guardado == ResultadoGuardado.DatosDesactualizados)
                    return ResultadoOperacion.Error("El stock del producto cambió mientras lo editaba (por una venta o una recepción)." + Environment.NewLine + "Vuelva a seleccionarlo e intente nuevamente.");
                if (guardado != ResultadoGuardado.Correcto)
                    return ResultadoOperacion.Error("No fue posible guardar los cambios.");
                return ResultadoOperacion.Ok("Los cambios fueron guardados correctamente.");
            }
        }

        public ResultadoOperacion CambiarEstado(int idProducto, bool activar)
        {
            if (!SesionActual_BLL.ObtenerInstancia().TienePermiso("PRO_BAJA"))
                return ResultadoOperacion.Error("No tiene permiso para dar de baja o reactivar productos.");
            using (SGCPDbContext context = new SGCPDbContext())
            {
                RepositorioProducto_DAL repo = new RepositorioProducto_DAL(context);
                Producto_BE producto = repo.ObtenerPorId(idProducto);
                if (producto == null)
                    return ResultadoOperacion.Error("El producto no existe.");
                producto.EstadoProducto = repo.ObtenerEstado(activar ? "ACTIVO" : "INACTIVO");
                repo.Guardar();
                return ResultadoOperacion.Ok(activar ? "El producto fue activado." : "El producto fue desactivado. Su historial se conserva.");
            }
        }
    }
}
