using SGCP.BE;
using SGCP.DAL;

namespace SGCP.BLL
{
    public class CtrlCuentaCorriente_BLL
    {
        public CuentaCorriente ObtenerCuenta()
        {
            Cliente cliente = SesionActual_BLL.ObtenerInstancia().ObtenerCliente();
            using (SGCPDbContext context = new SGCPDbContext())
            {
                RepositorioCliente_DAL repo = new RepositorioCliente_DAL(context);
                CuentaCorriente cuenta = repo.ObtenerCuenta(repo.ObtenerPorUsuario(cliente.Usuario.Id));
                repo.Guardar();
                return cuenta;
            }
        }

        public decimal TotalComprado(CuentaCorriente cuenta)
        {
            return cuenta.Movimientos.Where(m => m.TipoMovimiento == "Débito").Sum(m => m.Importe);
        }

        public decimal TotalPagado(CuentaCorriente cuenta)
        {
            return cuenta.Movimientos.Where(m => m.TipoMovimiento == "Crédito").Sum(m => m.Importe);
        }
    }
}
