using SGCP.BE;
using SGCP.DAL;

namespace SGCP.BLL
{
    public class CtrlCategoria_BLL
    {
        public List<Categoria_BE> Listar()
        {
            using (SGCPDbContext context = new SGCPDbContext())
                return new RepositorioCategoria_DAL(context).Listar();
        }

        public ResultadoOperacion Guardar(Categoria_BE datos)
        {
            string permiso = datos.Id == 0 ? "CTG_AGREGAR" : "CTG_MODIFICAR";
            if (!SesionActual_BLL.ObtenerInstancia().TienePermiso(permiso))
                return ResultadoOperacion.Error(datos.Id == 0 ? "No tiene permiso para agregar categorías." : "No tiene permiso para modificar categorías.");
            List<string> errores = new List<string>();
            if (string.IsNullOrWhiteSpace(datos.Codigo)) errores.Add("Ingrese el código.");
            if (string.IsNullOrWhiteSpace(datos.Nombre)) errores.Add("Ingrese el nombre.");
            if (errores.Count > 0)
                return ResultadoOperacion.Error(errores);

            using (SGCPDbContext context = new SGCPDbContext())
            {
                RepositorioCategoria_DAL repo = new RepositorioCategoria_DAL(context);
                if (repo.ExisteCodigo(datos.Codigo.Trim(), datos.Id))
                    return ResultadoOperacion.Error("Ya existe una categoría con el código " + datos.Codigo.Trim() + ".");
                Categoria_BE categoria = datos.Id == 0 ? new Categoria_BE() : repo.ObtenerPorId(datos.Id);
                if (categoria == null)
                    return ResultadoOperacion.Error("La categoría no existe.");
                categoria.Codigo = datos.Codigo.Trim().ToUpper();
                categoria.Nombre = datos.Nombre.Trim();
                categoria.Descripcion = datos.Descripcion;
                if (datos.Id == 0)
                    repo.Agregar(categoria);
                repo.Guardar();
                return ResultadoOperacion.Ok("La categoría fue guardada correctamente.");
            }
        }

        public ResultadoOperacion Eliminar(int idCategoria)
        {
            if (!SesionActual_BLL.ObtenerInstancia().TienePermiso("CTG_ELIMINAR"))
                return ResultadoOperacion.Error("No tiene permiso para eliminar categorías.");
            using (SGCPDbContext context = new SGCPDbContext())
            {
                RepositorioCategoria_DAL repo = new RepositorioCategoria_DAL(context);
                Categoria_BE categoria = repo.ObtenerPorId(idCategoria);
                if (categoria == null)
                    return ResultadoOperacion.Error("La categoría no existe.");
                if (repo.TieneProductos(idCategoria))
                    return ResultadoOperacion.Error("No se puede eliminar: la categoría tiene productos asociados.");
                repo.Eliminar(categoria);
                repo.Guardar();
                return ResultadoOperacion.Ok("La categoría fue eliminada.");
            }
        }
    }
}
