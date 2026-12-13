using SGCP.BE;
using SGCP.DAL;

namespace SGCP.BLL
{
    public class AuthenticationService_BLL
    {
        public const string MensajeCredenciales = "Usuario o contraseña incorrectos.";

        public ResultadoOperacion Login(string nombreUsuario, string password)
        {
            if (string.IsNullOrWhiteSpace(nombreUsuario) || string.IsNullOrWhiteSpace(password))
                return ResultadoOperacion.Error("Ingrese usuario y contraseña.");

            using (SGCPDbContext context = new SGCPDbContext())
            {
                RepositorioUsuario_DAL repoUsuarios = new RepositorioUsuario_DAL(context);
                RepositorioAuditoria_DAL repoAuditoria = new RepositorioAuditoria_DAL(context);
                Usuario_BE usuario = repoUsuarios.ObtenerPorNombreOCorreo(nombreUsuario.Trim());

                if (usuario == null)
                {
                    repoAuditoria.RegistrarSesion(new AuditoriaSesion_BE(null, nombreUsuario.Trim(), "LOGIN_FALLIDO"));
                    return ResultadoOperacion.Error(MensajeCredenciales);
                }
                if (!usuario.EstaActivo())
                {
                    repoAuditoria.RegistrarSesion(new AuditoriaSesion_BE(usuario, usuario.NombreUsuario, "LOGIN_RECHAZADO"));
                    if (usuario.EstadoUsuario.Nombre == "Bloqueado")
                        return ResultadoOperacion.Error("El usuario está bloqueado por intentos fallidos." + Environment.NewLine + "Use \"¿Olvidaste tu contraseña?\" o contacte al administrador.");
                    return ResultadoOperacion.Error("El usuario está inactivo. Contacte al administrador.");
                }
                if (!Encriptador_BLL.Verificar(password, usuario.PasswordHash))
                {
                    if (usuario.RegistrarIntentoFallido())
                        usuario.EstadoUsuario = repoUsuarios.ObtenerEstado("Bloqueado");
                    repoUsuarios.Guardar();
                    repoAuditoria.RegistrarSesion(new AuditoriaSesion_BE(usuario, usuario.NombreUsuario, "LOGIN_FALLIDO"));
                    if (!usuario.EstaActivo())
                        return ResultadoOperacion.Error("Usuario bloqueado: se superaron los " + Usuario_BE.MaximoIntentos + " intentos permitidos.");
                    return ResultadoOperacion.Error(MensajeCredenciales);
                }

                usuario.ReiniciarIntentos();
                // Si la clave estaba guardada con SHA-256 (versión anterior), se migra a BCrypt
                if (Encriptador_BLL.NecesitaActualizarse(usuario.PasswordHash))
                    usuario.ActualizarHash(Encriptador_BLL.Hashear(password));
                repoUsuarios.Guardar();
                List<Accion_BE> permisos = usuario.ObtenerAcciones();
                Cliente_BE cliente = new RepositorioCliente_DAL(context).ObtenerPorUsuario(usuario.Id);
                SesionActual_BLL.ObtenerInstancia().Iniciar(usuario, permisos, cliente);
                ContextoAuditoria_DAL.Establecer(usuario.Id, usuario.NombreUsuario);
                repoAuditoria.RegistrarSesion(new AuditoriaSesion_BE(usuario, usuario.NombreUsuario, "LOGIN"));
                return ResultadoOperacion.Ok("Bienvenido " + usuario.NombreUsuario, usuario);
            }
        }

        public void Logout()
        {
            SesionActual_BLL sesion = SesionActual_BLL.ObtenerInstancia();
            Usuario_BE usuario = sesion.ObtenerUsuario();
            if (usuario != null)
            {
                using (SGCPDbContext context = new SGCPDbContext())
                    new RepositorioAuditoria_DAL(context).RegistrarSesion(new AuditoriaSesion_BE(usuario, usuario.NombreUsuario, "LOGOUT"));
            }
            ContextoAuditoria_DAL.Limpiar();
            sesion.Cerrar();
        }

        public ResultadoOperacion CambiarClave(string claveActual, string claveNueva, string repetirClave)
        {
            Usuario_BE usuarioSesion = SesionActual_BLL.ObtenerInstancia().ObtenerUsuario();
            if (usuarioSesion == null)
                return ResultadoOperacion.Error("Debe iniciar sesión.");
            List<string> errores = ValidarCambioClave(claveActual, claveNueva, repetirClave);
            if (errores.Count > 0)
                return ResultadoOperacion.Error(errores);

            using (SGCPDbContext context = new SGCPDbContext())
            {
                RepositorioUsuario_DAL repo = new RepositorioUsuario_DAL(context);
                Usuario_BE usuario = repo.ObtenerPorId(usuarioSesion.Id);
                if (!Encriptador_BLL.Verificar(claveActual, usuario.PasswordHash))
                    return ResultadoOperacion.Error("La contraseña actual es incorrecta.");
                usuario.CambiarClave(Encriptador_BLL.Hashear(claveNueva));
                repo.Guardar();
                usuarioSesion.CambiarClave(usuario.PasswordHash);
                return ResultadoOperacion.Ok("La contraseña fue cambiada correctamente.");
            }
        }

