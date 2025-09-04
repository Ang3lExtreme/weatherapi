using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WeatherAPI.Core.Enums;
using WeatherAPI.Core.Exceptions;
using WeatherAPI.Core.Interfaces;
using WeatherAPI.Core.Models;

namespace WeatherAPI.Infrastructure.ExternalAPIs
{
    /// <summary>
    /// Implementação simulada do serviço OpenWeatherMap API
    /// Em um ambiente real, este serviço faria chamadas HTTP para a API externa
    /// </summary>
    public class OpenWeatherMapService : IExternalWeatherApiService
    {
        private readonly Random _random;
        private readonly Dictionary<string, WeatherCondition> _weatherPatterns;
        private readonly Dictionary<string, (double lat, double lon, string timezone)> _knownLocations;

        public string ProviderName => "OpenWeatherMap";
        public bool IsAvailable { get; private set; } = true;

        public OpenWeatherMapService()
        {
            _random = new Random();
            _weatherPatterns = new Dictionary<string, WeatherCondition>();
            _knownLocations = new Dictionary<string, (double, double, string)>();
            InitializeWeatherPatterns();
            InitializeKnownLocations();
        }

        public async Task<WeatherData> GetCurrentWeatherAsync(double latitude, double longitude)
        {
            // Simular delay de rede
            await Task.Delay(_random.Next(200, 800));

            // Simular falha ocasional da API (5% de chance)
            if (_random.NextDouble() < 0.05)
            {
                throw new ExternalApiException(ProviderName, "API temporarily unavailable", 503);
            }

            var location = FindNearestKnownLocation(latitude, longitude);
            var weatherData = GenerateRealisticWeatherData(latitude, longitude, location.timezone);
            
            return weatherData;
        }

        public async Task<WeatherForecast> GetForecastAsync(double latitude, double longitude, int days)
        {
            // Simular delay de rede
            await Task.Delay(_random.Next(300, 1000));

            if (days < 1 || days > 7)
            {
                throw new InvalidParametersException("days", "Must be between 1 and 7");
            }

            var location = FindNearestKnownLocation(latitude, longitude);
            var forecast = GenerateRealisticForecast(latitude, longitude, days, location.timezone);
            
            return forecast;
        }

        public async Task<IEnumerable<WeatherAlert>> GetAlertsAsync(double latitude, double longitude)
        {
            // Simular delay de rede
            await Task.Delay(_random.Next(100, 500));

            var alerts = new List<WeatherAlert>();
            
            // 20% de chance de ter alertas
            if (_random.NextDouble() < 0.2)
            {
                alerts.AddRange(GenerateRandomAlerts(latitude, longitude));
            }

            return alerts;
        }

        private void InitializeWeatherPatterns()
        {
            _weatherPatterns["tropical"] = WeatherCondition.PartlyCloudy;
            _weatherPatterns["temperate"] = WeatherCondition.Cloudy;
            _weatherPatterns["continental"] = WeatherCondition.Clear;
            _weatherPatterns["polar"] = WeatherCondition.LightSnow;
            _weatherPatterns["desert"] = WeatherCondition.Clear;
        }

        private void InitializeKnownLocations()
        {
            _knownLocations["sao_paulo"] = (-23.5505, -46.6333, "America/Sao_Paulo");
            _knownLocations["rio_janeiro"] = (-22.9068, -43.1729, "America/Sao_Paulo");
            _knownLocations["new_york"] = (40.7128, -74.0060, "America/New_York");
            _knownLocations["london"] = (51.5074, -0.1278, "Europe/London");
            _knownLocations["tokyo"] = (35.6762, 139.6503, "Asia/Tokyo");
            _knownLocations["sydney"] = (-33.8688, 151.2093, "Australia/Sydney");
            _knownLocations["paris"] = (48.8566, 2.3522, "Europe/Paris");
            _knownLocations["moscow"] = (55.7558, 37.6176, "Europe/Moscow");
            _knownLocations["beijing"] = (39.9042, 116.4074, "Asia/Shanghai");
            _knownLocations["mumbai"] = (19.0760, 72.8777, "Asia/Kolkata");
        }

        private (double lat, double lon, string timezone) FindNearestKnownLocation(double latitude, double longitude)
        {
            var nearest = _knownLocations.Values.First();
            var minDistance = CalculateDistance(latitude, longitude, nearest.lat, nearest.lon);

            foreach (var location in _knownLocations.Values)
            {
                var distance = CalculateDistance(latitude, longitude, location.lat, location.lon);
                if (distance < minDistance)
                {
                    minDistance = distance;
                    nearest = location;
                }
            }

            return nearest;
        }

