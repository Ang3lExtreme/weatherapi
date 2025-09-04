using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using WeatherAPI.Core.Models;

namespace WeatherAPI.Core.Interfaces
{
    /// <summary>
    /// Interface para serviços de dados meteorológicos
    /// </summary>
    public interface IWeatherService
    {
        /// <summary>
        /// Obtém os dados meteorológicos atuais para uma localização
        /// </summary>
        /// <param name="locationId">ID da localização</param>
        /// <returns>Dados meteorológicos atuais</returns>
        Task<WeatherData> GetCurrentWeatherAsync(int locationId);
        
        /// <summary>
        /// Obtém os dados meteorológicos atuais por coordenadas
        /// </summary>
        /// <param name="latitude">Latitude</param>
        /// <param name="longitude">Longitude</param>
        /// <returns>Dados meteorológicos atuais</returns>
        Task<WeatherData> GetCurrentWeatherByCoordinatesAsync(double latitude, double longitude);
        
        /// <summary>
        /// Obtém a previsão meteorológica para uma localização
        /// </summary>
        /// <param name="locationId">ID da localização</param>
        /// <param name="days">Número de dias de previsão (1-7)</param>
        /// <returns>Previsão meteorológica</returns>
        Task<WeatherForecast> GetForecastAsync(int locationId, int days = 5);
        
        /// <summary>
        /// Obtém a previsão meteorológica por coordenadas
        /// </summary>
        /// <param name="latitude">Latitude</param>
        /// <param name="longitude">Longitude</param>
        /// <param name="days">Número de dias de previsão (1-7)</param>
        /// <returns>Previsão meteorológica</returns>
        Task<WeatherForecast> GetForecastByCoordinatesAsync(double latitude, double longitude, int days = 5);
        
        /// <summary>
        /// Obtém dados meteorológicos históricos
        /// </summary>
        /// <param name="locationId">ID da localização</param>
        /// <param name="startDate">Data de início</param>
        /// <param name="endDate">Data de fim</param>
        /// <returns>Lista de dados históricos</returns>
        Task<IEnumerable<WeatherData>> GetHistoricalWeatherAsync(int locationId, DateTime startDate, DateTime endDate);
        
        /// <summary>
        /// Obtém alertas meteorológicos ativos para uma localização
        /// </summary>
        /// <param name="locationId">ID da localização</param>
        /// <returns>Lista de alertas ativos</returns>
        Task<IEnumerable<WeatherAlert>> GetActiveAlertsAsync(int locationId);
    }

    /// <summary>
    /// Interface para serviços de localização
    /// </summary>
    public interface ILocationService
    {
        /// <summary>
        /// Busca localizações por nome
        /// </summary>
        /// <param name="query">Termo de busca</param>
        /// <param name="limit">Limite de resultados</param>
        /// <returns>Lista de localizações encontradas</returns>
        Task<IEnumerable<Location>> SearchLocationsAsync(string query, int limit = 10);
        
        /// <summary>
        /// Obtém uma localização por ID
        /// </summary>
        /// <param name="id">ID da localização</param>
        /// <returns>Localização encontrada</returns>
        Task<Location> GetLocationByIdAsync(int id);
        
        /// <summary>
        /// Obtém uma localização por coordenadas
        /// </summary>
        /// <param name="latitude">Latitude</param>
        /// <param name="longitude">Longitude</param>
        /// <returns>Localização mais próxima</returns>
        Task<Location> GetLocationByCoordinatesAsync(double latitude, double longitude);
        
        /// <summary>
        /// Obtém localizações próximas a uma coordenada
        /// </summary>
        /// <param name="latitude">Latitude</param>
        /// <param name="longitude">Longitude</param>
        /// <param name="radiusKm">Raio de busca em quilômetros</param>
        /// <param name="limit">Limite de resultados</param>
        /// <returns>Lista de localizações próximas</returns>
        Task<IEnumerable<Location>> GetNearbyLocationsAsync(double latitude, double longitude, double radiusKm = 50, int limit = 10);
        
        /// <summary>
        /// Cria ou atualiza uma localização
        /// </summary>
        /// <param name="location">Dados da localização</param>
        /// <returns>Localização criada/atualizada</returns>
        Task<Location> SaveLocationAsync(Location location);
    }

    /// <summary>
    /// Interface para cache de dados meteorológicos
    /// </summary>
    public interface IWeatherCacheService
    {
        /// <summary>
        /// Obtém dados do cache
        /// </summary>
        /// <typeparam name="T">Tipo dos dados</typeparam>
        /// <param name="key">Chave do cache</param>
        /// <returns>Dados do cache ou null se não encontrado</returns>
        Task<T> GetAsync<T>(string key) where T : class;
        
        /// <summary>
        /// Armazena dados no cache
        /// </summary>
        /// <typeparam name="T">Tipo dos dados</typeparam>
        /// <param name="key">Chave do cache</param>
        /// <param name="data">Dados a serem armazenados</param>
        /// <param name="expiration">Tempo de expiração</param>
        /// <returns>Task</returns>
        Task SetAsync<T>(string key, T data, TimeSpan expiration) where T : class;
        
        /// <summary>
        /// Remove dados do cache
        /// </summary>
        /// <param name="key">Chave do cache</param>
        /// <returns>Task</returns>
        Task RemoveAsync(string key);
        
        /// <summary>
        /// Verifica se uma chave existe no cache
        /// </summary>
        /// <param name="key">Chave do cache</param>
        /// <returns>True se a chave existe</returns>
        Task<bool> ExistsAsync(string key);
    }

    /// <summary>
    /// Interface para APIs externas de clima
    /// </summary>
    public interface IExternalWeatherApiService
    {
        /// <summary>
        /// Nome do provedor da API
        /// </summary>
        string ProviderName { get; }
        
        /// <summary>
        /// Indica se a API está disponível
        /// </summary>
        bool IsAvailable { get; }
        
        /// <summary>
        /// Obtém dados meteorológicos atuais da API externa
        /// </summary>
        /// <param name="latitude">Latitude</param>
        /// <param name="longitude">Longitude</param>
        /// <returns>Dados meteorológicos</returns>
        Task<WeatherData> GetCurrentWeatherAsync(double latitude, double longitude);
        
        /// <summary>
        /// Obtém previsão meteorológica da API externa
        /// </summary>
        /// <param name="latitude">Latitude</param>
        /// <param name="longitude">Longitude</param>
        /// <param name="days">Número de dias</param>
        /// <returns>Previsão meteorológica</returns>
        Task<WeatherForecast> GetForecastAsync(double latitude, double longitude, int days);
        
        /// <summary>
        /// Obtém alertas meteorológicos da API externa
        /// </summary>
        /// <param name="latitude">Latitude</param>
        /// <param name="longitude">Longitude</param>
        /// <returns>Lista de alertas</returns>
        Task<IEnumerable<WeatherAlert>> GetAlertsAsync(double latitude, double longitude);
    }
}

