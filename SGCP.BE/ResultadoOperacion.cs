namespace SGCP.BE
{
    public class ResultadoOperacion
    {
        public bool Exitoso { get; set; }
        public List<string> Mensajes { get; set; } = new List<string>();
        public object Dato { get; set; }

        public static ResultadoOperacion Ok(string mensaje, object dato = null)
        {
            ResultadoOperacion r = new ResultadoOperacion { Exitoso = true, Dato = dato };
            r.Mensajes.Add(mensaje);
            return r;
        }

        public static ResultadoOperacion Error(string mensaje, object dato = null)
        {
            ResultadoOperacion r = new ResultadoOperacion { Exitoso = false, Dato = dato };
            r.Mensajes.Add(mensaje);
            return r;
        }

        public static ResultadoOperacion Error(List<string> mensajes)
        {
            return new ResultadoOperacion { Exitoso = false, Mensajes = mensajes };
        }

        public string MensajeCompleto()
        {
            return string.Join(Environment.NewLine, Mensajes);
        }
    }
}