        private double CalculateDistance(double lat1, double lon1, double lat2, double lon2)
        {
            const double earthRadius = 6371; // km
            var dLat = ToRadians(lat2 - lat1);
            var dLon = ToRadians(lon2 - lon1);
            
            var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                    Math.Cos(ToRadians(lat1)) * Math.Cos(ToRadians(lat2)) *
                    Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
            
            var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
            return earthRadius * c;
        }

        private double ToRadians(double degrees) => degrees * Math.PI / 180;

        private WeatherData GenerateRealisticWeatherData(double latitude, double longitude, string timezone)
        {
            var baseTemp = GetBaseTemperatureForLocation(latitude);
            var seasonalVariation = GetSeasonalVariation();
            var dailyVariation = GetDailyVariation();
            
            var temperature = baseTemp + seasonalVariation + dailyVariation;
            var condition = GetWeatherConditionForTemperature(temperature, latitude);
            
            return new WeatherData
            {
                LocationId = 0, // Será definido pelo serviço principal
                ObservationTime = DateTime.UtcNow,
                LocalTime = DateTime.UtcNow, // Em produção, seria convertido para o timezone local
                Temperature = Math.Round(temperature, 1),
                FeelsLike = Math.Round(temperature + _random.NextDouble() * 6 - 3, 1),
                Humidity = _random.Next(30, 95),
                Pressure = Math.Round(1013.25 + (_random.NextDouble() * 60 - 30), 1),
                Visibility = Math.Round(_random.NextDouble() * 20 + 5, 1),
                UvIndex = Math.Round(_random.NextDouble() * 11, 1),
                Condition = condition,
                Description = GetDescriptionForCondition(condition),
                IconUrl = GetIconUrlForCondition(condition),
                WindSpeed = Math.Round(_random.NextDouble() * 30, 1),
                WindDegree = _random.Next(0, 360),
                WindDirection = (WindDirection)(_random.Next(0, 16)),
                WindGust = _random.NextDouble() < 0.3 ? Math.Round(_random.NextDouble() * 50 + 20, 1) : null,
                Precipitation24h = GetPrecipitationForCondition(condition),
                CloudCover = GetCloudCoverForCondition(condition),
                DewPoint = Math.Round(temperature - _random.NextDouble() * 15, 1),
                DataSource = ProviderName
            };
        }

        private WeatherForecast GenerateRealisticForecast(double latitude, double longitude, int days, string timezone)
        {
            var forecast = new WeatherForecast
            {
                LocationId = 0,
                GeneratedAt = DateTime.UtcNow,
                ValidFrom = DateTime.UtcNow.Date,
                ValidTo = DateTime.UtcNow.Date.AddDays(days),
                DataSource = ProviderName
            };

            var baseTemp = GetBaseTemperatureForLocation(latitude);
            
            for (int i = 0; i < days; i++)
            {
                var date = DateTime.UtcNow.Date.AddDays(i);
                var dailyForecast = GenerateDailyForecast(date, baseTemp, latitude);
                forecast.DailyForecasts.Add(dailyForecast);
            }

            return forecast;
        }

        private DailyForecast GenerateDailyForecast(DateTime date, double baseTemp, double latitude)
        {
            var tempVariation = _random.NextDouble() * 10 - 5; // -5 a +5 graus
            var maxTemp = baseTemp + tempVariation + _random.NextDouble() * 5;
            var minTemp = maxTemp - _random.NextDouble() * 15 - 5;
            var avgTemp = (maxTemp + minTemp) / 2;
            
            var condition = GetWeatherConditionForTemperature(avgTemp, latitude);
            
            return new DailyForecast
            {
                Date = date,
                MaxTemperature = Math.Round(maxTemp, 1),
                MinTemperature = Math.Round(minTemp, 1),
                AvgTemperature = Math.Round(avgTemp, 1),
                Condition = condition,
                Description = GetDescriptionForCondition(condition),
                IconUrl = GetIconUrlForCondition(condition),
                ChanceOfRain = GetRainChanceForCondition(condition),
                ExpectedRainfall = GetExpectedRainfallForCondition(condition),
                MaxWindSpeed = Math.Round(_random.NextDouble() * 40, 1),
                WindDirection = (WindDirection)(_random.Next(0, 16)),
                AvgHumidity = _random.Next(40, 85),
                MaxUvIndex = Math.Round(_random.NextDouble() * 11, 1),
                Sunrise = TimeSpan.FromHours(6 + _random.NextDouble() * 2),
                Sunset = TimeSpan.FromHours(18 + _random.NextDouble() * 2),
                MoonPhase = GetRandomMoonPhase()
            };
        }

