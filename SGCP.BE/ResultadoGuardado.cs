namespace SGCP.BE
{
    public enum ResultadoGuardado
    {
        Correcto,
        DatosDesactualizados,   // otro usuario modificó los mismos datos (concurrencia)
        Duplicado,              // se violó una clave única (por ejemplo, el número de venta)
        Error
    }
}
