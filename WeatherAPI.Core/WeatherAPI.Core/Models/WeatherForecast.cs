using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using WeatherAPI.Core.Enums;

namespace WeatherAPI.Core.Models
{
    /// <summary>
    /// Representa uma previsão meteorológica para múltiplos dias
    /// </summary>
    public class WeatherForecast
    {
        public int Id { get; set; }
        
        public int LocationId { get; set; }
        public virtual Location Location { get; set; }
        
        [Required]
        public DateTime GeneratedAt { get; set; }
        
        [Required]
        public DateTime ValidFrom { get; set; }
        
        [Required]
        public DateTime ValidTo { get; set; }
        
        /// <summary>
        /// Fonte dos dados de previsão
        /// </summary>
        [StringLength(50)]
        public string DataSource { get; set; }
        
        public virtual ICollection<DailyForecast> DailyForecasts { get; set; }
        
        public DateTime CreatedAt { get; set; }
        
        public DateTime? UpdatedAt { get; set; }

        public WeatherForecast()
        {
            CreatedAt = DateTime.UtcNow;
            GeneratedAt = DateTime.UtcNow;
            DailyForecasts = new List<DailyForecast>();
        }

        /// <summary>
        /// Verifica se a previsão ainda é válida
        /// </summary>
        /// <returns>True se a previsão é válida</returns>
        public bool IsValid()
        {
            var now = DateTime.UtcNow;
            return now >= ValidFrom && now <= ValidTo;
        }

        /// <summary>
        /// Obtém a previsão para uma data específica
        /// </summary>
        /// <param name="date">Data desejada</param>
        /// <returns>Previsão do dia ou null se não encontrada</returns>
        public DailyForecast GetForecastForDate(DateTime date)
        {
            foreach (var forecast in DailyForecasts)
            {
                if (forecast.Date.Date == date.Date)
                {
                    return forecast;
                }
            }
            return null;
        }
    }

    /// <summary>
    /// Representa a previsão meteorológica para um dia específico
    /// </summary>
    public class DailyForecast
    {
        public int Id { get; set; }
        
        public int WeatherForecastId { get; set; }
        public virtual WeatherForecast WeatherForecast { get; set; }
        
        [Required]
        public DateTime Date { get; set; }
        
        /// <summary>
        /// Temperatura máxima em Celsius
        /// </summary>
        [Range(-100, 100)]
        public double MaxTemperature { get; set; }
        
        /// <summary>
        /// Temperatura mínima em Celsius
        /// </summary>
        [Range(-100, 100)]
        public double MinTemperature { get; set; }
        
        /// <summary>
        /// Temperatura média em Celsius
        /// </summary>
        [Range(-100, 100)]
        public double AvgTemperature { get; set; }
        
        /// <summary>
        /// Condição climática predominante
        /// </summary>
        public WeatherCondition Condition { get; set; }
        
        /// <summary>
        /// Descrição da condição
        /// </summary>
        [StringLength(200)]
        public string Description { get; set; }
        
        /// <summary>
        /// URL do ícone
        /// </summary>
        [StringLength(500)]
        public string IconUrl { get; set; }
        
        /// <summary>
        /// Probabilidade de chuva (0-100%)
        /// </summary>
        [Range(0, 100)]
        public int ChanceOfRain { get; set; }
        
        /// <summary>
        /// Precipitação esperada em mm
        /// </summary>
        [Range(0, 1000)]
        public double ExpectedRainfall { get; set; }
        
        /// <summary>
        /// Velocidade máxima do vento em km/h
        /// </summary>
        [Range(0, 500)]
        public double MaxWindSpeed { get; set; }
        
        /// <summary>
        /// Direção predominante do vento
        /// </summary>
        public WindDirection WindDirection { get; set; }
        
        /// <summary>
        /// Umidade média (0-100%)
        /// </summary>
        [Range(0, 100)]
        public int AvgHumidity { get; set; }
        
        /// <summary>
        /// Índice UV máximo
        /// </summary>
        [Range(0, 15)]
        public double MaxUvIndex { get; set; }
        
        /// <summary>
        /// Horário do nascer do sol
        /// </summary>
        public TimeSpan? Sunrise { get; set; }
        
        /// <summary>
        /// Horário do pôr do sol
        /// </summary>
        public TimeSpan? Sunset { get; set; }
        
        /// <summary>
        /// Fase da lua
        /// </summary>
        [StringLength(50)]
        public string MoonPhase { get; set; }
        
        public virtual ICollection<HourlyForecast> HourlyForecasts { get; set; }

        public DailyForecast()
        {
            HourlyForecasts = new List<HourlyForecast>();
        }

        /// <summary>
        /// Calcula a amplitude térmica do dia
        /// </summary>
        /// <returns>Diferença entre temperatura máxima e mínima</returns>
        public double GetTemperatureRange()
        {
            return MaxTemperature - MinTemperature;
        }

        /// <summary>
        /// Verifica se é um dia com alta probabilidade de chuva
        /// </summary>
        /// <returns>True se chance de chuva >= 70%</returns>
        public bool IsRainyDay()
        {
            return ChanceOfRain >= 70;
        }
    }

    /// <summary>
    /// Representa a previsão meteorológica por hora
    /// </summary>
    public class HourlyForecast
    {
        public int Id { get; set; }
        
        public int DailyForecastId { get; set; }
        public virtual DailyForecast DailyForecast { get; set; }
        
        [Required]
        public DateTime DateTime { get; set; }
        
        [Range(-100, 100)]
        public double Temperature { get; set; }
        
        [Range(-100, 100)]
        public double FeelsLike { get; set; }
        
        public WeatherCondition Condition { get; set; }
        
        [StringLength(200)]
        public string Description { get; set; }
        
        [Range(0, 100)]
        public int ChanceOfRain { get; set; }
        
        [Range(0, 500)]
        public double WindSpeed { get; set; }
        
        public WindDirection WindDirection { get; set; }
        
        [Range(0, 100)]
        public int Humidity { get; set; }
        
        [Range(800, 1200)]
        public double Pressure { get; set; }
        
        [Range(0, 100)]
        public int CloudCover { get; set; }
        
        [Range(0, 15)]
        public double UvIndex { get; set; }
    }
}

