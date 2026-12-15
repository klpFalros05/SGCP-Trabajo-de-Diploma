using SGCP.BE;
using SGCP.DAL;

namespace SGCP.BLL
{
    public class CtrlCliente_BLL
    {
        // Validaciones comunes para el comprador y para el administrador
        public static List<string> ValidarDatos(string nombre, string apellido, string telefono)
        {
            List<string> errores = new List<string>();
            if (string.IsNullOrWhiteSpace(nombre)) errores.Add("Ingrese el nombre.");
            if (string.IsNullOrWhiteSpace(apellido)) errores.Add("Ingrese el apellido.");
            if (!EsTelefonoValido(telefono)) errores.Add("El teléfono solo puede tener números, espacios, guiones, paréntesis y el signo +.");
            return errores;
        }

        public static bool EsTelefonoValido(string telefono)
        {
            if (string.IsNullOrWhiteSpace(telefono))
                return true;    // el teléfono es opcional
            if (telefono.Trim().Length > 30)
                return false;
            foreach (char c in telefono.Trim())
            {
                if (!char.IsDigit(c) && c != ' ' && c != '-' && c != '(' && c != ')' && c != '+')
                    return false;
            }
            return true;
        }

        // ----- Comprador: "Mis datos" -----

        public Cliente_BE ObtenerMisDatos()
        {
            Cliente_BE cliente = SesionActual_BLL.ObtenerInstancia().ObtenerCliente();
            using (SGCPDbContext context = new SGCPDbContext())
                return new RepositorioCliente_DAL(context).ObtenerPorId(cliente.Id);
        }

        public ResultadoOperacion ModificarMisDatos(string nombre, string apellido, string telefono)
        {
            Cliente_BE clienteSesion = SesionActual_BLL.ObtenerInstancia().ObtenerCliente();
            if (clienteSesion == null)
                return ResultadoOperacion.Error("Debe iniciar sesión como comprador.");
            List<string> errores = ValidarDatos(nombre, apellido, telefono);
            if (errores.Count > 0)
                return ResultadoOperacion.Error(errores);

            using (SGCPDbContext context = new SGCPDbContext())
            {
                RepositorioCliente_DAL repo = new RepositorioCliente_DAL(context);
                Cliente_BE cliente = repo.ObtenerPorId(clienteSesion.Id);
                cliente.ModificarDatos(nombre, apellido, telefono);
                repo.Guardar();
            }
            // Se actualiza también el cliente de la sesión para que el encabezado muestre el nombre nuevo
            clienteSesion.ModificarDatos(nombre, apellido, telefono);
            return ResultadoOperacion.Ok("Tus datos fueron actualizados correctamente.");
        }

        // ----- Administrador: gestión de clientes -----

        public List<Cliente_BE> Listar(string texto)
        {
            using (SGCPDbContext context = new SGCPDbContext())
                return new RepositorioCliente_DAL(context).Listar(texto);
        }

        public ResultadoOperacion Modificar(int idCliente, string nombre, string apellido, string telefono, string correo)
        {
            if (!SesionActual_BLL.ObtenerInstancia().TienePermiso("CLI_MODIFICAR"))
                return ResultadoOperacion.Error("No tiene permiso para modificar clientes.");
            List<string> errores = ValidarDatos(nombre, apellido, telefono);
            if (string.IsNullOrWhiteSpace(correo) || !correo.Contains("@") || !correo.Contains("."))
                errores.Add("Ingrese un correo electrónico válido.");
            if (errores.Count > 0)
                return ResultadoOperacion.Error(errores);

            using (SGCPDbContext context = new SGCPDbContext())
            {
                RepositorioCliente_DAL repo = new RepositorioCliente_DAL(context);
                Cliente_BE cliente = repo.ObtenerPorId(idCliente);
                if (cliente == null)
                    return ResultadoOperacion.Error("El cliente no existe.");
                if (new RepositorioUsuario_DAL(context).ExisteNombreOCorreo(correo.Trim(), correo.Trim(), cliente.Usuario.Id))
                    return ResultadoOperacion.Error("Ya existe otro usuario con ese correo.");

                cliente.ModificarDatos(nombre, apellido, telefono);
                cliente.CambiarCorreo(correo);
                repo.Guardar();
                return ResultadoOperacion.Ok("Los datos del cliente fueron guardados." + Environment.NewLine + "El cliente ingresa con el correo " + cliente.Usuario.Correo + ".");
            }
        }

