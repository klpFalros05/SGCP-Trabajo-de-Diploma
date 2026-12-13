using SGCP.BE;

namespace SGCP.DAL
{
    public class RepositorioMedioPago_DAL
    {
        private SGCPDbContext context;

        public RepositorioMedioPago_DAL(SGCPDbContext context)
        {
            this.context = context;
        }

        public List<MedioPago_BE> Listar()
        {
            return context.MediosPago.OrderBy(m => m.Nombre).ToList();
        }

        public MedioPago_BE ObtenerPorId(int id)
        {
            return context.MediosPago.FirstOrDefault(m => m.Id == id);
        }

        public bool ExisteNombre(string nombre, int idExcluir)
        {
            return context.MediosPago.Any(m => m.Nombre == nombre && m.Id != idExcluir);
        }

        public void Agregar(MedioPago_BE medio)
        {
            context.MediosPago.Add(medio);
        }

        public void Guardar()
        {
            context.SaveChanges();
        }
    }
}
