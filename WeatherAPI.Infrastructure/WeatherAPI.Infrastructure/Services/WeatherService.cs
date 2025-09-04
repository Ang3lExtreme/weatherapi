using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WeatherAPI.Core.Exceptions;
using WeatherAPI.Core.Interfaces;
using WeatherAPI.Core.Models;

namespace WeatherAPI.Infrastructure.Services
{
    /// <summary>
    /// Serviço principal para operações meteorológicas
    /// Orquestra chamadas para APIs externas, cache e persistência
    /// </summary>
    public class WeatherService : IWeatherService
    {
        private readonly ILocationService _locationService;
        private readonly IWeatherCacheService _cacheService;
        private readonly IList<IExternalWeatherApiService> _externalServices;
        private readonly TimeSpan _currentWeatherCacheDuration = TimeSpan.FromMinutes(15);
        private readonly TimeSpan _forecastCacheDuration = TimeSpan.FromHours(2);
        private readonly TimeSpan _alertsCacheDuration = TimeSpan.FromMinutes(30);

        public WeatherService(
            ILocationService locationService,
            IWeatherCacheService cacheService,
            IEnumerable<IExternalWeatherApiService> externalServices)
        {
            _locationService = locationService ?? throw new ArgumentNullException(nameof(locationService));
            _cacheService = cacheService ?? throw new ArgumentNullException(nameof(cacheService));
            _externalServices = externalServices?.ToList() ?? throw new ArgumentNullException(nameof(externalServices));

            if (!_externalServices.Any())
            {
                throw new ArgumentException("At least one external weather service must be provided", nameof(externalServices));
            }
        }

        public async Task<WeatherData> GetCurrentWeatherAsync(int locationId)
        {
            var location = await _locationService.GetLocationByIdAsync(locationId);
            if (location == null)
            {
                throw new LocationNotFoundException($"Location with ID {locationId}");
            }

            return await GetCurrentWeatherByCoordinatesAsync(location.Latitude, location.Longitude);
        }

        public async Task<WeatherData> GetCurrentWeatherByCoordinatesAsync(double latitude, double longitude)
        {
            ValidateCoordinates(latitude, longitude);

            var cacheKey = $"current_weather_{latitude:F4}_{longitude:F4}";
            
            // Tentar obter do cache primeiro
            var cachedData = await _cacheService.GetAsync<WeatherData>(cacheKey);
            if (cachedData != null && cachedData.IsDataFresh())
            {
                return cachedData;
            }

            // Buscar dados de APIs externas com fallback
            var weatherData = await GetWeatherDataWithFallback(latitude, longitude);
            
            // Definir localização se disponível
            var location = await _locationService.GetLocationByCoordinatesAsync(latitude, longitude);
            if (location != null)
            {
                weatherData.LocationId = location.Id;
                weatherData.Location = location;
            }

            // Armazenar no cache
            await _cacheService.SetAsync(cacheKey, weatherData, _currentWeatherCacheDuration);

            return weatherData;
        }

        public async Task<WeatherForecast> GetForecastAsync(int locationId, int days = 5)
        {
            var location = await _locationService.GetLocationByIdAsync(locationId);
            if (location == null)
            {
                throw new LocationNotFoundException($"Location with ID {locationId}");
            }

            return await GetForecastByCoordinatesAsync(location.Latitude, location.Longitude, days);
        }

        public async Task<WeatherForecast> GetForecastByCoordinatesAsync(double latitude, double longitude, int days = 5)
        {
            ValidateCoordinates(latitude, longitude);
            ValidateForecastDays(days);

            var cacheKey = $"forecast_{latitude:F4}_{longitude:F4}_{days}";
            
            // Tentar obter do cache primeiro
            var cachedForecast = await _cacheService.GetAsync<WeatherForecast>(cacheKey);
            if (cachedForecast != null && cachedForecast.IsValid())
            {
                return cachedForecast;
            }

            // Buscar previsão de APIs externas com fallback
            var forecast = await GetForecastWithFallback(latitude, longitude, days);
            
            // Definir localização se disponível
            var location = await _locationService.GetLocationByCoordinatesAsync(latitude, longitude);
            if (location != null)
            {
                forecast.LocationId = location.Id;
                forecast.Location = location;
            }

            // Armazenar no cache
            await _cacheService.SetAsync(cacheKey, forecast, _forecastCacheDuration);

            return forecast;
        }