        private List<WeatherAlert> GenerateRandomAlerts(double latitude, double longitude)
        {
            var alerts = new List<WeatherAlert>();
            var alertCount = _random.Next(1, 4);
            
            for (int i = 0; i < alertCount; i++)
            {
                var alertType = (AlertType)_random.Next(1, 5);
                var severity = (AlertSeverity)_random.Next(1, 5);
                var condition = (WeatherCondition)_random.Next(7, 18); // Condições adversas
                
                var alert = new WeatherAlert
                {
                    LocationId = 0,
                    Title = GetAlertTitle(alertType, condition),
                    Description = GetAlertDescription(alertType, condition, severity),
                    AlertType = alertType,
                    Severity = severity,
                    RelatedCondition = condition,
                    StartTime = DateTime.UtcNow.AddHours(_random.Next(-2, 6)),
                    EndTime = DateTime.UtcNow.AddHours(_random.Next(6, 48)),
                    IssuedAt = DateTime.UtcNow.AddMinutes(-_random.Next(0, 120)),
                    IssuedBy = "Serviço Meteorológico Nacional",
                    SafetyInstructions = GetSafetyInstructions(condition),
                    AffectedAreas = "Região metropolitana e áreas adjacentes",
                    DataSource = ProviderName,
                    ExternalId = Guid.NewGuid().ToString("N")[..8]
                };
                
                alerts.Add(alert);
            }
            
            return alerts;
        }

        // Métodos auxiliares para geração de dados realistas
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

        private double GetSeasonalVariation()
        {
            var dayOfYear = DateTime.UtcNow.DayOfYear;
            var seasonalFactor = Math.Sin(2 * Math.PI * (dayOfYear - 81) / 365.25); // Pico no verão
            return seasonalFactor * 10; // Variação de ±10 graus
        }

        private double GetDailyVariation()
        {
            var hour = DateTime.UtcNow.Hour;
            var dailyFactor = Math.Sin(2 * Math.PI * (hour - 6) / 24); // Pico às 14h
            return dailyFactor * 5; // Variação de ±5 graus
        }

        private WeatherCondition GetWeatherConditionForTemperature(double temperature, double latitude)
        {
            var conditions = new List<WeatherCondition>();
            
            if (temperature < -10)
            {
                conditions.AddRange(new[] { WeatherCondition.HeavySnow, WeatherCondition.ModerateSnow, WeatherCondition.LightSnow });
            }
            else if (temperature < 0)
            {
                conditions.AddRange(new[] { WeatherCondition.LightSnow, WeatherCondition.Sleet, WeatherCondition.Fog });
            }
            else if (temperature < 10)
            {
                conditions.AddRange(new[] { WeatherCondition.Cloudy, WeatherCondition.Overcast, WeatherCondition.LightRain });
            }
            else if (temperature < 25)
            {
                conditions.AddRange(new[] { WeatherCondition.PartlyCloudy, WeatherCondition.Cloudy, WeatherCondition.Clear });
            }
            else
            {
                conditions.AddRange(new[] { WeatherCondition.Clear, WeatherCondition.PartlyCloudy });
            }
            
            return conditions[_random.Next(conditions.Count)];
        }

        private string GetDescriptionForCondition(WeatherCondition condition)
        {
            return condition switch
            {
                WeatherCondition.Clear => "Céu limpo",
                WeatherCondition.PartlyCloudy => "Parcialmente nublado",
                WeatherCondition.Cloudy => "Nublado",
                WeatherCondition.Overcast => "Encoberto",
                WeatherCondition.Mist => "Névoa",
                WeatherCondition.Fog => "Neblina",
                WeatherCondition.LightRain => "Chuva fraca",
                WeatherCondition.ModerateRain => "Chuva moderada",
                WeatherCondition.HeavyRain => "Chuva forte",
                WeatherCondition.Thunderstorm => "Tempestade",
                WeatherCondition.LightSnow => "Neve fraca",
                WeatherCondition.ModerateSnow => "Neve moderada",
                WeatherCondition.HeavySnow => "Neve forte",
                WeatherCondition.Sleet => "Chuva congelante",
                WeatherCondition.Hail => "Granizo",
                _ => "Condição desconhecida"
            };
        }

