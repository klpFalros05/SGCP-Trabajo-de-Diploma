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
            if (!SesionActual_BLL.ObtenerInstancia().TienePermiso("CLI_GESTIONAR"))
                return ResultadoOperacion.Error("No tiene permiso para gestionar clientes.");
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
    }
}
