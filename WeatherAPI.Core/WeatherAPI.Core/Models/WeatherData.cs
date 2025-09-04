using System;
using System.ComponentModel.DataAnnotations;
using WeatherAPI.Core.Enums;

namespace WeatherAPI.Core.Models
{
    /// <summary>
    /// Representa os dados meteorológicos atuais de uma localização
    /// </summary>
    public class WeatherData
    {
        public int Id { get; set; }
        
        public int LocationId { get; set; }
        public virtual Location Location { get; set; }
        
        [Required]
        public DateTime ObservationTime { get; set; }
        
        [Required]
        public DateTime LocalTime { get; set; }
        
        /// <summary>
        /// Temperatura atual em Celsius
        /// </summary>
        [Range(-100, 100)]
        public double Temperature { get; set; }
        
        /// <summary>
        /// Sensação térmica em Celsius
        /// </summary>
        [Range(-100, 100)]
        public double FeelsLike { get; set; }
        
        /// <summary>
        /// Umidade relativa do ar (0-100%)
        /// </summary>
        [Range(0, 100)]
        public int Humidity { get; set; }
        
        /// <summary>
        /// Pressão atmosférica em hPa
        /// </summary>
        [Range(800, 1200)]
        public double Pressure { get; set; }
        
        /// <summary>
        /// Visibilidade em quilômetros
        /// </summary>
        [Range(0, 50)]
        public double Visibility { get; set; }
        
        /// <summary>
        /// Índice UV (0-11+)
        /// </summary>
        [Range(0, 15)]
        public double UvIndex { get; set; }
        
        /// <summary>
        /// Condição climática atual
        /// </summary>
        public WeatherCondition Condition { get; set; }
        
        /// <summary>
        /// Descrição textual da condição
        /// </summary>
        [StringLength(200)]
        public string Description { get; set; }
        
        /// <summary>
        /// URL do ícone representativo
        /// </summary>
        [StringLength(500)]
        public string IconUrl { get; set; }
        
        /// <summary>
        /// Velocidade do vento em km/h
        /// </summary>
        [Range(0, 500)]
        public double WindSpeed { get; set; }
        
        /// <summary>
        /// Direção do vento em graus (0-360)
        /// </summary>
        [Range(0, 360)]
        public int WindDegree { get; set; }
        
        /// <summary>
        /// Direção cardinal do vento
        /// </summary>
        public WindDirection WindDirection { get; set; }
        
        /// <summary>
        /// Rajadas de vento em km/h
        /// </summary>
        [Range(0, 500)]
        public double? WindGust { get; set; }
        
        /// <summary>
        /// Precipitação nas últimas 24h em mm
        /// </summary>
        [Range(0, 1000)]
        public double Precipitation24h { get; set; }
        
        /// <summary>
        /// Cobertura de nuvens (0-100%)
        /// </summary>
        [Range(0, 100)]
        public int CloudCover { get; set; }
        
        /// <summary>
        /// Ponto de orvalho em Celsius
        /// </summary>
        [Range(-100, 100)]
        public double DewPoint { get; set; }
        
        /// <summary>
        /// Fonte dos dados (API provider)
        /// </summary>
        [StringLength(50)]
        public string DataSource { get; set; }
        
        public DateTime CreatedAt { get; set; }
        
        public DateTime? UpdatedAt { get; set; }

        public WeatherData()
        {
            CreatedAt = DateTime.UtcNow;
            ObservationTime = DateTime.UtcNow;
        }

        /// <summary>
        /// Calcula a intensidade do vento baseada na velocidade
        /// </summary>
        /// <returns>Intensidade do vento</returns>
        public WindIntensity GetWindIntensity()
        {
            return WindSpeed switch
            {
                < 1 => WindIntensity.Calm,
                < 6 => WindIntensity.LightAir,
                < 12 => WindIntensity.LightBreeze,
                < 20 => WindIntensity.GentleBreeze,
                < 29 => WindIntensity.ModerateBreeze,
                < 39 => WindIntensity.FreshBreeze,
                < 50 => WindIntensity.StrongBreeze,
                < 62 => WindIntensity.NearGale,
                < 75 => WindIntensity.Gale,
                < 89 => WindIntensity.SevereGale,
                < 103 => WindIntensity.Storm,
                < 118 => WindIntensity.ViolentStorm,
                _ => WindIntensity.Hurricane
            };
        }

        /// <summary>
        /// Verifica se os dados estão atualizados (menos de 1 hora)
        /// </summary>
        /// <returns>True se os dados estão atualizados</returns>
        public bool IsDataFresh()
        {
            return DateTime.UtcNow.Subtract(ObservationTime).TotalHours < 1;
        }

        /// <summary>
        /// Converte temperatura para Fahrenheit
        /// </summary>
        /// <returns>Temperatura em Fahrenheit</returns>
        public double GetTemperatureInFahrenheit()
        {
            return (Temperature * 9 / 5) + 32;
        }

        /// <summary>
        /// Converte velocidade do vento para mph
        /// </summary>
        /// <returns>Velocidade do vento em mph</returns>
        public double GetWindSpeedInMph()
        {
            return WindSpeed * 0.621371;
        }
    }
}

