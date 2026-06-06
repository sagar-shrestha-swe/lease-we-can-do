using System.Net.Http.Json;
using System.Web;
using RealEstateApi.Models;

namespace RealEstateApi.Services
{
    public interface IPropertyService
    {
        Task<PropertySearchResponse> SearchPropertiesAsync(
            string location, string purpose, string? propertyType, int? beds, int? baths);
    }

    public class PropertyService : IPropertyService
    {
        private readonly HttpClient _httpClient;

        public PropertyService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<PropertySearchResponse> SearchPropertiesAsync(
            string location, string purpose, string? propertyType, int? beds, int? baths)
        {
            // Set up relative path query for properties
            var query = HttpUtility.ParseQueryString(string.Empty);
            
            query["location"] = location;
            query["purpose"] = purpose;
            
            if (!string.IsNullOrEmpty(propertyType)) 
                query["propertyType"] = propertyType;
                
            if (beds.HasValue) 
                query["beds"] = beds.Value.ToString();
                
            if (baths.HasValue) 
                query["baths"] = baths.Value.ToString();

            string endpoint = $"/api/properties?{query}";

            // Fetch fully structured, coordinate-enriched real estate listings
            var response = await _httpClient.GetFromJsonAsync<PropertySearchResponse>(endpoint);
            
            if (response == null)
            {
                throw new HttpRequestException("Failed to retrieve valid real-estate response from proxy.");
            }

            return response;
        }
    }
}
