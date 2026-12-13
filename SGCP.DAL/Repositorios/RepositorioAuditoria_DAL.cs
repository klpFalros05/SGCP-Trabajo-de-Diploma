using System.Data;
using System.Data.Common;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using SGCP.BE;

namespace SGCP.DAL
{
    // La auditoría se guarda con triggers y se consulta con procedimientos almacenados
    public class RepositorioAuditoria_DAL
    {
        private SGCPDbContext context;

        public RepositorioAuditoria_DAL(SGCPDbContext context)
        {
            this.context = context;
        }

        public void RegistrarSesion(AuditoriaSesion_BE registro)
        {
            object idUsuario = DBNull.Value;
            if (registro.Usuario != null)
                idUsuario = registro.Usuario.Id;
            context.Database.ExecuteSqlRaw(
                "INSERT INTO T_AUDITORIA_SESION (USU_ID, ASE_NOMBRE_USUARIO, ASE_TIPO, ASE_FECHA_HORA, ASE_EQUIPO) VALUES (@usuario, @nombre, @tipo, @fecha, @equipo)",
                new SqlParameter("@usuario", idUsuario),
                new SqlParameter("@nombre", registro.NombreUsuario),
                new SqlParameter("@tipo", registro.Tipo),
                new SqlParameter("@fecha", registro.FechaHora),
                new SqlParameter("@equipo", registro.Equipo));
        }

        public List<AuditoriaSesion_BE> ConsultarSesiones(FiltroAuditoria_BE filtro)
        {
            List<AuditoriaSesion_BE> lista = new List<AuditoriaSesion_BE>();
            using (DbCommand comando = CrearProcedimiento("SP_AUDITORIA_SESION_CONSULTAR"))
            {
                AgregarParametro(comando, "@FechaDesde", filtro.FechaDesde.Date);
                AgregarParametro(comando, "@FechaHasta", filtro.FechaHasta.Date);
                AgregarParametro(comando, "@NombreUsuario", Vacio(filtro.NombreUsuario));
                AgregarParametro(comando, "@Tipo", Vacio(filtro.TipoOperacion));
                using (DbDataReader lector = comando.ExecuteReader())
                {
                    while (lector.Read())
                    {
                        lista.Add(new AuditoriaSesion_BE
                        {
                            Id = lector.GetInt32(lector.GetOrdinal("ASE_ID")),
                            NombreUsuario = lector.GetString(lector.GetOrdinal("ASE_NOMBRE_USUARIO")),
                            Tipo = lector.GetString(lector.GetOrdinal("ASE_TIPO")),
                            FechaHora = lector.GetDateTime(lector.GetOrdinal("ASE_FECHA_HORA")),
                            Equipo = lector.GetString(lector.GetOrdinal("ASE_EQUIPO"))
                        });
                    }
                }
            }
            return lista;
        }

        public List<AuditoriaProducto_BE> ConsultarProductos(FiltroAuditoria_BE filtro)
        {
            List<AuditoriaProducto_BE> lista = new List<AuditoriaProducto_BE>();
            using (DbCommand comando = CrearProcedimiento("SP_AUDITORIA_PRODUCTO_CONSULTAR"))
            {
                AgregarParametro(comando, "@FechaDesde", filtro.FechaDesde.Date);
                AgregarParametro(comando, "@FechaHasta", filtro.FechaHasta.Date);
                AgregarParametro(comando, "@ProId", filtro.IdProducto);
                AgregarParametro(comando, "@NombreUsuario", Vacio(filtro.NombreUsuario));
                AgregarParametro(comando, "@Operacion", Vacio(filtro.TipoOperacion));
                using (DbDataReader lector = comando.ExecuteReader())
                {
                    while (lector.Read())
                    {
                        lista.Add(new AuditoriaProducto_BE
                        {
                            Id = (int)lector["APR_ID"],
                            IdProducto = (int)lector["PRO_ID"],
                            Codigo = Texto(lector["CODIGO"]),
                            Operacion = Texto(lector["APR_OPERACION"]),
                            FechaHora = (DateTime)lector["APR_FECHA_HORA"],
                            NombreUsuario = Texto(lector["APR_NOMBRE_USUARIO"]),
                            Equipo = Texto(lector["APR_EQUIPO"]),
                            NombreAnterior = Texto(lector["APR_NOMBRE_ANTERIOR"]),
                            NombreNuevo = Texto(lector["APR_NOMBRE_NUEVO"]),
                            DescripcionAnterior = Texto(lector["APR_DESCRIPCION_ANTERIOR"]),
                            DescripcionNueva = Texto(lector["APR_DESCRIPCION_NUEVA"]),
                            CategoriaAnterior = Texto(lector["CATEGORIA_ANTERIOR"]),
                            CategoriaNueva = Texto(lector["CATEGORIA_NUEVA"]),
                            EstadoAnterior = Texto(lector["ESTADO_ANTERIOR"]),
                            EstadoNuevo = Texto(lector["ESTADO_NUEVO"]),
                            CostoAnterior = Importe(lector["APR_COSTO_ANTERIOR"]),
                            CostoNuevo = Importe(lector["APR_COSTO_NUEVO"]),
                            PrecioVentaAnterior = Importe(lector["APR_VENTA_ANTERIOR"]),
                            PrecioVentaNuevo = Importe(lector["APR_VENTA_NUEVO"])
                        });
                    }
                }
            }
            return lista;
        }

