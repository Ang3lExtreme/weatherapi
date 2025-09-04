using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WeatherAPI.Application.DTOs;
using WeatherAPI.Core.Exceptions;
using WeatherAPI.Core.Interfaces;
using WeatherAPI.Core.Models;

namespace WeatherAPI.WebAPI.Controllers
{
    /// <summary>
    /// Controlador principal para operações meteorológicas
    /// </summary>
    [ApiController]
    [Route("api/v1/[controller]")]
    [Produces("application/json")]
    public class WeatherController : ControllerBase
    {
        private readonly IWeatherService _weatherService;
        private readonly ILocationService _locationService;

        public WeatherController(IWeatherService weatherService, ILocationService locationService)
        {
            _weatherService = weatherService ?? throw new ArgumentNullException(nameof(weatherService));
            _locationService = locationService ?? throw new ArgumentNullException(nameof(locationService));
        }

        /// <summary>
        /// Obtém os dados meteorológicos atuais para uma localização específica
        /// </summary>
        /// <param name="locationId">ID da localização</param>
        /// <returns>Dados meteorológicos atuais</returns>
        [HttpGet("current/location/{locationId:int}")]
        [ProducesResponseType(typeof(CurrentWeatherDto), 200)]
        [ProducesResponseType(typeof(ApiErrorResponseDto), 400)]
        [ProducesResponseType(typeof(ApiErrorResponseDto), 404)]
        [ProducesResponseType(typeof(ApiErrorResponseDto), 500)]
        public async Task<ActionResult<CurrentWeatherDto>> GetCurrentWeatherByLocation(int locationId)
        {
            try
            {
                var weatherData = await _weatherService.GetCurrentWeatherAsync(locationId);
                var dto = MapToCurrentWeatherDto(weatherData);
                return Ok(dto);
            }
            catch (LocationNotFoundException ex)
            {
                return NotFound(CreateErrorResponse("LOCATION_NOT_FOUND", ex.Message));
            }
            catch (ServiceUnavailableException ex)
            {
                return StatusCode(503, CreateErrorResponse("SERVICE_UNAVAILABLE", ex.Message));
            }
            catch (Exception ex)
            {
                return StatusCode(500, CreateErrorResponse("INTERNAL_ERROR", "An unexpected error occurred"));
            }
        }

        /// <summary>
        /// Obtém os dados meteorológicos atuais por coordenadas geográficas
        /// </summary>
        /// <param name="request">Coordenadas (latitude e longitude)</param>
        /// <returns>Dados meteorológicos atuais</returns>
        [HttpPost("current/coordinates")]
        [ProducesResponseType(typeof(CurrentWeatherDto), 200)]
        [ProducesResponseType(typeof(ApiErrorResponseDto), 400)]
        [ProducesResponseType(typeof(ApiErrorResponseDto), 500)]
        public async Task<ActionResult<CurrentWeatherDto>> GetCurrentWeatherByCoordinates([FromBody] CoordinatesRequestDto request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(CreateValidationErrorResponse());
            }

            try
            {
                var weatherData = await _weatherService.GetCurrentWeatherByCoordinatesAsync(request.Latitude, request.Longitude);
                var dto = MapToCurrentWeatherDto(weatherData);
                return Ok(dto);
            }
            catch (InvalidParametersException ex)
            {
                return BadRequest(CreateErrorResponse("INVALID_PARAMETERS", ex.Message));
            }
            catch (ServiceUnavailableException ex)
            {
                return StatusCode(503, CreateErrorResponse("SERVICE_UNAVAILABLE", ex.Message));
            }
            catch (Exception ex)
            {
                return StatusCode(500, CreateErrorResponse("INTERNAL_ERROR", "An unexpected error occurred"));
            }
        }

