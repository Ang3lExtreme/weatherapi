using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using WeatherAPI.Application.DTOs;
using WeatherAPI.Core.Exceptions;
using WeatherAPI.Core.Interfaces;
using WeatherAPI.Core.Models;

namespace WeatherAPI.WebAPI.Controllers
{
    /// <summary>
    /// Controlador para operações de localização geográfica
    /// </summary>
    [ApiController]
    [Route("api/v1/[controller]")]
    [Produces("application/json")]
    public class LocationsController : ControllerBase
    {
        private readonly ILocationService _locationService;

        public LocationsController(ILocationService locationService)
        {
            _locationService = locationService ?? throw new ArgumentNullException(nameof(locationService));
        }

        /// <summary>
        /// Busca localizações por nome, região ou país
        /// </summary>
        /// <param name="request">Parâmetros de busca</param>
        /// <returns>Lista de localizações encontradas</returns>
        [HttpPost("search")]
        [ProducesResponseType(typeof(List<LocationDto>), 200)]
        [ProducesResponseType(typeof(ApiErrorResponseDto), 400)]
        [ProducesResponseType(typeof(ApiErrorResponseDto), 500)]
        public async Task<ActionResult<List<LocationDto>>> SearchLocations([FromBody] LocationSearchRequestDto request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(CreateValidationErrorResponse());
            }

            try
            {
                var locations = await _locationService.SearchLocationsAsync(request.Query, request.Limit);
                var dtos = locations.Select(MapToLocationDto).ToList();
                return Ok(dtos);
            }
            catch (InvalidParametersException ex)
            {
                return BadRequest(CreateErrorResponse("INVALID_PARAMETERS", ex.Message));
            }
            catch (Exception ex)
            {
                return StatusCode(500, CreateErrorResponse("INTERNAL_ERROR", "An unexpected error occurred"));
            }
        }

        /// <summary>
        /// Busca localizações por termo de consulta (método GET alternativo)
        /// </summary>
        /// <param name="q">Termo de busca</param>
        /// <param name="limit">Limite de resultados (padrão: 10)</param>
        /// <returns>Lista de localizações encontradas</returns>
        [HttpGet("search")]
        [ProducesResponseType(typeof(List<LocationDto>), 200)]
        [ProducesResponseType(typeof(ApiErrorResponseDto), 400)]
        [ProducesResponseType(typeof(ApiErrorResponseDto), 500)]
        public async Task<ActionResult<List<LocationDto>>> SearchLocationsGet([FromQuery] string q, [FromQuery] int limit = 10)
        {
            if (string.IsNullOrWhiteSpace(q))
            {
                return BadRequest(CreateErrorResponse("INVALID_PARAMETERS", "Query parameter 'q' is required"));
            }

            if (limit < 1 || limit > 50)
            {
                return BadRequest(CreateErrorResponse("INVALID_PARAMETERS", "Limit must be between 1 and 50"));
            }

            try
            {
                var locations = await _locationService.SearchLocationsAsync(q, limit);
                var dtos = locations.Select(MapToLocationDto).ToList();
                return Ok(dtos);
            }
            catch (InvalidParametersException ex)
            {
                return BadRequest(CreateErrorResponse("INVALID_PARAMETERS", ex.Message));
            }
            catch (Exception ex)
            {
                return StatusCode(500, CreateErrorResponse("INTERNAL_ERROR", "An unexpected error occurred"));
            }
        }

        /// <summary>
        /// Obtém uma localização específica por ID
        /// </summary>
        /// <param name="id">ID da localização</param>
        /// <returns>Dados da localização</returns>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(LocationDto), 200)]
        [ProducesResponseType(typeof(ApiErrorResponseDto), 400)]
        [ProducesResponseType(typeof(ApiErrorResponseDto), 404)]
        [ProducesResponseType(typeof(ApiErrorResponseDto), 500)]
        public async Task<ActionResult<LocationDto>> GetLocationById(int id)
        {
            if (id <= 0)
            {
                return BadRequest(CreateErrorResponse("INVALID_PARAMETERS", "Location ID must be positive"));
            }

            try
            {
                var location = await _locationService.GetLocationByIdAsync(id);
                if (location == null)
                {
                    return NotFound(CreateErrorResponse("LOCATION_NOT_FOUND", $"Location with ID {id} not found"));
                }

                var dto = MapToLocationDto(location);
                return Ok(dto);
            }
            catch (Exception ex)
            {
                return StatusCode(500, CreateErrorResponse("INTERNAL_ERROR", "An unexpected error occurred"));
            }
        }

        /// <summary>
        /// Obtém a localização mais próxima às coordenadas fornecidas
        /// </summary>
        /// <param name="request">Coordenadas geográficas</param>
        /// <returns>Localização mais próxima</returns>
        [HttpPost("reverse-geocode")]
        [ProducesResponseType(typeof(LocationDto), 200)]
        [ProducesResponseType(typeof(ApiErrorResponseDto), 400)]
        [ProducesResponseType(typeof(ApiErrorResponseDto), 404)]
        [ProducesResponseType(typeof(ApiErrorResponseDto), 500)]
        public async Task<ActionResult<LocationDto>> GetLocationByCoordinates([FromBody] CoordinatesRequestDto request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(CreateValidationErrorResponse());
            }

