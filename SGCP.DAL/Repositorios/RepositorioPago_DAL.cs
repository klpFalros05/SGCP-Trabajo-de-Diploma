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

        public List<MedioPago> ListarMediosHabilitados()
        {
            return context.MediosPago.Where(m => m.Activo).ToList();
        }

        public MedioPago ObtenerMedio(int id)
        {
            return context.MediosPago.FirstOrDefault(m => m.Id == id);
        }

        public void Agregar(Pago pago)
        {
            context.Pagos.Add(pago);
        }

        public void Guardar()
        {
            context.SaveChanges();
        }
    }
}
