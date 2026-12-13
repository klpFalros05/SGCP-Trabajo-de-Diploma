namespace SGCP.BE
{
    public class OrdenCompra_BE
    {
        public int Id { get; set; }
        public string NumeroOrden { get; set; }
        public DateTime FechaEmision { get; set; }
        public decimal Total { get; set; }
        public string Observaciones { get; set; }
        public Proveedor_BE Proveedor { get; set; }
        public EstadoOrdenCompra_BE EstadoOrdenCompra { get; set; }
        public List<ItemOrdenCompra_BE> Items { get; set; } = new List<ItemOrdenCompra_BE>();
        public byte[] Version { get; set; }

        public void AgregarItem(Producto_BE producto, int cantidad, decimal precioCosto)
        {
            ItemOrdenCompra_BE item = new ItemOrdenCompra_BE
            {
                Producto = producto,
                CantidadSolicitada = cantidad,
                PrecioCosto = precioCosto,
                CantidadRecibidaAcumulada = 0,
                CantidadPendiente = cantidad
            };
            item.CalcularSubtotal();
            Items.Add(item);
            CalcularTotal();
        }

        public decimal CalcularTotal()
        {
            Total = Items.Sum(i => i.Subtotal);
            return Total;
        }

        public ResultadoValidacion ValidarRecepcion(DatosRecepcionDTO datos)
        {
            ResultadoValidacion resultado = new ResultadoValidacion();
            if (!ValidarEstadoOrden())
                resultado.AgregarError("La orden " + NumeroOrden + " está cerrada y no admite nuevas recepciones.");
            if (string.IsNullOrWhiteSpace(datos.NumeroComprobante))
                resultado.AgregarError("Debe ingresar el número de comprobante o remito.");
            if (!ValidarDetallesRecibidos(datos, resultado))
                return resultado;
            ValidarCantidadesPendientes(datos, resultado);
            return resultado;
        }

        private bool ValidarEstadoOrden()
        {
            return EstadoOrdenCompra == null || !EstadoOrdenCompra.EsCerrada();
        }

        private bool ValidarDetallesRecibidos(DatosRecepcionDTO datos, ResultadoValidacion resultado)
        {
            if (datos.Cantidades.Any(c => c.Cantidad < 0))
            {
                resultado.AgregarError("Las cantidades recibidas no pueden ser negativas.");
                return false;
            }
            if (!datos.Cantidades.Any(c => c.Cantidad > 0))
            {
                resultado.AgregarError("Debe ingresar al menos un producto con cantidad recibida mayor a cero.");
                return false;
            }
            return true;
        }

        private void ValidarCantidadesPendientes(DatosRecepcionDTO datos, ResultadoValidacion resultado)
        {
            foreach (CantidadRecibidaDTO cantidad in datos.Cantidades)
            {
                ItemOrdenCompra_BE item = BuscarItem(cantidad.Item.Id);
                if (item == null)
                    resultado.AgregarError("Uno de los productos no pertenece a la orden.");
                else if (!item.PuedeRecibir(cantidad.Cantidad))
                    resultado.AgregarError(item.Producto.Nombre + ": se pueden recibir como máximo " + item.CantidadPendiente + " unidades.");
            }
        }

        public ItemOrdenCompra_BE BuscarItem(int idItem)
        {
            return Items.FirstOrDefault(i => i.Id == idItem);
        }

        public void RegistrarCantidadRecibida(ItemOrdenCompra_BE item, int cantidad)
        {
            item.ActualizarCantidadAcumulada(cantidad);
            item.RecalcularCantidadPendiente();
        }

        public bool ExistenCantidadesPendientes()
        {
            return Items.Any(i => i.TienePendiente());
        }

        public void EstablecerEstado(EstadoOrdenCompra_BE estado)
        {
            EstadoOrdenCompra = estado;
        }
    }
}
