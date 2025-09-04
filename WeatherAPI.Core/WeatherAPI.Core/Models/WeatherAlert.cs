using System;
using System.ComponentModel.DataAnnotations;
using WeatherAPI.Core.Enums;

namespace WeatherAPI.Core.Models
{
    /// <summary>
    /// Representa um alerta meteorológico
    /// </summary>
    public class WeatherAlert
    {
        public int Id { get; set; }
        
        public int LocationId { get; set; }
        public virtual Location Location { get; set; }
        
        /// <summary>
        /// Título do alerta
        /// </summary>
        [Required]
        [StringLength(200)]
        public string Title { get; set; }
        
        /// <summary>
        /// Descrição detalhada do alerta
        /// </summary>
        [Required]
        [StringLength(2000)]
        public string Description { get; set; }
        
        /// <summary>
        /// Tipo do alerta
        /// </summary>
        public AlertType AlertType { get; set; }
        
        /// <summary>
        /// Severidade do alerta
        /// </summary>
        public AlertSeverity Severity { get; set; }
        
        /// <summary>
        /// Condição meteorológica relacionada
        /// </summary>
        public WeatherCondition RelatedCondition { get; set; }
        
        /// <summary>
        /// Data e hora de início do alerta
        /// </summary>
        [Required]
        public DateTime StartTime { get; set; }
        
        /// <summary>
        /// Data e hora de fim do alerta
        /// </summary>
        [Required]
        public DateTime EndTime { get; set; }
        
        /// <summary>
        /// Data e hora de emissão do alerta
        /// </summary>
        [Required]
        public DateTime IssuedAt { get; set; }
        
        /// <summary>
        /// Órgão emissor do alerta
        /// </summary>
        [StringLength(100)]
        public string IssuedBy { get; set; }
        
        /// <summary>
        /// Instruções de segurança
        /// </summary>
        [StringLength(1000)]
        public string SafetyInstructions { get; set; }
        
        /// <summary>
        /// Áreas afetadas
        /// </summary>
        [StringLength(500)]
        public string AffectedAreas { get; set; }
        
        /// <summary>
        /// URL para mais informações
        /// </summary>
        [StringLength(500)]
        public string MoreInfoUrl { get; set; }
        
        /// <summary>
        /// Indica se o alerta está ativo
        /// </summary>
        public bool IsActive { get; set; }
        
        /// <summary>
        /// Fonte dos dados do alerta
        /// </summary>
        [StringLength(50)]
        public string DataSource { get; set; }
        
        /// <summary>
        /// ID externo do alerta na fonte
        /// </summary>
        [StringLength(100)]
        public string ExternalId { get; set; }
        
        public DateTime CreatedAt { get; set; }
        
        public DateTime? UpdatedAt { get; set; }

        public WeatherAlert()
        {
            CreatedAt = DateTime.UtcNow;
            IssuedAt = DateTime.UtcNow;
            IsActive = true;
        }

        /// <summary>
        /// Verifica se o alerta está atualmente ativo
        /// </summary>
        /// <returns>True se o alerta está ativo no momento atual</returns>
        public bool IsCurrentlyActive()
        {
            var now = DateTime.UtcNow;
            return IsActive && now >= StartTime && now <= EndTime;
        }

        /// <summary>
        /// Calcula a duração do alerta
        /// </summary>
        /// <returns>Duração do alerta</returns>
        public TimeSpan GetDuration()
        {
            return EndTime - StartTime;
        }

        /// <summary>
        /// Verifica se o alerta expira em breve (próximas 2 horas)
        /// </summary>
        /// <returns>True se o alerta expira em breve</returns>
        public bool IsExpiringSoon()
        {
            if (!IsCurrentlyActive()) return false;
            
            var timeUntilExpiry = EndTime - DateTime.UtcNow;
            return timeUntilExpiry.TotalHours <= 2;
        }

        /// <summary>
        /// Obtém a cor representativa baseada na severidade
        /// </summary>
        /// <returns>Código de cor hexadecimal</returns>
        public string GetSeverityColor()
        {
            return Severity switch
            {
                AlertSeverity.Minor => "#FFEB3B",      // Amarelo
                AlertSeverity.Moderate => "#FF9800",   // Laranja
                AlertSeverity.Severe => "#F44336",     // Vermelho
                AlertSeverity.Extreme => "#9C27B0",    // Roxo
                _ => "#9E9E9E"                          // Cinza
            };
        }

        /// <summary>
        /// Obtém o texto da severidade em português
        /// </summary>
        /// <returns>Texto da severidade</returns>
        public string GetSeverityText()
        {
            return Severity switch
            {
                AlertSeverity.Minor => "Menor",
                AlertSeverity.Moderate => "Moderada",
                AlertSeverity.Severe => "Severa",
                AlertSeverity.Extreme => "Extrema",
                _ => "Desconhecida"
            };
        }

        /// <summary>
        /// Obtém o texto do tipo de alerta em português
        /// </summary>
        /// <returns>Texto do tipo de alerta</returns>
        public string GetAlertTypeText()
        {
            return AlertType switch
            {
                AlertType.Advisory => "Aviso",
                AlertType.Watch => "Observação",
                AlertType.Warning => "Alerta",
                AlertType.Emergency => "Emergência",
                _ => "Informação"
            };
        }
    }
}

