using System.Text.Json.Serialization;

namespace InvoicesAPI.Models
{
    public class Invoice
    {
        [JsonPropertyName("NumeroDocumento")]
        public double NumeroDocumento { get; set; }

        [JsonPropertyName("RUTVendedor")]
        public double RUTVendedor { get; set; }

        [JsonPropertyName("DvVendedor")]
        public string DvVendedor { get; set; }

        [JsonPropertyName("RUTComprador")]
        public double RUTComprador { get; set; }

        [JsonPropertyName("DvComprador")]
        public string DvComprador { get; set; }

        [JsonPropertyName("DireccionComprador")]
        public string DireccionComprador { get; set; }

        [JsonPropertyName("ComunaComprador")]
        public double ComunaComprador { get; set; }

        [JsonPropertyName("RegionComprador")]
        public double RegionComprador { get; set; }

        [JsonPropertyName("TotalFactura")]
        public double TotalFactura { get; set; }

        [JsonPropertyName("DetalleFactura")]
        public List<DetalleFactura> DetalleFactura { get; set; } = new List<DetalleFactura>();

        public string GetBuyerRutWithDv() => $"{RUTComprador:F0}-{DvComprador}";

        public double CalculatedTotal => DetalleFactura?.Sum(d => d.TotalProducto) ?? 0;
    }
}