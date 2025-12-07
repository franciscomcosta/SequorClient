using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace SequorFrontend
{
    internal class DTOs
    {
        public class ProductionDto
        {
            [JsonPropertyName("order")]
            public required string Order { get; set; }

            [JsonPropertyName("date")]
            public required string Date { get; set; }

            [JsonPropertyName("quantity")]
            public decimal Quantity { get; set; }

            [JsonPropertyName("materialCode")]
            public required string MaterialCode { get; set; }

            [JsonPropertyName("cycleTime")]
            public decimal CycleTime { get; set; }
        }

        public class ProductionsResponseDto
        {
            [JsonPropertyName("productions")]
            public List<DTOs.ProductionDto> Productions { get; set; } = new();
        }

        public class MaterialDto
        {
            [JsonPropertyName("materialCode")]
            public required string MaterialCode { get; set; }

            [JsonPropertyName("materialDescription")]
            public required string MaterialDescription { get; set; }
        }

        public class OrderResponseDto
        {
            [JsonPropertyName("order")]
            public required string Order { get; set; }

            [JsonPropertyName("quantity")]
            public decimal Quantity { get; set; }

            [JsonPropertyName("productCode")]
            public required string ProductCode { get; set; }

            [JsonPropertyName("productDescription")]
            public required string ProductDescription { get; set; }

            [JsonPropertyName("image")]
            public required string Image { get; set; }

            [JsonPropertyName("cycleTime")]
            public double CycleTime { get; set; }

            [JsonPropertyName("materials")]
            public List<MaterialDto> Materials { get; set; } = new();
        }

        public class GetOrdersResponse
        {
            [JsonPropertyName("orders")]
            public List<OrderResponseDto> Orders { get; set; } = new();
        }

        public class SetProductionDto
        {
            [JsonPropertyName("email")]
            public required string Email { get; set; }

            [JsonPropertyName("order")]
            public required string Order { get; set; }

            [JsonPropertyName("productionDate")]
            public required string ProductionDate { get; set; }

            [JsonPropertyName("productionTime")]
            public required string ProductionTime { get; set; }

            [JsonPropertyName("quantity")]
            public decimal Quantity { get; set; }

            [JsonPropertyName("materialCode")]
            public required string MaterialCode { get; set; }

            [JsonPropertyName("cycleTime")]
            public double CycleTime { get; set; }
        }

        public class SetProductionReturnDto
        {
            [JsonPropertyName("status")]
            public int Status { get; set; }

            [JsonPropertyName("type")]
            public required string Type { get; set; }

            [JsonPropertyName("description")]
            public required string Description { get; set; }
        }

    }
}