        /// <summary>
        /// Obtém a previsão meteorológica para uma localização específica
        /// </summary>
        /// <param name="locationId">ID da localização</param>
        /// <param name="days">Número de dias de previsão (1-7)</param>
        /// <returns>Previsão meteorológica</returns>
        [HttpGet("forecast/location/{locationId:int}")]
        [ProducesResponseType(typeof(WeatherForecastDto), 200)]
        [ProducesResponseType(typeof(ApiErrorResponseDto), 400)]
        [ProducesResponseType(typeof(ApiErrorResponseDto), 404)]
        [ProducesResponseType(typeof(ApiErrorResponseDto), 500)]
        public async Task<ActionResult<WeatherForecastDto>> GetForecastByLocation(int locationId, [FromQuery] int days = 5)
        {
            if (days < 1 || days > 7)
            {
                return BadRequest(CreateErrorResponse("INVALID_PARAMETERS", "Days must be between 1 and 7"));
            }

            try
            {
                var forecast = await _weatherService.GetForecastAsync(locationId, days);
                var dto = MapToWeatherForecastDto(forecast);
                return Ok(dto);
            }
            catch (LocationNotFoundException ex)
            {
                return NotFound(CreateErrorResponse("LOCATION_NOT_FOUND", ex.Message));
            }
            catch (ServiceUnavailableException ex)
            {
                return StatusCode(503, CreateErrorResponse("SERVICE_UNAVAILABLE", ex.Message));
            }
            catch (Exception ex)
            {
                return StatusCode(500, CreateErrorResponse("INTERNAL_ERROR", "An unexpected error occurred"));
            }
        }

        /// <summary>
        /// Obtém a previsão meteorológica por coordenadas geográficas
        /// </summary>
        /// <param name="request">Coordenadas e número de dias</param>
        /// <returns>Previsão meteorológica</returns>
        [HttpPost("forecast/coordinates")]
        [ProducesResponseType(typeof(WeatherForecastDto), 200)]
        [ProducesResponseType(typeof(ApiErrorResponseDto), 400)]
        [ProducesResponseType(typeof(ApiErrorResponseDto), 500)]
        public async Task<ActionResult<WeatherForecastDto>> GetForecastByCoordinates([FromBody] ForecastRequestDto request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(CreateValidationErrorResponse());
            }

