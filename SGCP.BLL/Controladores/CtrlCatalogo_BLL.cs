using SGCP.BE;
using SGCP.DAL;

namespace SGCP.BLL
{
    public class CtrlCatalogo_BLL
    {
        public List<Categoria> ListarCategorias()
        {
            using (SGCPDbContext context = new SGCPDbContext())
                return new RepositorioProducto_DAL(context).ListarCategorias();
        }

        public List<Producto> BuscarProductos(string texto, Categoria categoria)
        {
            using (SGCPDbContext context = new SGCPDbContext())
                return new RepositorioProducto_DAL(context).BuscarDisponibles(texto, categoria);
        }

        public Producto ObtenerProducto(int id)
        {
            using (SGCPDbContext context = new SGCPDbContext())
                return new RepositorioProducto_DAL(context).ObtenerPorId(id);
        }
    }
}
