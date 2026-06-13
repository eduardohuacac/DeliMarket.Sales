using DeliMarket.Sales.Domain.Common;

namespace DeliMarket.Sales.Domain.Events
{
    public class SupplierUpdatedEvent : BaseEvent
    {
        public int Id { get; set; }

        public string Nombre { get; set; }

        public string NumeroDocumento { get; set; }

        public string Telefono { get; set; }

        public string Correo { get; set; }

        public string Direccion { get; set; }

    }
}