        public const string MensajePoliticaClave = "La contraseña debe tener entre 8 caracteres y 72 bytes, con letras y números.";

        // Validaciones del cambio de clave que no necesitan la base de datos
        public static List<string> ValidarCambioClave(string claveActual, string claveNueva, string repetirClave)
        {
            List<string> errores = new List<string>();
            if (string.IsNullOrEmpty(claveActual)) errores.Add("Ingrese la contraseña actual.");
            if (!Encriptador_BLL.EsClaveSegura(claveNueva)) errores.Add("La nueva contraseña debe tener entre 8 caracteres y 72 bytes, con letras y números.");
            if (claveNueva != repetirClave) errores.Add("Las contraseñas nuevas no coinciden.");
            if (claveNueva != null && claveNueva == claveActual) errores.Add("La nueva contraseña debe ser distinta de la actual.");
            return errores;
        }

        public ResultadoOperacion RecuperarClave(string nombreUsuario, string correo)
        {
            if (string.IsNullOrWhiteSpace(nombreUsuario) || string.IsNullOrWhiteSpace(correo))
                return ResultadoOperacion.Error("Ingrese el nombre de usuario y el correo electrónico.");
            const string mensajeGenerico = "Si los datos son correctos, recibirá una clave temporal en su correo electrónico.";

            using (SGCPDbContext context = new SGCPDbContext())
            {
                RepositorioUsuario_DAL repo = new RepositorioUsuario_DAL(context);
                Usuario_BE usuario = repo.ObtenerPorNombreOCorreo(nombreUsuario.Trim());
                // Se responde lo mismo en ambos casos para no revelar qué usuarios existen
                if (usuario == null || !usuario.Correo.Equals(correo.Trim(), StringComparison.OrdinalIgnoreCase) || usuario.EstadoUsuario.Nombre == "Inactivo")
                    return ResultadoOperacion.Ok(mensajeGenerico);

                string claveTemporal = Encriptador_BLL.GenerarClaveTemporal();
                string destino;
                try
                {
                    destino = new ServicioCorreo_BLL().EnviarClaveTemporal(usuario.Correo, usuario.NombreUsuario, claveTemporal);
                }
                catch (Exception ex)
                {
                    return ResultadoOperacion.Error("No se pudo enviar el correo. Intente más tarde." + Environment.NewLine + ex.Message);
                }
                usuario.EstablecerClaveTemporal(Encriptador_BLL.Hashear(claveTemporal));
                usuario.EstadoUsuario = repo.ObtenerEstado("Activo");
                repo.Guardar();
                if (destino != "correo")
                    return ResultadoOperacion.Ok(mensajeGenerico + Environment.NewLine + Environment.NewLine + "(Modo de prueba: el correo se guardó en " + destino + ")");
                return ResultadoOperacion.Ok(mensajeGenerico);
            }
        }

        public ResultadoOperacion RegistrarComprador(string nombre, string apellido, string telefono, string correo, string password, string repetirPassword)
        {
            List<string> errores = new List<string>();
            if (string.IsNullOrWhiteSpace(nombre)) errores.Add("Ingrese el nombre.");
            if (string.IsNullOrWhiteSpace(apellido)) errores.Add("Ingrese el apellido.");
            if (string.IsNullOrWhiteSpace(correo) || !correo.Contains("@") || !correo.Contains("."))
                errores.Add("Ingrese un correo electrónico válido.");
            if (!Encriptador_BLL.EsClaveSegura(password))
                errores.Add(MensajePoliticaClave);
            if (password != repetirPassword)
                errores.Add("Las contraseñas no coinciden.");
            if (errores.Count > 0)
                return ResultadoOperacion.Error(errores);

            using (SGCPDbContext context = new SGCPDbContext())
            {
                RepositorioUsuario_DAL repoUsuarios = new RepositorioUsuario_DAL(context);
                if (repoUsuarios.ExisteCorreo(correo.Trim()))
                    return ResultadoOperacion.Error("El correo ya se encuentra registrado.");

                Usuario_BE usuario = new Usuario_BE
                {
                    NombreUsuario = correo.Trim(),
                    Correo = correo.Trim(),
                    PasswordHash = Encriptador_BLL.Hashear(password),
                    FechaAlta = DateTime.Now,
                    EstadoUsuario = repoUsuarios.ObtenerEstado("Activo")
                };
                usuario.Grupos.Add(repoUsuarios.ObtenerGrupo("Comprador"));

                Cliente_BE cliente = new Cliente_BE { Nombre = nombre.Trim(), Apellido = apellido.Trim(), Telefono = telefono, Usuario = usuario };
                CuentaCorriente_BE cuenta = new CuentaCorriente_BE { Cliente = cliente, SaldoActual = 0 };
                Carrito_BE carrito = new Carrito_BE { Cliente = cliente, FechaCreacion = DateTime.Now, Total = 0 };

                RepositorioCliente_DAL repoClientes = new RepositorioCliente_DAL(context);
                repoClientes.Agregar(cliente, cuenta, carrito);
                repoClientes.Guardar();
                return ResultadoOperacion.Ok("La cuenta fue creada correctamente. Ya puede iniciar sesión.");
            }
        }
    }
}