        // Alta de un cliente desde el local: se crea igual que en el registro, pero con una clave temporal
        public ResultadoOperacion Agregar(string nombre, string apellido, string telefono, string correo)
        {
            if (!SesionActual_BLL.ObtenerInstancia().TienePermiso("CLI_AGREGAR"))
                return ResultadoOperacion.Error("No tiene permiso para agregar clientes.");
            List<string> errores = ValidarDatos(nombre, apellido, telefono);
            if (string.IsNullOrWhiteSpace(correo) || !correo.Contains("@") || !correo.Contains("."))
                errores.Add("Ingrese un correo electrónico válido.");
            if (errores.Count > 0)
                return ResultadoOperacion.Error(errores);

            using (SGCPDbContext context = new SGCPDbContext())
            {
                RepositorioUsuario_DAL repoUsuarios = new RepositorioUsuario_DAL(context);
                if (repoUsuarios.ExisteCorreo(correo.Trim()))
                    return ResultadoOperacion.Error("El correo ya se encuentra registrado.");

                string claveTemporal = Encriptador_BLL.GenerarClaveTemporal();
                Usuario_BE usuario = new Usuario_BE
                {
                    NombreUsuario = correo.Trim(),
                    Correo = correo.Trim(),
                    FechaAlta = DateTime.Now,
                    EstadoUsuario = repoUsuarios.ObtenerEstado("Activo")
                };
                usuario.EstablecerClaveTemporal(Encriptador_BLL.Hashear(claveTemporal));
                usuario.Grupos.Add(repoUsuarios.ObtenerGrupo("Comprador"));

                Cliente_BE cliente = new Cliente_BE { Nombre = nombre.Trim(), Apellido = apellido.Trim(), Telefono = telefono, Usuario = usuario };
                CuentaCorriente_BE cuenta = new CuentaCorriente_BE { Cliente = cliente, SaldoActual = 0 };
                Carrito_BE carrito = new Carrito_BE { Cliente = cliente, FechaCreacion = DateTime.Now, Total = 0 };
                RepositorioCliente_DAL repoClientes = new RepositorioCliente_DAL(context);
                repoClientes.Agregar(cliente, cuenta, carrito);
                repoClientes.Guardar();
                return ResultadoOperacion.Ok("El cliente fue registrado. Ingresa con el correo " + usuario.Correo + "." + Environment.NewLine + Environment.NewLine +
                    "Clave temporal: " + claveTemporal + Environment.NewLine + "Deberá cambiarla en su primer inicio de sesión.");
            }
        }

        // Baja lógica: el usuario del cliente queda inactivo y se conservan sus compras y su cuenta corriente
        public ResultadoOperacion CambiarEstado(int idCliente, bool activar)
        {
            if (!SesionActual_BLL.ObtenerInstancia().TienePermiso("CLI_BAJA"))
                return ResultadoOperacion.Error("No tiene permiso para dar de baja o reactivar clientes.");
            using (SGCPDbContext context = new SGCPDbContext())
            {
                RepositorioCliente_DAL repo = new RepositorioCliente_DAL(context);
                Cliente_BE cliente = repo.ObtenerPorId(idCliente);
                if (cliente == null)
                    return ResultadoOperacion.Error("El cliente no existe.");
                cliente.Usuario.EstadoUsuario = new RepositorioUsuario_DAL(context).ObtenerEstado(activar ? "Activo" : "Inactivo");
                if (activar)
                    cliente.Usuario.ReiniciarIntentos();
                repo.Guardar();
                return ResultadoOperacion.Ok(activar
                    ? "El cliente fue reactivado y puede volver a iniciar sesión."
                    : "El cliente fue dado de baja: ya no puede iniciar sesión. Sus compras y su cuenta corriente se conservan.");
            }
        }
    }
}
