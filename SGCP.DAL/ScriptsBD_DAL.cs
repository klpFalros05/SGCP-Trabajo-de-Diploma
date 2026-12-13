using System.Reflection;
using Microsoft.EntityFrameworkCore;

namespace SGCP.DAL
{
    // Ejecuta los scripts SQL de auditoría (tablas, triggers y procedimientos almacenados)
    public static class ScriptsBD_DAL
    {
        private static readonly string[] Scripts =
        {
            "01_auditoria_sesion.sql",
            "02_auditoria_producto.sql",
            "03_auditoria_pago.sql"
        };

        public static void EjecutarScriptsAuditoria(SGCPDbContext context)
        {
            foreach (string script in Scripts)
            {
                foreach (string lote in SepararLotes(LeerScript(script)))
                    context.Database.ExecuteSqlRaw(lote);
            }
        }

        // Actualiza una base creada con una versión anterior (el script se puede ejecutar varias veces)
        public static void EjecutarActualizacion(SGCPDbContext context)
        {
            foreach (string lote in SepararLotes(LeerScript("04_actualizacion_v3.sql")))
                context.Database.ExecuteSqlRaw(lote);
        }

        private static string LeerScript(string nombre)
        {
            using (Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(nombre))
            using (StreamReader lector = new StreamReader(stream))
                return lector.ReadToEnd();
        }

        // SQL Server no acepta "GO", por eso el script se divide en lotes
        private static List<string> SepararLotes(string script)
        {
            List<string> lotes = new List<string>();
            string actual = "";
            foreach (string linea in script.Replace("\r", "").Split('\n'))
            {
                if (linea.Trim().ToUpper() == "GO")
                {
                    if (actual.Trim() != "")
                        lotes.Add(actual);
                    actual = "";
                }
                else
                    actual += linea + Environment.NewLine;
            }
            if (actual.Trim() != "")
                lotes.Add(actual);
            return lotes;
        }
    }
}
