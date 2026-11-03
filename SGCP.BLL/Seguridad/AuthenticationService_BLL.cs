using SGCP.BE;
using SGCP.DAL;

namespace SGCP.BLL
{
    public class AuthenticationService_BLL
    {
        public ResultadoOperacion Login(string nombreUsuario, string password)
        {
            if (string.IsNullOrWhiteSpace(nombreUsuario) || string.IsNullOrWhiteSpace(password))
                return ResultadoOperacion.Error("Ingrese usuario y contraseña.");

            using (SGCPDbContext context = new SGCPDbContext())
            {
                RepositorioUsuario_DAL repoUsuarios = new RepositorioUsuario_DAL(context);
                Usuario usuario = repoUsuarios.ObtenerPorNombreOCorreo(nombreUsuario.Trim());

                if (usuario == null || !ValidarPassword(password, usuario.PasswordHash))
                    return ResultadoOperacion.Error("Usuario o contraseña incorrectos.");
                if (!usuario.EstaActivo())
                    return ResultadoOperacion.Error("El usuario se encuentra bloqueado.");

                List<Accion> permisos = usuario.Grupos.SelectMany(g => g.Acciones).ToList();
                Cliente cliente = new RepositorioCliente_DAL(context).ObtenerPorUsuario(usuario.Id);
                SesionActual_BLL.ObtenerInstancia().Iniciar(usuario, permisos, cliente);
                return ResultadoOperacion.Ok("Bienvenido " + usuario.NombreUsuario);
            }
        }

        public void Logout()
        {
            SesionActual_BLL.ObtenerInstancia().Cerrar();
        }

        private bool ValidarPassword(string password, string passwordHash)
        {
            return Encriptador_BLL.Hashear(password) == passwordHash;
        }

        public ResultadoOperacion RegistrarComprador(string nombre, string apellido, string telefono, string correo, string password, string repetirPassword)
        {
            List<string> errores = new List<string>();
            if (string.IsNullOrWhiteSpace(nombre)) errores.Add("Ingrese el nombre.");
            if (string.IsNullOrWhiteSpace(apellido)) errores.Add("Ingrese el apellido.");
            if (string.IsNullOrWhiteSpace(correo) || !correo.Contains("@") || !correo.Contains("."))
                errores.Add("Ingrese un correo electrónico válido.");
            if (password == null || password.Length < 4)
                errores.Add("La contraseña debe tener al menos 4 caracteres.");
            if (password != repetirPassword)
                errores.Add("Las contraseñas no coinciden.");
            if (errores.Count > 0)
                return ResultadoOperacion.Error(errores);

            using (SGCPDbContext context = new SGCPDbContext())
            {
                RepositorioUsuario_DAL repoUsuarios = new RepositorioUsuario_DAL(context);
                if (repoUsuarios.ExisteCorreo(correo.Trim()))
                    return ResultadoOperacion.Error("El correo ya se encuentra registrado.");

                Usuario usuario = new Usuario
                {
                    NombreUsuario = correo.Trim(),
                    Correo = correo.Trim(),
                    PasswordHash = Encriptador_BLL.Hashear(password),
                    EstadoUsuario = repoUsuarios.ObtenerEstado("Activo")
                };
                usuario.Grupos.Add(repoUsuarios.ObtenerGrupo("Comprador"));

                Cliente cliente = new Cliente { Nombre = nombre.Trim(), Apellido = apellido.Trim(), Telefono = telefono, Usuario = usuario };
                CuentaCorriente cuenta = new CuentaCorriente { Cliente = cliente, SaldoActual = 0 };
                Carrito carrito = new Carrito { Cliente = cliente, FechaCreacion = DateTime.Now, Total = 0 };

                RepositorioCliente_DAL repoClientes = new RepositorioCliente_DAL(context);
                repoClientes.Agregar(cliente, cuenta, carrito);
                repoClientes.Guardar();
                return ResultadoOperacion.Ok("La cuenta fue creada correctamente. Ya puede iniciar sesión.");
            }
        }
    }
}
