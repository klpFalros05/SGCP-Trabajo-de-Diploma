using SGCP.BE;
using SGCP.DAL;

namespace SGCP.BLL
{
    public class CtrlCuentaCorriente_BLL
    {
        public CuentaCorriente_BE ObtenerCuenta()
        {
            Cliente_BE cliente = SesionActual_BLL.ObtenerInstancia().ObtenerCliente();
            using (SGCPDbContext context = new SGCPDbContext())
            {
                RepositorioCliente_DAL repo = new RepositorioCliente_DAL(context);
                CuentaCorriente_BE cuenta = repo.ObtenerCuenta(repo.ObtenerPorUsuario(cliente.Usuario.Id));
                repo.Guardar();
                return cuenta;
            }
        }

        public decimal TotalComprado(CuentaCorriente_BE cuenta)
        {
            return cuenta.Movimientos.Where(m => m.TipoMovimiento == "Débito").Sum(m => m.Importe);
        }

        public decimal TotalPagado(CuentaCorriente_BE cuenta)
        {
            return cuenta.Movimientos.Where(m => m.TipoMovimiento == "Crédito").Sum(m => m.Importe);
        }
    }
}
