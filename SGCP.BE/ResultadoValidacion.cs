namespace SGCP.BE
{
    public class ResultadoValidacion
    {
        private List<string> errores = new List<string>();

        public void AgregarError(string mensaje)
        {
            errores.Add(mensaje);
        }

        public bool EsValido()
        {
            return errores.Count == 0;
        }

        public List<string> ObtenerErrores()
        {
            return errores;
        }
    }
}