            try
            {
                var forecast = await _weatherService.GetForecastByCoordinatesAsync(request.Latitude, request.Longitude, request.Days);
                var dto = MapToWeatherForecastDto(forecast);
                return Ok(dto);
            }
            catch (InvalidParametersException ex)
            {
                return BadRequest(CreateErrorResponse("INVALID_PARAMETERS", ex.Message));
            }
            catch (ServiceUnavailableException ex)
            {
                return StatusCode(503, CreateErrorResponse("SERVICE_UNAVAILABLE", ex.Message));
            }
            catch (Exception ex)
            {
                return StatusCode(500, CreateErrorResponse("INTERNAL_ERROR", "An unexpected error occurred"));
            }
        }

        /// <summary>
        /// Obtém dados meteorológicos históricos para uma localização
        /// </summary>
        /// <param name="locationId">ID da localização</param>
        /// <param name="request">Período de consulta</param>
        /// <returns>Dados históricos</returns>
        [HttpPost("history/location/{locationId:int}")]
        [ProducesResponseType(typeof(HistoricalWeatherDto), 200)]
        [ProducesResponseType(typeof(ApiErrorResponseDto), 400)]
        [ProducesResponseType(typeof(ApiErrorResponseDto), 404)]
        [ProducesResponseType(typeof(ApiErrorResponseDto), 500)]
        public async Task<ActionResult<HistoricalWeatherDto>> GetHistoricalWeather(int locationId, [FromBody] HistoricalRequestDto request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(CreateValidationErrorResponse());
            }

            try
            {
                var historicalData = await _weatherService.GetHistoricalWeatherAsync(locationId, request.StartDate, request.EndDate);
                var dto = MapToHistoricalWeatherDto(historicalData, locationId);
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

        /// <summary>
        /// Obtém alertas meteorológicos ativos para uma localização
        /// </summary>
        /// <param name="locationId">ID da localização</param>
        /// <returns>Lista de alertas ativos</returns>
        [HttpGet("alerts/location/{locationId:int}")]
        [ProducesResponseType(typeof(List<WeatherAlertDto>), 200)]
        [ProducesResponseType(typeof(ApiErrorResponseDto), 404)]
        [ProducesResponseType(typeof(ApiErrorResponseDto), 500)]
        public async Task<ActionResult<List<WeatherAlertDto>>> GetActiveAlerts(int locationId)
        {
            try
            {
                var alerts = await _weatherService.GetActiveAlertsAsync(locationId);
                var dtos = alerts.Select(MapToWeatherAlertDto).ToList();
                return Ok(dtos);
            }
            catch (LocationNotFoundException ex)
            {
                return NotFound(CreateErrorResponse("LOCATION_NOT_FOUND", ex.Message));
            }
            catch (Exception ex)
            {
                return StatusCode(500, CreateErrorResponse("INTERNAL_ERROR", "An unexpected error occurred"));
            }
        }

        // Métodos de mapeamento privados
        private CurrentWeatherDto MapToCurrentWeatherDto(WeatherData weatherData)
        {
            return new CurrentWeatherDto
            {
                Location = weatherData.Location != null ? MapToLocationDto(weatherData.Location) : null,
                ObservationTime = weatherData.ObservationTime,
                LocalTime = weatherData.LocalTime,
                Temperature = weatherData.Temperature,
                TemperatureFahrenheit = weatherData.GetTemperatureInFahrenheit(),
                FeelsLike = weatherData.FeelsLike,
                FeelsLikeFahrenheit = (weatherData.FeelsLike * 9 / 5) + 32,
                Humidity = weatherData.Humidity,
                Pressure = weatherData.Pressure,
                Visibility = weatherData.Visibility,
                UvIndex = weatherData.UvIndex,
                UvDescription = GetUvDescription(weatherData.UvIndex),
                Condition = weatherData.Condition,
                Description = weatherData.Description,
                IconUrl = weatherData.IconUrl,
                Wind = new WindDto
                {
                    Speed = weatherData.WindSpeed,
                    SpeedMph = weatherData.GetWindSpeedInMph(),
                    Degree = weatherData.WindDegree,
                    Direction = weatherData.WindDirection,
                    DirectionText = weatherData.WindDirection.ToString(),
                    Intensity = weatherData.GetWindIntensity(),
                    IntensityText = weatherData.GetWindIntensity().ToString(),
                    Gust = weatherData.WindGust
                },
                Precipitation24h = weatherData.Precipitation24h,
                CloudCover = weatherData.CloudCover,
                DewPoint = weatherData.DewPoint,
                DataSource = weatherData.DataSource,
                IsDataFresh = weatherData.IsDataFresh()
            };
        }

        private WeatherForecastDto MapToWeatherForecastDto(Core.Models.WeatherForecast forecast)
        {
            return new WeatherForecastDto
            {
                Location = forecast.Location != null ? MapToLocationDto(forecast.Location) : null,
                GeneratedAt = forecast.GeneratedAt,
                ValidFrom = forecast.ValidFrom,
                ValidTo = forecast.ValidTo,
                DataSource = forecast.DataSource,
                IsValid = forecast.IsValid(),
                DailyForecasts = forecast.DailyForecasts?.Select(MapToDailyForecastDto).ToList() ?? new List<DailyForecastDto>()
            };
        }

        private DailyForecastDto MapToDailyForecastDto(DailyForecast daily)
        {
            return new DailyForecastDto
            {
                Date = daily.Date,
                DayOfWeek = daily.Date.ToString("dddd"),
                Temperature = new TemperatureDto
                {
                    Max = daily.MaxTemperature,
                    Min = daily.MinTemperature,
                    Avg = daily.AvgTemperature,
                    MaxFahrenheit = (daily.MaxTemperature * 9 / 5) + 32,
                    MinFahrenheit = (daily.MinTemperature * 9 / 5) + 32,
                    AvgFahrenheit = (daily.AvgTemperature * 9 / 5) + 32,
                    Range = daily.GetTemperatureRange()
                },
                Condition = daily.Condition,
                Description = daily.Description,
                IconUrl = daily.IconUrl,
                ChanceOfRain = daily.ChanceOfRain,
                ExpectedRainfall = daily.ExpectedRainfall,
                Wind = new WindDto
                {
                    Speed = daily.MaxWindSpeed,
                    SpeedMph = daily.MaxWindSpeed * 0.621371,
                    Direction = daily.WindDirection,
                    DirectionText = daily.WindDirection.ToString()
                },
                AvgHumidity = daily.AvgHumidity,
                MaxUvIndex = daily.MaxUvIndex,
                UvDescription = GetUvDescription(daily.MaxUvIndex),
                Sunrise = daily.Sunrise,
                Sunset = daily.Sunset,
                MoonPhase = daily.MoonPhase,
                HourlyForecasts = daily.HourlyForecasts?.Select(MapToHourlyForecastDto).ToList() ?? new List<HourlyForecastDto>()
            };
        }

        private HourlyForecastDto MapToHourlyForecastDto(HourlyForecast hourly)
        {
            return new HourlyForecastDto
            {
                DateTime = hourly.DateTime,
                Time = hourly.DateTime.ToString("HH:mm"),
                Temperature = hourly.Temperature,
                TemperatureFahrenheit = (hourly.Temperature * 9 / 5) + 32,
                FeelsLike = hourly.FeelsLike,
                Condition = hourly.Condition,
                Description = hourly.Description,
                ChanceOfRain = hourly.ChanceOfRain,
                Wind = new WindDto
                {
                    Speed = hourly.WindSpeed,
                    SpeedMph = hourly.WindSpeed * 0.621371,
                    Direction = hourly.WindDirection,
                    DirectionText = hourly.WindDirection.ToString()
                },
                Humidity = hourly.Humidity,
                Pressure = hourly.Pressure,
                CloudCover = hourly.CloudCover,
                UvIndex = hourly.UvIndex
            };
        }

        private WeatherAlertDto MapToWeatherAlertDto(WeatherAlert alert)
        {
            return new WeatherAlertDto
            {
                Id = alert.Id,
                Location = alert.Location != null ? MapToLocationDto(alert.Location) : null,
                Title = alert.Title,
                Description = alert.Description,
                AlertType = alert.AlertType,
                AlertTypeText = alert.GetAlertTypeText(),
                Severity = alert.Severity,
                SeverityText = alert.GetSeverityText(),
                SeverityColor = alert.GetSeverityColor(),
                RelatedCondition = alert.RelatedCondition,
                StartTime = alert.StartTime,
                EndTime = alert.EndTime,
                IssuedAt = alert.IssuedAt,
                IssuedBy = alert.IssuedBy,
                SafetyInstructions = alert.SafetyInstructions,
                AffectedAreas = alert.AffectedAreas,
                MoreInfoUrl = alert.MoreInfoUrl,
                IsActive = alert.IsActive,
                IsCurrentlyActive = alert.IsCurrentlyActive(),
                IsExpiringSoon = alert.IsExpiringSoon(),
                Duration = alert.GetDuration(),
                DataSource = alert.DataSource
            };
        }

        private HistoricalWeatherDto MapToHistoricalWeatherDto(IEnumerable<WeatherData> historicalData, int locationId)
        {
            var dataList = historicalData.ToList();
            var location = dataList.FirstOrDefault()?.Location;

            return new HistoricalWeatherDto
            {
                Location = location != null ? MapToLocationDto(location) : null,
                StartDate = dataList.Min(d => d.ObservationTime.Date),
                EndDate = dataList.Max(d => d.ObservationTime.Date),
                DailyData = dataList.Select(MapToDailyHistoricalDataDto).ToList(),
                Summary = CalculateWeatherSummary(dataList)
            };
        }

        private DailyHistoricalDataDto MapToDailyHistoricalDataDto(WeatherData data)
        {
            return new DailyHistoricalDataDto
            {
                Date = data.ObservationTime.Date,
                Temperature = data.Temperature,
                FeelsLike = data.FeelsLike,
                Humidity = data.Humidity,
                Pressure = data.Pressure,
                Description = data.Description,
                WindSpeed = data.WindSpeed,
                WindDirection = data.WindDirection,
                Precipitation24h = data.Precipitation24h,
                CloudCover = data.CloudCover
            };
        }

        private WeatherSummaryDto CalculateWeatherSummary(List<WeatherData> data)
        {
            if (!data.Any()) return new WeatherSummaryDto();

            return new WeatherSummaryDto
            {
                AvgTemperature = Math.Round(data.Average(d => d.Temperature), 1),
                MaxTemperature = data.Max(d => d.Temperature),
                MinTemperature = data.Min(d => d.Temperature),
                TotalPrecipitation = Math.Round(data.Sum(d => d.Precipitation24h), 1),
                AvgHumidity = Math.Round(data.Average(d => d.Humidity), 0),
                AvgWindSpeed = Math.Round(data.Average(d => d.WindSpeed), 1),
                TotalDays = data.Count,
                RainyDays = data.Count(d => d.Precipitation24h > 0),
                SunnyDays = data.Count(d => d.CloudCover < 30),
                CloudyDays = data.Count(d => d.CloudCover >= 70)
            };
        }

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

        private string GetUvDescription(double uvIndex)
        {
            return uvIndex switch
            {
                < 3 => "Baixo",
                < 6 => "Moderado",
                < 8 => "Alto",
                < 11 => "Muito Alto",
                _ => "Extremo"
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
}