        private string GetIconUrlForCondition(WeatherCondition condition)
        {
            var iconCode = condition switch
            {
                WeatherCondition.Clear => "01d",
                WeatherCondition.PartlyCloudy => "02d",
                WeatherCondition.Cloudy => "03d",
                WeatherCondition.Overcast => "04d",
                WeatherCondition.Mist or WeatherCondition.Fog => "50d",
                WeatherCondition.LightRain => "10d",
                WeatherCondition.ModerateRain or WeatherCondition.HeavyRain => "09d",
                WeatherCondition.Thunderstorm => "11d",
                WeatherCondition.LightSnow or WeatherCondition.ModerateSnow or WeatherCondition.HeavySnow => "13d",
                _ => "01d"
            };
            
            return $"https://openweathermap.org/img/wn/{iconCode}@2x.png";
        }

        private double GetPrecipitationForCondition(WeatherCondition condition)
        {
            return condition switch
            {
                WeatherCondition.LightRain => Math.Round(_random.NextDouble() * 2, 1),
                WeatherCondition.ModerateRain => Math.Round(_random.NextDouble() * 10 + 2, 1),
                WeatherCondition.HeavyRain => Math.Round(_random.NextDouble() * 30 + 10, 1),
                WeatherCondition.Thunderstorm => Math.Round(_random.NextDouble() * 50 + 15, 1),
                _ => 0
            };
        }

        private int GetCloudCoverForCondition(WeatherCondition condition)
        {
            return condition switch
            {
                WeatherCondition.Clear => _random.Next(0, 20),
                WeatherCondition.PartlyCloudy => _random.Next(20, 60),
                WeatherCondition.Cloudy => _random.Next(60, 85),
                WeatherCondition.Overcast => _random.Next(85, 100),
                _ => _random.Next(0, 100)
            };
        }

        private int GetRainChanceForCondition(WeatherCondition condition)
        {
            return condition switch
            {
                WeatherCondition.Clear => _random.Next(0, 10),
                WeatherCondition.PartlyCloudy => _random.Next(10, 30),
                WeatherCondition.Cloudy => _random.Next(30, 60),
                WeatherCondition.LightRain => _random.Next(60, 80),
                WeatherCondition.ModerateRain => _random.Next(80, 95),
                WeatherCondition.HeavyRain or WeatherCondition.Thunderstorm => _random.Next(90, 100),
                _ => _random.Next(0, 50)
            };
        }

        private double GetExpectedRainfallForCondition(WeatherCondition condition)
        {
            return condition switch
            {
                WeatherCondition.LightRain => Math.Round(_random.NextDouble() * 3, 1),
                WeatherCondition.ModerateRain => Math.Round(_random.NextDouble() * 8 + 3, 1),
                WeatherCondition.HeavyRain => Math.Round(_random.NextDouble() * 20 + 8, 1),
                WeatherCondition.Thunderstorm => Math.Round(_random.NextDouble() * 40 + 10, 1),
                _ => 0
            };
        }

        private string GetRandomMoonPhase()
        {
            var phases = new[] { "Nova", "Crescente", "Cheia", "Minguante" };
            return phases[_random.Next(phases.Length)];
        }

        private string GetAlertTitle(AlertType alertType, WeatherCondition condition)
        {
            var conditionName = GetDescriptionForCondition(condition);
            var typeText = alertType switch
            {
                AlertType.Advisory => "Aviso",
                AlertType.Watch => "Observação",
                AlertType.Warning => "Alerta",
                AlertType.Emergency => "Emergência",
                _ => "Informação"
            };
            
            return $"{typeText} de {conditionName}";
        }

        private string GetAlertDescription(AlertType alertType, WeatherCondition condition, AlertSeverity severity)
        {
            var conditionName = GetDescriptionForCondition(condition).ToLower();
            var severityText = severity switch
            {
                AlertSeverity.Minor => "leve",
                AlertSeverity.Moderate => "moderada",
                AlertSeverity.Severe => "severa",
                AlertSeverity.Extreme => "extrema",
                _ => "desconhecida"
            };
            
            return $"Condições de {conditionName} com intensidade {severityText} são esperadas na região. " +
                   $"Recomenda-se cautela e acompanhamento das atualizações meteorológicas.";
        }

        private string GetSafetyInstructions(WeatherCondition condition)
        {
            return condition switch
            {
                WeatherCondition.Thunderstorm => "Evite áreas abertas, não se abrigue sob árvores isoladas, desligue equipamentos elétricos.",
                WeatherCondition.HeavyRain => "Evite áreas de alagamento, não atravesse correntezas, mantenha-se em local seguro.",
                WeatherCondition.HeavySnow => "Evite viagens desnecessárias, mantenha aquecimento adequado, tenha suprimentos de emergência.",
                WeatherCondition.Hurricane => "Procure abrigo imediatamente, afaste-se de janelas, tenha kit de emergência preparado.",
                _ => "Mantenha-se informado sobre as condições meteorológicas e tome precauções adequadas."
            };
        }
    }
}

