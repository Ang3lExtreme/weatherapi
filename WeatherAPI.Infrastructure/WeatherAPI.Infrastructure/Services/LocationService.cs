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
    /// Serviço para gerenciamento de localizações geográficas
    /// Em um ambiente real, este serviço consultaria um banco de dados ou API de geocodificação
    /// </summary>
    public class LocationService : ILocationService
    {
        private readonly IWeatherCacheService _cacheService;
        private readonly List<Location> _knownLocations;
        private readonly TimeSpan _locationCacheDuration = TimeSpan.FromHours(24);

        public LocationService(IWeatherCacheService cacheService)
        {
            _cacheService = cacheService ?? throw new ArgumentNullException(nameof(cacheService));
            _knownLocations = InitializeKnownLocations();
        }

        public async Task<IEnumerable<Location>> SearchLocationsAsync(string query, int limit = 10)
        {
            if (string.IsNullOrWhiteSpace(query))
            {
                throw new InvalidParametersException("query", "Search query cannot be empty");
            }

            if (limit < 1 || limit > 50)
            {
                throw new InvalidParametersException("limit", "Limit must be between 1 and 50");
            }

            var cacheKey = $"search_{query.ToLowerInvariant()}_{limit}";
            
            // Tentar obter do cache primeiro
            var cachedResults = await _cacheService.GetAsync<List<Location>>(cacheKey);
            if (cachedResults != null)
            {
                return cachedResults;
            }

            // Simular busca em banco de dados/API
            await Task.Delay(100); // Simular latência

            var normalizedQuery = query.ToLowerInvariant().Trim();
            var results = _knownLocations
                .Where(l => 
                    l.Name.ToLowerInvariant().Contains(normalizedQuery) ||
                    l.Region?.ToLowerInvariant().Contains(normalizedQuery) == true ||
                    l.Country.ToLowerInvariant().Contains(normalizedQuery) ||
                    l.CountryCode?.ToLowerInvariant() == normalizedQuery)
                .OrderBy(l => CalculateRelevanceScore(l, normalizedQuery))
                .Take(limit)
                .ToList();

            // Armazenar no cache
            await _cacheService.SetAsync(cacheKey, results, _locationCacheDuration);

            return results;
        }

        public async Task<Location> GetLocationByIdAsync(int id)
        {
            if (id <= 0)
            {
                throw new InvalidParametersException("id", "Location ID must be positive");
            }

            var cacheKey = $"location_id_{id}";
            
            // Tentar obter do cache primeiro
            var cachedLocation = await _cacheService.GetAsync<Location>(cacheKey);
            if (cachedLocation != null)
            {
                return cachedLocation;
            }

            // Simular busca em banco de dados
            await Task.Delay(50);

            var location = _knownLocations.FirstOrDefault(l => l.Id == id);
            
            if (location != null)
            {
                // Armazenar no cache
                await _cacheService.SetAsync(cacheKey, location, _locationCacheDuration);
            }

            return location;
        }

        public async Task<Location> GetLocationByCoordinatesAsync(double latitude, double longitude)
        {
            ValidateCoordinates(latitude, longitude);

            var cacheKey = $"location_coords_{latitude:F4}_{longitude:F4}";
            
            // Tentar obter do cache primeiro
            var cachedLocation = await _cacheService.GetAsync<Location>(cacheKey);
            if (cachedLocation != null)
            {
                return cachedLocation;
            }

            // Simular busca por coordenadas (reverse geocoding)
            await Task.Delay(150);

            var nearestLocation = FindNearestLocation(latitude, longitude);
            
            if (nearestLocation != null)
            {
                // Se a localização mais próxima está dentro de 50km, consideramos uma correspondência
                var distance = nearestLocation.CalculateDistanceTo(new Location 
                { 
                    Latitude = latitude, 
                    Longitude = longitude 
                });
                
                if (distance <= 50) // 50km de tolerância
                {
                    // Armazenar no cache
                    await _cacheService.SetAsync(cacheKey, nearestLocation, _locationCacheDuration);
                    return nearestLocation;
                }
            }

            // Se não encontrou uma localização próxima, criar uma nova baseada nas coordenadas
            var newLocation = await CreateLocationFromCoordinates(latitude, longitude);
            await _cacheService.SetAsync(cacheKey, newLocation, _locationCacheDuration);
            
            return newLocation;
        }

        public async Task<IEnumerable<Location>> GetNearbyLocationsAsync(double latitude, double longitude, double radiusKm = 50, int limit = 10)
        {
            ValidateCoordinates(latitude, longitude);

            if (radiusKm <= 0 || radiusKm > 1000)
            {
                throw new InvalidParametersException("radiusKm", "Radius must be between 0 and 1000 km");
            }

            if (limit < 1 || limit > 50)
            {
                throw new InvalidParametersException("limit", "Limit must be between 1 and 50");
            }

            var cacheKey = $"nearby_{latitude:F4}_{longitude:F4}_{radiusKm}_{limit}";
            
            // Tentar obter do cache primeiro
            var cachedResults = await _cacheService.GetAsync<List<Location>>(cacheKey);
            if (cachedResults != null)
            {
                return cachedResults;
            }

            // Simular busca em banco de dados
            await Task.Delay(200);

            var referenceLocation = new Location { Latitude = latitude, Longitude = longitude };
            
            var nearbyLocations = _knownLocations
                .Select(l => new { Location = l, Distance = l.CalculateDistanceTo(referenceLocation) })
                .Where(x => x.Distance <= radiusKm)
                .OrderBy(x => x.Distance)
                .Take(limit)
                .Select(x => x.Location)
                .ToList();

            // Armazenar no cache
            await _cacheService.SetAsync(cacheKey, nearbyLocations, _locationCacheDuration);

            return nearbyLocations;
        }

        public async Task<Location> SaveLocationAsync(Location location)
        {
            if (location == null)
            {
                throw new ArgumentNullException(nameof(location));
            }

            ValidateLocation(location);

            // Simular salvamento em banco de dados
            await Task.Delay(100);

            // Se é uma nova localização (ID = 0), gerar um novo ID
            if (location.Id == 0)
            {
                location.Id = _knownLocations.Max(l => l.Id) + 1;
                location.CreatedAt = DateTime.UtcNow;
                _knownLocations.Add(location);
            }
            else
            {
                // Atualizar localização existente
                var existingIndex = _knownLocations.FindIndex(l => l.Id == location.Id);
                if (existingIndex >= 0)
                {
                    location.UpdatedAt = DateTime.UtcNow;
                    _knownLocations[existingIndex] = location;
                }
                else
                {
                    throw new LocationNotFoundException($"Location with ID {location.Id}");
                }
            }

            // Invalidar cache relacionado
            await InvalidateLocationCache(location);

            return location;
        }

        private List<Location> InitializeKnownLocations()
        {
            return new List<Location>
            {
                new Location { Id = 1, Name = "São Paulo", Region = "São Paulo", Country = "Brasil", CountryCode = "BR", Latitude = -23.5505, Longitude = -46.6333, TimeZone = "America/Sao_Paulo", Population = 12325232 },
                new Location { Id = 2, Name = "Rio de Janeiro", Region = "Rio de Janeiro", Country = "Brasil", CountryCode = "BR", Latitude = -22.9068, Longitude = -43.1729, TimeZone = "America/Sao_Paulo", Population = 6748000 },
                new Location { Id = 3, Name = "Brasília", Region = "Distrito Federal", Country = "Brasil", CountryCode = "BR", Latitude = -15.8267, Longitude = -47.9218, TimeZone = "America/Sao_Paulo", Population = 3055149 },
                new Location { Id = 4, Name = "Salvador", Region = "Bahia", Country = "Brasil", CountryCode = "BR", Latitude = -12.9714, Longitude = -38.5014, TimeZone = "America/Bahia", Population = 2886698 },
                new Location { Id = 5, Name = "Fortaleza", Region = "Ceará", Country = "Brasil", CountryCode = "BR", Latitude = -3.7319, Longitude = -38.5267, TimeZone = "America/Fortaleza", Population = 2669342 },
                new Location { Id = 6, Name = "Belo Horizonte", Region = "Minas Gerais", Country = "Brasil", CountryCode = "BR", Latitude = -19.9191, Longitude = -43.9386, TimeZone = "America/Sao_Paulo", Population = 2521564 },
                new Location { Id = 7, Name = "Manaus", Region = "Amazonas", Country = "Brasil", CountryCode = "BR", Latitude = -3.1190, Longitude = -60.0217, TimeZone = "America/Manaus", Population = 2219580 },
                new Location { Id = 8, Name = "Curitiba", Region = "Paraná", Country = "Brasil", CountryCode = "BR", Latitude = -25.4244, Longitude = -49.2654, TimeZone = "America/Sao_Paulo", Population = 1948626 },
                new Location { Id = 9, Name = "Recife", Region = "Pernambuco", Country = "Brasil", CountryCode = "BR", Latitude = -8.0476, Longitude = -34.8770, TimeZone = "America/Recife", Population = 1653461 },
                new Location { Id = 10, Name = "Porto Alegre", Region = "Rio Grande do Sul", Country = "Brasil", CountryCode = "BR", Latitude = -30.0346, Longitude = -51.2177, TimeZone = "America/Sao_Paulo", Population = 1488252 },
                
                // Cidades internacionais
                new Location { Id = 11, Name = "New York", Region = "New York", Country = "United States", CountryCode = "US", Latitude = 40.7128, Longitude = -74.0060, TimeZone = "America/New_York", Population = 8336817 },
                new Location { Id = 12, Name = "London", Region = "England", Country = "United Kingdom", CountryCode = "GB", Latitude = 51.5074, Longitude = -0.1278, TimeZone = "Europe/London", Population = 9648110 },
                new Location { Id = 13, Name = "Tokyo", Region = "Tokyo", Country = "Japan", CountryCode = "JP", Latitude = 35.6762, Longitude = 139.6503, TimeZone = "Asia/Tokyo", Population = 37435191 },
                new Location { Id = 14, Name = "Paris", Region = "Île-de-France", Country = "France", CountryCode = "FR", Latitude = 48.8566, Longitude = 2.3522, TimeZone = "Europe/Paris", Population = 2161000 },
                new Location { Id = 15, Name = "Sydney", Region = "New South Wales", Country = "Australia", CountryCode = "AU", Latitude = -33.8688, Longitude = 151.2093, TimeZone = "Australia/Sydney", Population = 5312163 },
                new Location { Id = 16, Name = "Moscow", Region = "Moscow", Country = "Russia", CountryCode = "RU", Latitude = 55.7558, Longitude = 37.6176, TimeZone = "Europe/Moscow", Population = 12506468 },
                new Location { Id = 17, Name = "Beijing", Region = "Beijing", Country = "China", CountryCode = "CN", Latitude = 39.9042, Longitude = 116.4074, TimeZone = "Asia/Shanghai", Population = 21542000 },
                new Location { Id = 18, Name = "Mumbai", Region = "Maharashtra", Country = "India", CountryCode = "IN", Latitude = 19.0760, Longitude = 72.8777, TimeZone = "Asia/Kolkata", Population = 20411274 },
                new Location { Id = 19, Name = "Cairo", Region = "Cairo Governorate", Country = "Egypt", CountryCode = "EG", Latitude = 30.0444, Longitude = 31.2357, TimeZone = "Africa/Cairo", Population = 10230350 },
                new Location { Id = 20, Name = "Buenos Aires", Region = "Buenos Aires", Country = "Argentina", CountryCode = "AR", Latitude = -34.6118, Longitude = -58.3960, TimeZone = "America/Argentina/Buenos_Aires", Population = 15594428 }
            };
        }

        private int CalculateRelevanceScore(Location location, string query)
        {
            var score = 0;
            
            // Correspondência exata tem prioridade máxima
            if (location.Name.ToLowerInvariant() == query)
                return 0;
            
            // Correspondência no início do nome
            if (location.Name.ToLowerInvariant().StartsWith(query))
                score += 10;
            
            // Correspondência no nome
            if (location.Name.ToLowerInvariant().Contains(query))
                score += 20;
            
            // Correspondência na região
            if (location.Region?.ToLowerInvariant().Contains(query) == true)
                score += 30;
            
            // Correspondência no país
            if (location.Country.ToLowerInvariant().Contains(query))
                score += 40;
            
            // Priorizar cidades maiores (menor score = maior prioridade)
            if (location.Population.HasValue)
            {
                score += Math.Max(0, 100 - (int)(location.Population.Value / 100000));
            }
            
            return score;
        }

        private Location FindNearestLocation(double latitude, double longitude)
        {
            var referenceLocation = new Location { Latitude = latitude, Longitude = longitude };
            
            return _knownLocations
                .OrderBy(l => l.CalculateDistanceTo(referenceLocation))
                .FirstOrDefault();
        }

        private async Task<Location> CreateLocationFromCoordinates(double latitude, double longitude)
        {
            // Em um ambiente real, isso faria uma chamada para um serviço de geocodificação reversa
            // Por enquanto, vamos criar uma localização genérica
            
            var location = new Location
            {
                Id = _knownLocations.Max(l => l.Id) + 1,
                Name = $"Location {latitude:F4}, {longitude:F4}",
                Region = DetermineRegionFromCoordinates(latitude, longitude),
                Country = DetermineCountryFromCoordinates(latitude, longitude),
                CountryCode = DetermineCountryCodeFromCoordinates(latitude, longitude),
                Latitude = latitude,
                Longitude = longitude,
                TimeZone = DetermineTimezoneFromCoordinates(longitude),
                CreatedAt = DateTime.UtcNow
            };

            _knownLocations.Add(location);
            return location;
        }

        private string DetermineRegionFromCoordinates(double latitude, double longitude)
        {
            // Lógica simplificada para determinar região baseada em coordenadas
            if (latitude >= -35 && latitude <= 5 && longitude >= -75 && longitude <= -30)
                return "América do Sul";
            if (latitude >= 25 && latitude <= 50 && longitude >= -130 && longitude <= -60)
                return "América do Norte";
            if (latitude >= 35 && latitude <= 70 && longitude >= -10 && longitude <= 40)
                return "Europa";
            if (latitude >= -35 && latitude <= 35 && longitude >= 25 && longitude <= 55)
                return "África";
            if (latitude >= -50 && latitude <= 80 && longitude >= 55 && longitude <= 180)
                return "Ásia";
            if (latitude >= -50 && latitude <= -10 && longitude >= 110 && longitude <= 180)
                return "Oceania";
            
            return "Região Desconhecida";
        }

        private string DetermineCountryFromCoordinates(double latitude, double longitude)
        {
            // Lógica muito simplificada - em produção usaria um serviço de geocodificação
            if (latitude >= -35 && latitude <= 5 && longitude >= -75 && longitude <= -30)
                return "Brasil"; // Aproximação para coordenadas brasileiras
            
            return "País Desconhecido";
        }

        private string DetermineCountryCodeFromCoordinates(double latitude, double longitude)
        {
            if (latitude >= -35 && latitude <= 5 && longitude >= -75 && longitude <= -30)
                return "BR";
            
            return "XX";
        }

        private string DetermineTimezoneFromCoordinates(double longitude)
        {
            // Aproximação simples baseada na longitude
            var utcOffset = (int)Math.Round(longitude / 15);
            return utcOffset switch
            {
                -3 => "America/Sao_Paulo",
                -5 => "America/New_York",
                0 => "Europe/London",
                1 => "Europe/Paris",
                3 => "Europe/Moscow",
                8 => "Asia/Shanghai",
                9 => "Asia/Tokyo",
                _ => "UTC"
            };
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

        private void ValidateLocation(Location location)
        {
            if (string.IsNullOrWhiteSpace(location.Name))
            {
                throw new InvalidParametersException("name", "Location name is required");
            }

            if (string.IsNullOrWhiteSpace(location.Country))
            {
                throw new InvalidParametersException("country", "Country is required");
            }

            ValidateCoordinates(location.Latitude, location.Longitude);
        }

        private async Task InvalidateLocationCache(Location location)
        {
            // Invalidar caches relacionados à localização
            var cacheKeys = new[]
            {
                $"location_id_{location.Id}",
                $"location_coords_{location.Latitude:F4}_{location.Longitude:F4}"
            };

            foreach (var key in cacheKeys)
            {
                await _cacheService.RemoveAsync(key);
            }
        }
    }
}

