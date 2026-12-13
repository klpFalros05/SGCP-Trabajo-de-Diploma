using SGCP.BE;
using SGCP.DAL;

namespace SGCP.BLL
{
    public class CtrlMovimientoStock_BLL
    {
        public List<MovimientoStock_BE> Consultar(Producto_BE producto, string tipo, DateTime desde, DateTime hasta)
        {
            using (SGCPDbContext context = new SGCPDbContext())
                return new RepositorioMovimientoStock_DAL(context).Consultar(producto, tipo, desde, hasta);
        }
    }
}
