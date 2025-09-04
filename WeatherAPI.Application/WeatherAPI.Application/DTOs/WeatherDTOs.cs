using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using WeatherAPI.Core.Enums;

namespace WeatherAPI.Application.DTOs
{
    /// <summary>
    /// DTO para dados meteorológicos atuais
    /// </summary>
    public class CurrentWeatherDto
    {
        public LocationDto Location { get; set; }
        public DateTime ObservationTime { get; set; }
        public DateTime LocalTime { get; set; }
        public double Temperature { get; set; }
        public double TemperatureFahrenheit { get; set; }
        public double FeelsLike { get; set; }
        public double FeelsLikeFahrenheit { get; set; }
        public int Humidity { get; set; }
        public double Pressure { get; set; }
        public double Visibility { get; set; }
        public double UvIndex { get; set; }
        public string UvDescription { get; set; }
        public WeatherCondition Condition { get; set; }
        public string Description { get; set; }
        public string IconUrl { get; set; }
        public WindDto Wind { get; set; }
        public double Precipitation24h { get; set; }
        public int CloudCover { get; set; }
        public double DewPoint { get; set; }
        public string DataSource { get; set; }
        public bool IsDataFresh { get; set; }
    }

    /// <summary>
    /// DTO para informações de vento
    /// </summary>
    public class WindDto
    {
        public double Speed { get; set; }
        public double SpeedMph { get; set; }
        public int Degree { get; set; }
        public WindDirection Direction { get; set; }
        public string DirectionText { get; set; }
        public WindIntensity Intensity { get; set; }
        public string IntensityText { get; set; }
        public double? Gust { get; set; }
    }

    /// <summary>
    /// DTO para localização
    /// </summary>
    public class LocationDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Region { get; set; }
        public string Country { get; set; }
        public string CountryCode { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public string TimeZone { get; set; }
        public int? Population { get; set; }
        public double? Elevation { get; set; }
    }

    /// <summary>
    /// DTO para previsão meteorológica
    /// </summary>
    public class WeatherForecastDto
    {
        public LocationDto Location { get; set; }
        public DateTime GeneratedAt { get; set; }
        public DateTime ValidFrom { get; set; }
        public DateTime ValidTo { get; set; }
        public string DataSource { get; set; }
        public List<DailyForecastDto> DailyForecasts { get; set; }
        public bool IsValid { get; set; }
    }

    /// <summary>
    /// DTO para previsão diária
    /// </summary>
    public class DailyForecastDto
    {
        public DateTime Date { get; set; }
        public string DayOfWeek { get; set; }
        public TemperatureDto Temperature { get; set; }
        public WeatherCondition Condition { get; set; }
        public string Description { get; set; }
        public string IconUrl { get; set; }
        public int ChanceOfRain { get; set; }
        public double ExpectedRainfall { get; set; }
        public WindDto Wind { get; set; }
        public int AvgHumidity { get; set; }
        public double MaxUvIndex { get; set; }
        public string UvDescription { get; set; }
        public TimeSpan? Sunrise { get; set; }
        public TimeSpan? Sunset { get; set; }
        public string MoonPhase { get; set; }
        public List<HourlyForecastDto> HourlyForecasts { get; set; }
    }

    /// <summary>
    /// DTO para temperaturas
    /// </summary>
    public class TemperatureDto
    {
        public double Max { get; set; }
        public double Min { get; set; }
        public double Avg { get; set; }
        public double MaxFahrenheit { get; set; }
        public double MinFahrenheit { get; set; }
        public double AvgFahrenheit { get; set; }
        public double Range { get; set; }
    }

    /// <summary>
    /// DTO para previsão por hora
    /// </summary>
    public class HourlyForecastDto
    {
        public DateTime DateTime { get; set; }
        public string Time { get; set; }
        public double Temperature { get; set; }
        public double TemperatureFahrenheit { get; set; }
        public double FeelsLike { get; set; }
        public WeatherCondition Condition { get; set; }
        public string Description { get; set; }
        public int ChanceOfRain { get; set; }
        public WindDto Wind { get; set; }
        public int Humidity { get; set; }
        public double Pressure { get; set; }
        public int CloudCover { get; set; }
        public double UvIndex { get; set; }
    }

