using System.Text.Json.Serialization;

namespace InvoicesAPI.Models
{
    public class DetalleFactura
    {
        [JsonPropertyName("CantidadProducto")]
        public double CantidadProducto { get; set; }

        [JsonPropertyName("Producto")]
        public Producto Producto { get; set; }

        [JsonPropertyName("TotalProducto")]
        public double TotalProducto { get; set; }
    }

    public class Producto
    {
        [JsonPropertyName("Descripcion")]
        public string Descripcion { get; set; }

        [JsonPropertyName("Valor")]
        public double Valor { get; set; }
    }
}