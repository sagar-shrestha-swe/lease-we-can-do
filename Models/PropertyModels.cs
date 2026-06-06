using System.Text.Json.Serialization;

namespace RealEstateApi.Models
{
    public class PropertySearchResponse
    {
        [JsonPropertyName("success")]
        public bool Success { get; set; }

        [JsonPropertyName("location")]
        public string Location { get; set; } = string.Empty;

        [JsonPropertyName("latitude")]
        public double Latitude { get; set; } // Center-point latitude of searching bounds

        [JsonPropertyName("longitude")]
        public double Longitude { get; set; } // Center-point longitude of searching bounds

        [JsonPropertyName("properties")]
        public List<PropertyDto> Properties { get; set; } = new();

        [JsonPropertyName("isMocked")]
        public bool IsMocked { get; set; }
    }

    public class PropertyDto
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = string.Empty;

        [JsonPropertyName("title")]
        public string Title { get; set; } = string.Empty;

        [JsonPropertyName("address")]
        public string Address { get; set; } = string.Empty;

        [JsonPropertyName("price")]
        public string Price { get; set; } = string.Empty;

        [JsonPropertyName("priceNumeric")]
        public int PriceNumeric { get; set; }

        [JsonPropertyName("beds")]
        public int Beds { get; set; }

        [JsonPropertyName("baths")]
        public int Baths { get; set; }

        [JsonPropertyName("cars")]
        public int Cars { get; set; }

        [JsonPropertyName("type")]
        public string Type { get; set; } = string.Empty;

        [JsonPropertyName("latitude")]
        public double Latitude { get; set; } // GPS Latitude of the place

        [JsonPropertyName("longitude")]
        public double Longitude { get; set; } // GPS Longitude of the place

        [JsonPropertyName("url")]
        public string Url { get; set; } = string.Empty;

        [JsonPropertyName("source")]
        public string Source { get; set; } = string.Empty; // Domain.com.au, Realestate.com.au or Zillow

        [JsonPropertyName("description")]
        public string Description { get; set; } = string.Empty;
    }
}
