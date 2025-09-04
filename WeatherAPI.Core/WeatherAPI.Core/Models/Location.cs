using System;
using System.ComponentModel.DataAnnotations;

namespace WeatherAPI.Core.Models
{
    /// <summary>
    /// Representa uma localização geográfica
    /// </summary>
    public class Location
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(100)]
        public string Name { get; set; }
        
        [StringLength(100)]
        public string Region { get; set; }
        
        [Required]
        [StringLength(100)]
        public string Country { get; set; }
        
        [StringLength(3)]
        public string CountryCode { get; set; }
        
        [Range(-90, 90)]
        public double Latitude { get; set; }
        
        [Range(-180, 180)]
        public double Longitude { get; set; }
        
        [StringLength(20)]
        public string TimeZone { get; set; }
        
        public int? Population { get; set; }
        
        public double? Elevation { get; set; }
        
        public DateTime CreatedAt { get; set; }
        
        public DateTime? UpdatedAt { get; set; }

        public Location()
        {
            CreatedAt = DateTime.UtcNow;
        }

        /// <summary>
        /// Calcula a distância em quilômetros entre esta localização e outra
        /// </summary>
        /// <param name="other">Outra localização</param>
        /// <returns>Distância em quilômetros</returns>
        public double CalculateDistanceTo(Location other)
        {
            if (other == null) throw new ArgumentNullException(nameof(other));

            const double earthRadius = 6371; // Raio da Terra em km
            
            var lat1Rad = ToRadians(Latitude);
            var lat2Rad = ToRadians(other.Latitude);
            var deltaLatRad = ToRadians(other.Latitude - Latitude);
            var deltaLonRad = ToRadians(other.Longitude - Longitude);

            var a = Math.Sin(deltaLatRad / 2) * Math.Sin(deltaLatRad / 2) +
                    Math.Cos(lat1Rad) * Math.Cos(lat2Rad) *
                    Math.Sin(deltaLonRad / 2) * Math.Sin(deltaLonRad / 2);
            
            var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
            
            return earthRadius * c;
        }

        private static double ToRadians(double degrees)
        {
            return degrees * Math.PI / 180;
        }

        public override string ToString()
        {
            return $"{Name}, {Region}, {Country}";
        }

        public override bool Equals(object obj)
        {
            if (obj is Location other)
            {
                return Math.Abs(Latitude - other.Latitude) < 0.0001 && 
                       Math.Abs(Longitude - other.Longitude) < 0.0001;
            }
            return false;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Latitude, Longitude);
        }
    }
}