    /// <summary>
    /// DTO para alerta meteorológico
    /// </summary>
    public class WeatherAlertDto
    {
        public int Id { get; set; }
        public LocationDto Location { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public AlertType AlertType { get; set; }
        public string AlertTypeText { get; set; }
        public AlertSeverity Severity { get; set; }
        public string SeverityText { get; set; }
        public string SeverityColor { get; set; }
        public WeatherCondition RelatedCondition { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public DateTime IssuedAt { get; set; }
        public string IssuedBy { get; set; }
        public string SafetyInstructions { get; set; }
        public string AffectedAreas { get; set; }
        public string MoreInfoUrl { get; set; }
        public bool IsActive { get; set; }
        public bool IsCurrentlyActive { get; set; }
        public bool IsExpiringSoon { get; set; }
        public TimeSpan Duration { get; set; }
        public string DataSource { get; set; }
    }

    /// <summary>
    /// DTO para dados meteorológicos históricos
    /// </summary>
    public class HistoricalWeatherDto
    {
        public LocationDto Location { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public List<DailyHistoricalDataDto> DailyData { get; set; }
        public WeatherSummaryDto Summary { get; set; }
    }

    /// <summary>
    /// DTO para dados históricos diários
    /// </summary>
    public class DailyHistoricalDataDto
    {
        public DateTime Date { get; set; }
        public double Temperature { get; set; }
        public double FeelsLike { get; set; }
        public int Humidity { get; set; }
        public double Pressure { get; set; }
        public string Description { get; set; }
        public double WindSpeed { get; set; }
        public WindDirection WindDirection { get; set; }
        public double Precipitation24h { get; set; }
        public int CloudCover { get; set; }
    }

    /// <summary>
    /// DTO para resumo meteorológico
    /// </summary>
    public class WeatherSummaryDto
    {
        public double AvgTemperature { get; set; }
        public double MaxTemperature { get; set; }
        public double MinTemperature { get; set; }
        public double TotalPrecipitation { get; set; }
        public double AvgHumidity { get; set; }
        public double AvgWindSpeed { get; set; }
        public int TotalDays { get; set; }
        public int RainyDays { get; set; }
        public int SunnyDays { get; set; }
        public int CloudyDays { get; set; }
    }

    /// <summary>
    /// DTO para requisição de busca de localização
    /// </summary>
    public class LocationSearchRequestDto
    {
        [Required]
        [StringLength(100, MinimumLength = 2)]
        public string Query { get; set; }

        [Range(1, 50)]
        public int Limit { get; set; } = 10;
    }

    /// <summary>
    /// DTO para requisição de clima por coordenadas
    /// </summary>
    public class CoordinatesRequestDto
    {
        [Required]
        [Range(-90, 90)]
        public double Latitude { get; set; }

        [Required]
        [Range(-180, 180)]
        public double Longitude { get; set; }
    }

    /// <summary>
    /// DTO para requisição de previsão
    /// </summary>
    public class ForecastRequestDto : CoordinatesRequestDto
    {
        [Range(1, 7)]
        public int Days { get; set; } = 5;
    }

    /// <summary>
    /// DTO para requisição de dados históricos
    /// </summary>
    public class HistoricalRequestDto : CoordinatesRequestDto
    {
        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }
    }

    /// <summary>
    /// DTO para resposta de erro da API
    /// </summary>
    public class ApiErrorResponseDto
    {
        public string ErrorCode { get; set; }
        public string Message { get; set; }
        public string Details { get; set; }
        public DateTime Timestamp { get; set; }
        public string TraceId { get; set; }
        public Dictionary<string, string[]> ValidationErrors { get; set; }

        public ApiErrorResponseDto()
        {
            Timestamp = DateTime.UtcNow;
            ValidationErrors = new Dictionary<string, string[]>();
        }
    }

    /// <summary>
    /// DTO para resposta paginada
    /// </summary>
    public class PagedResponseDto<T>
    {
        public List<T> Data { get; set; }
        public int TotalCount { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalPages { get; set; }
        public bool HasNextPage { get; set; }
        public bool HasPreviousPage { get; set; }

        public PagedResponseDto()
        {
            Data = new List<T>();
        }

        public PagedResponseDto(List<T> data, int totalCount, int pageNumber, int pageSize)
        {
            Data = data ?? new List<T>();
            TotalCount = totalCount;
            PageNumber = pageNumber;
            PageSize = pageSize;
            TotalPages = (int)Math.Ceiling((double)totalCount / pageSize);
            HasNextPage = pageNumber < TotalPages;
            HasPreviousPage = pageNumber > 1;
        }
    }
}