            try
            {
                var location = await _locationService.GetLocationByCoordinatesAsync(request.Latitude, request.Longitude);
                if (location == null)
                {
                    return NotFound(CreateErrorResponse("LOCATION_NOT_FOUND", "No location found for the provided coordinates"));
                }

                var dto = MapToLocationDto(location);
                return Ok(dto);
            }
            catch (InvalidParametersException ex)
            {
                return BadRequest(CreateErrorResponse("INVALID_PARAMETERS", ex.Message));
            }
            catch (Exception ex)
            {
                return StatusCode(500, CreateErrorResponse("INTERNAL_ERROR", "An unexpected error occurred"));
            }
        }

        /// <summary>
        /// Obtém localizações próximas às coordenadas fornecidas
        /// </summary>
        /// <param name="latitude">Latitude</param>
        /// <param name="longitude">Longitude</param>
        /// <param name="radius">Raio de busca em quilômetros (padrão: 50)</param>
        /// <param name="limit">Limite de resultados (padrão: 10)</param>
        /// <returns>Lista de localizações próximas</returns>
        [HttpGet("nearby")]
        [ProducesResponseType(typeof(List<LocationDto>), 200)]
        [ProducesResponseType(typeof(ApiErrorResponseDto), 400)]
        [ProducesResponseType(typeof(ApiErrorResponseDto), 500)]
        public async Task<ActionResult<List<LocationDto>>> GetNearbyLocations(
            [FromQuery] double latitude,
            [FromQuery] double longitude,
            [FromQuery] double radius = 50,
            [FromQuery] int limit = 10)
        {
            if (latitude < -90 || latitude > 90)
            {
                return BadRequest(CreateErrorResponse("INVALID_PARAMETERS", "Latitude must be between -90 and 90"));
            }

            if (longitude < -180 || longitude > 180)
            {
                return BadRequest(CreateErrorResponse("INVALID_PARAMETERS", "Longitude must be between -180 and 180"));
            }

            if (radius <= 0 || radius > 1000)
            {
                return BadRequest(CreateErrorResponse("INVALID_PARAMETERS", "Radius must be between 0 and 1000 km"));
            }

            if (limit < 1 || limit > 50)
            {
                return BadRequest(CreateErrorResponse("INVALID_PARAMETERS", "Limit must be between 1 and 50"));
            }

            try
            {
                var locations = await _locationService.GetNearbyLocationsAsync(latitude, longitude, radius, limit);
                var dtos = locations.Select(MapToLocationDto).ToList();
                return Ok(dtos);
            }
            catch (InvalidParametersException ex)
            {
                return BadRequest(CreateErrorResponse("INVALID_PARAMETERS", ex.Message));
            }
            catch (Exception ex)
            {
                return StatusCode(500, CreateErrorResponse("INTERNAL_ERROR", "An unexpected error occurred"));
            }
        }

        /// <summary>
        /// Cria uma nova localização
        /// </summary>
        /// <param name="locationDto">Dados da nova localização</param>
        /// <returns>Localização criada</returns>
        [HttpPost]
        [ProducesResponseType(typeof(LocationDto), 201)]
        [ProducesResponseType(typeof(ApiErrorResponseDto), 400)]
        [ProducesResponseType(typeof(ApiErrorResponseDto), 500)]
        public async Task<ActionResult<LocationDto>> CreateLocation([FromBody] CreateLocationDto locationDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(CreateValidationErrorResponse());
            }

            try
            {
                var location = MapToLocation(locationDto);
                var savedLocation = await _locationService.SaveLocationAsync(location);
                var dto = MapToLocationDto(savedLocation);
                
                return CreatedAtAction(nameof(GetLocationById), new { id = dto.Id }, dto);
            }
            catch (InvalidParametersException ex)
            {
                return BadRequest(CreateErrorResponse("INVALID_PARAMETERS", ex.Message));
            }
            catch (Exception ex)
            {
                return StatusCode(500, CreateErrorResponse("INTERNAL_ERROR", "An unexpected error occurred"));
            }
        }

        /// <summary>
        /// Atualiza uma localização existente
        /// </summary>
        /// <param name="id">ID da localização</param>
        /// <param name="locationDto">Dados atualizados da localização</param>
        /// <returns>Localização atualizada</returns>
        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(LocationDto), 200)]
        [ProducesResponseType(typeof(ApiErrorResponseDto), 400)]
        [ProducesResponseType(typeof(ApiErrorResponseDto), 404)]
        [ProducesResponseType(typeof(ApiErrorResponseDto), 500)]
        public async Task<ActionResult<LocationDto>> UpdateLocation(int id, [FromBody] UpdateLocationDto locationDto)
        {
            if (id <= 0)
            {
                return BadRequest(CreateErrorResponse("INVALID_PARAMETERS", "Location ID must be positive"));
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(CreateValidationErrorResponse());
            }

            try
            {
                var existingLocation = await _locationService.GetLocationByIdAsync(id);
                if (existingLocation == null)
                {
                    return NotFound(CreateErrorResponse("LOCATION_NOT_FOUND", $"Location with ID {id} not found"));
                }

                // Atualizar campos
                existingLocation.Name = locationDto.Name ?? existingLocation.Name;
                existingLocation.Region = locationDto.Region ?? existingLocation.Region;
                existingLocation.Country = locationDto.Country ?? existingLocation.Country;
                existingLocation.CountryCode = locationDto.CountryCode ?? existingLocation.CountryCode;
                existingLocation.TimeZone = locationDto.TimeZone ?? existingLocation.TimeZone;
                existingLocation.Population = locationDto.Population ?? existingLocation.Population;
                existingLocation.Elevation = locationDto.Elevation ?? existingLocation.Elevation;

                if (locationDto.Latitude.HasValue)
                    existingLocation.Latitude = locationDto.Latitude.Value;
                
                if (locationDto.Longitude.HasValue)
                    existingLocation.Longitude = locationDto.Longitude.Value;

                var savedLocation = await _locationService.SaveLocationAsync(existingLocation);
                var dto = MapToLocationDto(savedLocation);
                
                return Ok(dto);
            }
            catch (LocationNotFoundException ex)
            {
                return NotFound(CreateErrorResponse("LOCATION_NOT_FOUND", ex.Message));
            }
            catch (InvalidParametersException ex)
            {
                return BadRequest(CreateErrorResponse("INVALID_PARAMETERS", ex.Message));
            }
            catch (Exception ex)
            {
                return StatusCode(500, CreateErrorResponse("INTERNAL_ERROR", "An unexpected error occurred"));
            }
        }

        // Métodos de mapeamento privados
        private LocationDto MapToLocationDto(Location location)
        {
            return new LocationDto
            {
                Id = location.Id,
                Name = location.Name,
                Region = location.Region,
                Country = location.Country,
                CountryCode = location.CountryCode,
                Latitude = location.Latitude,
                Longitude = location.Longitude,
                TimeZone = location.TimeZone,
                Population = location.Population,
                Elevation = location.Elevation
            };
        }

        private Location MapToLocation(CreateLocationDto dto)
        {
            return new Location
            {
                Name = dto.Name,
                Region = dto.Region,
                Country = dto.Country,
                CountryCode = dto.CountryCode,
                Latitude = dto.Latitude,
                Longitude = dto.Longitude,
                TimeZone = dto.TimeZone,
                Population = dto.Population,
                Elevation = dto.Elevation
            };
        }

        private ApiErrorResponseDto CreateErrorResponse(string errorCode, string message, string details = null)
        {
            return new ApiErrorResponseDto
            {
                ErrorCode = errorCode,
                Message = message,
                Details = details,
                TraceId = HttpContext.TraceIdentifier
            };
        }

        private ApiErrorResponseDto CreateValidationErrorResponse()
        {
            var errorResponse = new ApiErrorResponseDto
            {
                ErrorCode = "VALIDATION_ERROR",
                Message = "One or more validation errors occurred",
                TraceId = HttpContext.TraceIdentifier
            };

            foreach (var error in ModelState)
            {
                var errors = error.Value.Errors.Select(e => e.ErrorMessage).ToArray();
                if (errors.Any())
                {
                    errorResponse.ValidationErrors[error.Key] = errors;
                }
            }

            return errorResponse;
        }
    }

    /// <summary>
    /// DTO para criação de localização
    /// </summary>
    public class CreateLocationDto
    {
        [Required]
        [StringLength(100, MinimumLength = 2)]
        public string Name { get; set; }

        [StringLength(100)]
        public string Region { get; set; }

        [Required]
        [StringLength(100)]
        public string Country { get; set; }

        [StringLength(3)]
        public string CountryCode { get; set; }

        [Required]
        [Range(-90, 90)]
        public double Latitude { get; set; }

        [Required]
        [Range(-180, 180)]
        public double Longitude { get; set; }

        [StringLength(50)]
        public string TimeZone { get; set; }

        [Range(0, int.MaxValue)]
        public int? Population { get; set; }

        public double? Elevation { get; set; }
    }

    /// <summary>
    /// DTO para atualização de localização
    /// </summary>
    public class UpdateLocationDto
    {
        [StringLength(100, MinimumLength = 2)]
        public string Name { get; set; }

        [StringLength(100)]
        public string Region { get; set; }

        [StringLength(100)]
        public string Country { get; set; }

        [StringLength(3)]
        public string CountryCode { get; set; }

        [Range(-90, 90)]
        public double? Latitude { get; set; }

        [Range(-180, 180)]
        public double? Longitude { get; set; }

        [StringLength(50)]
        public string TimeZone { get; set; }

        [Range(0, int.MaxValue)]
        public int? Population { get; set; }

        public double? Elevation { get; set; }
    }
}

