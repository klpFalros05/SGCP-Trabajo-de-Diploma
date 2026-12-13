using SGCP.BE;

namespace SGCP.DAL
{
    public class RepositorioPago_DAL
    {
        private SGCPDbContext context;

        public RepositorioPago_DAL(SGCPDbContext context)
        {
            this.context = context;
        }

        public List<MedioPago_BE> ListarMediosHabilitados()
        {
            return context.MediosPago.Where(m => m.Activo).ToList();
        }

        public MedioPago_BE ObtenerMedio(int id)
        {
            return context.MediosPago.FirstOrDefault(m => m.Id == id);
        }

        public void Agregar(Pago_BE pago)
        {
            context.Pagos.Add(pago);
        }

        public ResultadoGuardado Guardar()
        {
            return context.GuardarControlado();
        }
    }
}