        public async Task<IEnumerable<WeatherData>> GetHistoricalWeatherAsync(int locationId, DateTime startDate, DateTime endDate)
        {
            var location = await _locationService.GetLocationByIdAsync(locationId);
            if (location == null)
            {
                throw new LocationNotFoundException($"Location with ID {locationId}");
            }

            ValidateDateRange(startDate, endDate);

            // Para dados históricos, normalmente consultaríamos um banco de dados
            // Como este é um exemplo, vamos simular alguns dados
            var historicalData = new List<WeatherData>();
            var currentDate = startDate.Date;

            while (currentDate <= endDate.Date)
            {
                // Simular dados históricos baseados na localização
                var weatherData = await SimulateHistoricalData(location, currentDate);
                historicalData.Add(weatherData);
                currentDate = currentDate.AddDays(1);
            }

            return historicalData;
        }

        public async Task<IEnumerable<WeatherAlert>> GetActiveAlertsAsync(int locationId)
        {
            var location = await _locationService.GetLocationByIdAsync(locationId);
            if (location == null)
            {
                throw new LocationNotFoundException($"Location with ID {locationId}");
            }

            var cacheKey = $"alerts_{location.Latitude:F4}_{location.Longitude:F4}";
            
            // Tentar obter do cache primeiro
            var cachedAlerts = await _cacheService.GetAsync<List<WeatherAlert>>(cacheKey);
            if (cachedAlerts != null)
            {
                return cachedAlerts.Where(a => a.IsCurrentlyActive());
            }

            // Buscar alertas de APIs externas com fallback
            var alerts = await GetAlertsWithFallback(location.Latitude, location.Longitude);
            var alertsList = alerts.ToList();
            
            // Definir localização para todos os alertas
            foreach (var alert in alertsList)
            {
                alert.LocationId = locationId;
                alert.Location = location;
            }

            // Armazenar no cache
            await _cacheService.SetAsync(cacheKey, alertsList, _alertsCacheDuration);

            return alertsList.Where(a => a.IsCurrentlyActive());
        }

        private async Task<WeatherData> GetWeatherDataWithFallback(double latitude, double longitude)
        {
            var exceptions = new List<Exception>();

            foreach (var service in _externalServices.Where(s => s.IsAvailable))
            {
                try
                {
                    var data = await service.GetCurrentWeatherAsync(latitude, longitude);
                    if (data != null)
                    {
                        return data;
                    }
                }
                catch (Exception ex)
                {
                    exceptions.Add(ex);
                    // Log do erro seria feito aqui em um ambiente real
                    continue;
                }
            }

            // Se chegou aqui, todos os serviços falharam
            var aggregateException = new AggregateException("All weather services failed", exceptions);
            throw new ServiceUnavailableException("Weather data is temporarily unavailable", aggregateException);
        }

        private async Task<WeatherForecast> GetForecastWithFallback(double latitude, double longitude, int days)
        {
            var exceptions = new List<Exception>();

            foreach (var service in _externalServices.Where(s => s.IsAvailable))
            {
                try
                {
                    var forecast = await service.GetForecastAsync(latitude, longitude, days);
                    if (forecast != null)
                    {
                        return forecast;
                    }
                }
                catch (Exception ex)
                {
                    exceptions.Add(ex);
                    continue;
                }
            }

            var aggregateException = new AggregateException("All forecast services failed", exceptions);
            throw new ServiceUnavailableException("Forecast data is temporarily unavailable", aggregateException);
        }

