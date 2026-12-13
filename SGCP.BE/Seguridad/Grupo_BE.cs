namespace SGCP.BE
{
    // Compuesto del Composite: puede contener acciones y otros grupos
    public class Grupo_BE : PermisoComponente_BE
    {
        public int Id { get; set; }
        public string Descripcion { get; set; }
        public List<Accion_BE> Acciones { get; set; } = new List<Accion_BE>();
        public List<Grupo_BE> Subgrupos { get; set; } = new List<Grupo_BE>();

        public void Agregar(PermisoComponente_BE componente)
        {
            if (componente is Accion_BE accion && !Acciones.Contains(accion))
                Acciones.Add(accion);
            else if (componente is Grupo_BE grupo && !Subgrupos.Contains(grupo))
                Subgrupos.Add(grupo);
        }

        public void Quitar(PermisoComponente_BE componente)
        {
            if (componente is Accion_BE accion)
                Acciones.Remove(accion);
            else if (componente is Grupo_BE grupo)
                Subgrupos.Remove(grupo);
        }

        public List<PermisoComponente_BE> ObtenerComponentes()
        {
            List<PermisoComponente_BE> componentes = new List<PermisoComponente_BE>();
            componentes.AddRange(Acciones);
            componentes.AddRange(Subgrupos);
            return componentes;
        }

        // Indica si el grupo recibido ya forma parte de este grupo, directa o indirectamente
        public bool Contiene(Grupo_BE grupo)
        {
            foreach (Grupo_BE subgrupo in Subgrupos)
            {
                if (subgrupo.Id == grupo.Id || subgrupo.Contiene(grupo))
                    return true;
            }
            return false;
        }

        public override List<Accion_BE> ObtenerAcciones()
        {
            List<Accion_BE> acciones = new List<Accion_BE>();
            foreach (PermisoComponente_BE componente in ObtenerComponentes())
            {
                foreach (Accion_BE accion in componente.ObtenerAcciones())
                {
                    if (!acciones.Any(a => a.Codigo == accion.Codigo))
                        acciones.Add(accion);
                }
            }
            return acciones;
        }

        public override bool TieneAccion(string codigo)
        {
            return ObtenerComponentes().Any(c => c.TieneAccion(codigo));
        }

        public override bool EsCompuesto()
        {
            return true;
        }

        public override string ToString()
        {
            return Nombre;
        }
    }
}
