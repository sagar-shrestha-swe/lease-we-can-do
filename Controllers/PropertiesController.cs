using Microsoft.AspNetCore.Mvc;
using RealEstateApi.Models;
using RealEstateApi.Services;

namespace RealEstateApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PropertiesController : ControllerBase
    {
        private readonly IPropertyService _propertyService;
        private readonly ILogger<PropertiesController> _logger;

        public PropertiesController(IPropertyService propertyService, ILogger<PropertiesController> logger)
        {
            _propertyService = propertyService;
            _logger = logger;
        }

        /// <summary>
        /// GET api/properties?location=Richmond&purpose=rent&propertyType=Apartment&beds=2
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<PropertySearchResponse>> GetProperties(
            [FromQuery] string location = "Sydney, NSW",
            [FromQuery] string purpose = "rent",
            [FromQuery] string? propertyType = null,
            [FromQuery] int? beds = null,
            [FromQuery] int? baths = null)
        {
            _logger.LogInformation("Processing incoming search query: {Location}, intention: {Purpose}", location, purpose);

            if (string.IsNullOrWhiteSpace(location))
            {
                return BadRequest("Location parameter is required.");
            }

            try
            {
                var response = await _propertyService.SearchPropertiesAsync(location, purpose, propertyType, beds, baths);
                return Ok(response);
            }
            catch (System.Exception ex)
            {
                _logger.LogError(ex, "Failed to resolve realestate scraping or coordinates lookup");
                return StatusCode(500, new { error = "An error occurred while fetching properties.", details = ex.Message });
            }
        }
    }
}
