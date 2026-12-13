using SGCP.BE;
using SGCP.DAL;

namespace SGCP.BLL
{
    public class CtrlCompra_BLL
    {
        private Cliente_BE ClienteActual()
        {
            return SesionActual_BLL.ObtenerInstancia().ObtenerCliente();
        }

        public List<Venta_BE> ListarMisCompras(DateTime desde, DateTime hasta, EstadoPago_BE estado)
        {
            using (SGCPDbContext context = new SGCPDbContext())
                return new RepositorioVenta_DAL(context).ListarPorCliente(ClienteActual(), desde, hasta, estado);
        }

        public List<EstadoPago_BE> ListarEstadosPago()
        {
            using (SGCPDbContext context = new SGCPDbContext())
                return new RepositorioVenta_DAL(context).ListarEstadosPago();
        }

        public Venta_BE ObtenerCompra(string numeroVenta)
        {
            using (SGCPDbContext context = new SGCPDbContext())
            {
                Venta_BE venta = new RepositorioVenta_DAL(context).ObtenerPorNumero(numeroVenta);
                if (venta == null || venta.Cliente.Id != ClienteActual().Id)
                    return null;
                return venta;
            }
        }

        public List<MedioPago_BE> ListarMediosPago()
        {
            using (SGCPDbContext context = new SGCPDbContext())
                return new RepositorioPago_DAL(context).ListarMediosHabilitados();
        }

        public ResultadoOperacion RegistrarPago(string numeroVenta, MedioPago_BE medioPago, decimal importe, DateTime fecha)
        {
            if (!SesionActual_BLL.ObtenerInstancia().TienePermiso("PAG_REGISTRAR"))
                return ResultadoOperacion.Error("No tiene permiso para registrar pagos.");
            if (medioPago == null)
                return ResultadoOperacion.Error("Seleccione un medio de pago.");
            if (fecha.Date > DateTime.Today)
                return ResultadoOperacion.Error("La fecha del pago no puede ser posterior a hoy.");

            using (SGCPDbContext context = new SGCPDbContext())
            {
                RepositorioVenta_DAL repoVentas = new RepositorioVenta_DAL(context);
                RepositorioPago_DAL repoPagos = new RepositorioPago_DAL(context);
                RepositorioCliente_DAL repoClientes = new RepositorioCliente_DAL(context);

                Venta_BE venta = repoVentas.ObtenerPorNumero(numeroVenta);
                if (venta == null || venta.Cliente.Id != ClienteActual().Id)
                    return ResultadoOperacion.Error("La compra no existe.");
                if (venta.SaldoPendiente <= 0)
                    return ResultadoOperacion.Error("La compra ya se encuentra pagada.");

                MedioPago_BE medio = repoPagos.ObtenerMedio(medioPago.Id);
                if (medio == null || !medio.EstaHabilitado())
                    return ResultadoOperacion.Error("El medio de pago no está habilitado.");

                Pago_BE pago = new Pago_BE { Venta = venta, MedioPago = medio, Fecha = fecha.Date == DateTime.Today ? DateTime.Now : fecha, Importe = importe };
                if (!pago.EsValido(venta.SaldoPendiente))
                    return ResultadoOperacion.Error("El importe debe ser mayor a cero y no puede superar el saldo pendiente (" + venta.SaldoPendiente.ToString("C2") + ").");

                venta.Pagos.Add(pago);
                venta.AplicarPago(importe);
                venta.MetodoPago = medio.Nombre;
                if (venta.SaldoPendiente == 0)
                    venta.ActualizarEstadoPago(repoVentas.ObtenerEstadoPago("PAGADA"));
                else
                    venta.ActualizarEstadoPago(repoVentas.ObtenerEstadoPago("PARCIAL"));

                CuentaCorriente_BE cuenta = repoClientes.ObtenerCuenta(venta.Cliente);
                cuenta.RegistrarCredito(pago);

                repoPagos.Agregar(pago);
                ResultadoGuardado guardado = repoPagos.Guardar();
                if (guardado == ResultadoGuardado.DatosDesactualizados)
                    return ResultadoOperacion.Error("Se registró otro pago sobre esta compra o tu cuenta corriente cambió mientras pagabas." + Environment.NewLine + "No se registró el pago: volvé a consultar el saldo e intentá nuevamente.");
                if (guardado != ResultadoGuardado.Correcto)
                    return ResultadoOperacion.Error("No fue posible registrar el pago. No se guardó ningún cambio.");
                return ResultadoOperacion.Ok("Pago registrado correctamente." + Environment.NewLine +
                    "Estado de la compra: " + venta.EstadoPago.Nombre + Environment.NewLine +
                    "Saldo pendiente: " + venta.SaldoPendiente.ToString("C2"));
            }
        }
    }
}
