using System.Net;
using System.Net.Mail;

namespace SGCP.BLL
{
    // Envía correos con los datos de correo.txt. Si el archivo no existe, guarda el mensaje
    // en la carpeta CorreosEnviados (modo de prueba, útil para la demostración)
    public class ServicioCorreo_BLL
    {
        public string EnviarClaveTemporal(string destinatario, string nombreUsuario, string claveTemporal)
        {
            string asunto = "SGCP - Recuperación de clave";
            string cuerpo = "Hola " + nombreUsuario + "," + Environment.NewLine + Environment.NewLine +
                "Tu clave temporal para ingresar al SGCP es: " + claveTemporal + Environment.NewLine +
                "Al iniciar sesión el sistema te pedirá que la cambies." + Environment.NewLine + Environment.NewLine +
                "Si no pediste este cambio, avisá al administrador.";
            return Enviar(destinatario, asunto, cuerpo);
        }

        // Devuelve dónde quedó el mensaje: "correo" o la ruta del archivo de prueba
        private string Enviar(string destinatario, string asunto, string cuerpo)
        {
            Dictionary<string, string> config = LeerConfiguracion();
            if (!config.ContainsKey("Servidor") || config["Servidor"] == "")
                return GuardarEnArchivo(destinatario, asunto, cuerpo);

            using (SmtpClient cliente = new SmtpClient(config["Servidor"], int.Parse(config["Puerto"])))
            {
                cliente.EnableSsl = config.ContainsKey("SSL") && config["SSL"].ToLower() == "si";
                cliente.Credentials = new NetworkCredential(config["Usuario"], config["Clave"]);
                using (MailMessage mensaje = new MailMessage(config["Remitente"], destinatario, asunto, cuerpo))
                    cliente.Send(mensaje);
            }
            return "correo";
        }

        private Dictionary<string, string> LeerConfiguracion()
        {
            Dictionary<string, string> config = new Dictionary<string, string>();
            string ruta = Path.Combine(AppContext.BaseDirectory, "correo.txt");
            if (!File.Exists(ruta))
                return config;
            foreach (string linea in File.ReadAllLines(ruta))
            {
                int posicion = linea.IndexOf('=');
                if (posicion > 0 && !linea.StartsWith("#"))
                    config[linea.Substring(0, posicion).Trim()] = linea.Substring(posicion + 1).Trim();
            }
            return config;
        }

        private string GuardarEnArchivo(string destinatario, string asunto, string cuerpo)
        {
            string carpeta = Path.Combine(AppContext.BaseDirectory, "CorreosEnviados");
            Directory.CreateDirectory(carpeta);
            string archivo = Path.Combine(carpeta, DateTime.Now.ToString("yyyyMMdd_HHmmss") + "_" + destinatario.Replace("@", "_") + ".txt");
            File.WriteAllText(archivo, "Para: " + destinatario + Environment.NewLine + "Asunto: " + asunto + Environment.NewLine + Environment.NewLine + cuerpo);
            return archivo;
        }
    }
}
