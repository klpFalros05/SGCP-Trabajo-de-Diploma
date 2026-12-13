using System.Data;
using System.Data.Common;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using SGCP.BE;

namespace SGCP.DAL
{
    public class RepositorioResguardo_DAL
    {
        private SGCPDbContext context;

        public RepositorioResguardo_DAL(SGCPDbContext context)
        {
            this.context = context;
        }

        public string ObtenerNombreBase()
        {
            return context.Database.GetDbConnection().Database;
        }

        // Resguardo completo con verificación del archivo generado
        public void RealizarResguardoCompleto(string archivo)
        {
            context.Database.SetCommandTimeout(600);
            context.Database.ExecuteSqlRaw(
                "DECLARE @base SYSNAME = DB_NAME(); " +
                "BACKUP DATABASE @base TO DISK = @archivo WITH INIT, CHECKSUM, NAME = N'SGCP - Resguardo completo'; " +
                "RESTORE VERIFYONLY FROM DISK = @archivo WITH CHECKSUM;",
                new SqlParameter("@archivo", archivo));
        }

        public string ObtenerCarpetaPredeterminada()
        {
            using (DbCommand comando = CrearComando("SELECT CAST(SERVERPROPERTY('InstanceDefaultBackupPath') AS NVARCHAR(260))"))
            {
                object valor = comando.ExecuteScalar();
                return valor == null || valor == DBNull.Value ? "" : valor.ToString();
            }
        }

        public List<Resguardo_BE> ListarResguardos()
        {
            List<Resguardo_BE> lista = new List<Resguardo_BE>();
            string sql =
                "SELECT TOP 100 b.backup_start_date, b.backup_finish_date, b.type, m.physical_device_name, b.backup_size, b.user_name " +
                "FROM msdb.dbo.backupset b JOIN msdb.dbo.backupmediafamily m ON b.media_set_id = m.media_set_id " +
                "WHERE b.database_name = DB_NAME() ORDER BY b.backup_start_date DESC";
            using (DbCommand comando = CrearComando(sql))
            using (DbDataReader lector = comando.ExecuteReader())
            {
                while (lector.Read())
                {
                    string tipo = lector["type"].ToString();
                    lista.Add(new Resguardo_BE
                    {
                        FechaInicio = (DateTime)lector["backup_start_date"],
                        FechaFin = (DateTime)lector["backup_finish_date"],
                        Tipo = tipo == "D" ? "Completo" : tipo == "I" ? "Diferencial" : tipo == "L" ? "Registro de transacciones" : tipo,
                        Archivo = lector["physical_device_name"].ToString(),
                        TamanioMB = Math.Round(Convert.ToDecimal(lector["backup_size"]) / 1024m / 1024m, 2),
                        Usuario = lector["user_name"].ToString()
                    });
                }
            }
            return lista;
        }

        private DbCommand CrearComando(string sql)
        {
            DbConnection conexion = context.Database.GetDbConnection();
            if (conexion.State != ConnectionState.Open)
                conexion.Open();
            DbCommand comando = conexion.CreateCommand();
            comando.CommandText = sql;
            return comando;
        }
    }
}
