using SGCP.BE;
using SGCP.DAL;

namespace SGCP.BLL
{
    public class CtrlMovimientoStock_BLL
    {
        public List<MovimientoStock> Consultar(Producto producto, string tipo, DateTime desde, DateTime hasta)
        {
            using (SGCPDbContext context = new SGCPDbContext())
                return new RepositorioMovimientoStock_DAL(context).Consultar(producto, tipo, desde, hasta);
        }
    }
}