        public List<AuditoriaPago_BE> ConsultarPagos(FiltroAuditoria_BE filtro)
        {
            List<AuditoriaPago_BE> lista = new List<AuditoriaPago_BE>();
            using (DbCommand comando = CrearProcedimiento("SP_AUDITORIA_PAGO_CONSULTAR"))
            {
                AgregarParametro(comando, "@FechaDesde", filtro.FechaDesde.Date);
                AgregarParametro(comando, "@FechaHasta", filtro.FechaHasta.Date);
                AgregarParametro(comando, "@NumeroVenta", Vacio(filtro.NumeroVenta));
                AgregarParametro(comando, "@NombreUsuario", Vacio(filtro.NombreUsuario));
                AgregarParametro(comando, "@Operacion", Vacio(filtro.TipoOperacion));
                using (DbDataReader lector = comando.ExecuteReader())
                {
                    while (lector.Read())
                    {
                        lista.Add(new AuditoriaPago_BE
                        {
                            Id = (int)lector["APA_ID"],
                            IdPago = (int)lector["PAG_ID"],
                            NumeroVenta = Texto(lector["VEN_NUMERO"]),
                            Operacion = Texto(lector["APA_OPERACION"]),
                            FechaHora = (DateTime)lector["APA_FECHA_HORA"],
                            NombreUsuario = Texto(lector["APA_NOMBRE_USUARIO"]),
                            Equipo = Texto(lector["APA_EQUIPO"]),
                            MedioPagoAnterior = Texto(lector["MEDIO_ANTERIOR"]),
                            MedioPagoNuevo = Texto(lector["MEDIO_NUEVO"]),
                            FechaAnterior = lector["APA_FECHA_ANTERIOR"] == DBNull.Value ? null : (DateTime?)lector["APA_FECHA_ANTERIOR"],
                            FechaNueva = lector["APA_FECHA_NUEVA"] == DBNull.Value ? null : (DateTime?)lector["APA_FECHA_NUEVA"],
                            ImporteAnterior = Importe(lector["APA_IMPORTE_ANTERIOR"]),
                            ImporteNuevo = Importe(lector["APA_IMPORTE_NUEVO"])
                        });
                    }
                }
            }
            return lista;
        }

        private DbCommand CrearProcedimiento(string nombre)
        {
            DbConnection conexion = context.Database.GetDbConnection();
            if (conexion.State != ConnectionState.Open)
                conexion.Open();
            DbCommand comando = conexion.CreateCommand();
            comando.CommandText = nombre;
            comando.CommandType = CommandType.StoredProcedure;
            return comando;
        }

        private void AgregarParametro(DbCommand comando, string nombre, object valor)
        {
            comando.Parameters.Add(new SqlParameter(nombre, valor ?? DBNull.Value));
        }

        private object Vacio(string texto)
        {
            return string.IsNullOrWhiteSpace(texto) ? DBNull.Value : texto.Trim();
        }

        private string Texto(object valor)
        {
            return valor == DBNull.Value ? null : valor.ToString();
        }

        private decimal? Importe(object valor)
        {
            return valor == DBNull.Value ? null : (decimal?)Convert.ToDecimal(valor);
        }
    }
}