        private async Task<IEnumerable<WeatherAlert>> GetAlertsWithFallback(double latitude, double longitude)
        {
            var allAlerts = new List<WeatherAlert>();
            var exceptions = new List<Exception>();

            foreach (var service in _externalServices.Where(s => s.IsAvailable))
            {
                try
                {
                    var alerts = await service.GetAlertsAsync(latitude, longitude);
                    if (alerts != null)
                    {
                        allAlerts.AddRange(alerts);
                    }
                }
                catch (Exception ex)
                {
                    exceptions.Add(ex);
                    continue;
                }
            }

            // Para alertas, retornamos o que conseguimos obter, mesmo que alguns serviços tenham falhado
            return allAlerts.Distinct().ToList();
        }

        private async Task<WeatherData> SimulateHistoricalData(Location location, DateTime date)
        {
            // Simular dados históricos baseados na localização e data
            var random = new Random(date.GetHashCode() + location.Id);
            var baseTemp = GetBaseTemperatureForLocation(location.Latitude);
            var seasonalVariation = GetSeasonalVariation(date);
            
            return new WeatherData
            {
                LocationId = location.Id,
                Location = location,
                ObservationTime = date.AddHours(12), // Meio-dia
                LocalTime = date.AddHours(12),
                Temperature = Math.Round(baseTemp + seasonalVariation + (random.NextDouble() * 10 - 5), 1),
                FeelsLike = Math.Round(baseTemp + seasonalVariation + (random.NextDouble() * 8 - 4), 1),
                Humidity = random.Next(30, 90),
                Pressure = Math.Round(1013.25 + (random.NextDouble() * 40 - 20), 1),
                Visibility = Math.Round(random.NextDouble() * 15 + 5, 1),
                UvIndex = Math.Round(random.NextDouble() * 10, 1),
                Description = "Dados históricos simulados",
                WindSpeed = Math.Round(random.NextDouble() * 25, 1),
                WindDegree = random.Next(0, 360),
                Precipitation24h = Math.Round(random.NextDouble() * 5, 1),
                CloudCover = random.Next(0, 100),
                DewPoint = Math.Round(baseTemp - random.NextDouble() * 10, 1),
                DataSource = "Historical Simulation",
                CreatedAt = DateTime.UtcNow
            };
        }

        private double GetBaseTemperatureForLocation(double latitude)
        {
            var absLat = Math.Abs(latitude);
            return absLat switch
            {
                < 10 => 28,      // Tropical
                < 23.5 => 25,    // Subtropical  
                < 35 => 20,      // Temperado quente
                < 50 => 15,      // Temperado
                < 66.5 => 5,     // Subártico
                _ => -10         // Ártico
            };
        }

        private double GetSeasonalVariation(DateTime date)
        {
            var dayOfYear = date.DayOfYear;
            var seasonalFactor = Math.Sin(2 * Math.PI * (dayOfYear - 81) / 365.25);
            return seasonalFactor * 8; // Variação de ±8 graus
        }

        private void ValidateCoordinates(double latitude, double longitude)
        {
            if (latitude < -90 || latitude > 90)
            {
                throw new InvalidParametersException("latitude", "Must be between -90 and 90");
            }

            if (longitude < -180 || longitude > 180)
            {
                throw new InvalidParametersException("longitude", "Must be between -180 and 180");
            }
        }

        private void ValidateForecastDays(int days)
        {
            if (days < 1 || days > 7)
            {
                throw new InvalidParametersException("days", "Must be between 1 and 7");
            }
        }

        private void ValidateDateRange(DateTime startDate, DateTime endDate)
        {
            if (startDate > endDate)
            {
                throw new InvalidParametersException("dateRange", "Start date must be before end date");
            }

            if (endDate > DateTime.UtcNow.Date)
            {
                throw new InvalidParametersException("endDate", "End date cannot be in the future");
            }

            var maxHistoryDays = 30; // Limite de 30 dias para dados históricos
            if ((endDate - startDate).TotalDays > maxHistoryDays)
            {
                throw new InvalidParametersException("dateRange", $"Date range cannot exceed {maxHistoryDays} days");
            }
        }
    }
}

