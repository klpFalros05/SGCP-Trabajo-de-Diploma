using SGCP.BE;
using SGCP.DAL;

namespace SGCP.BLL
{
    public class CtrlVenta_BLL
    {
        public List<Venta> ConsultarVentas(DateTime desde, DateTime hasta, EstadoVenta estado)
        {
            using (SGCPDbContext context = new SGCPDbContext())
                return new RepositorioVenta_DAL(context).Consultar(desde, hasta, estado);
        }

        public List<EstadoVenta> ListarEstados()
        {
            using (SGCPDbContext context = new SGCPDbContext())
                return new RepositorioVenta_DAL(context).ListarEstadosVenta();
        }
    }
}
