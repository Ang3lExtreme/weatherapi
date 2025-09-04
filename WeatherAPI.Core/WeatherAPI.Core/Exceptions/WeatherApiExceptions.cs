using System;

namespace WeatherAPI.Core.Exceptions
{
    /// <summary>
    /// Exceção base para erros relacionados à API de clima
    /// </summary>
    public abstract class WeatherApiException : Exception
    {
        public string ErrorCode { get; }
        
        protected WeatherApiException(string message, string errorCode) : base(message)
        {
            ErrorCode = errorCode;
        }
        
        protected WeatherApiException(string message, string errorCode, Exception innerException) 
            : base(message, innerException)
        {
            ErrorCode = errorCode;
        }
    }

    /// <summary>
    /// Exceção lançada quando uma localização não é encontrada
    /// </summary>
    public class LocationNotFoundException : WeatherApiException
    {
        public string Location { get; }
        
        public LocationNotFoundException(string location) 
            : base($"Location '{location}' not found", "LOCATION_NOT_FOUND")
        {
            Location = location;
        }
    }

    /// <summary>
    /// Exceção lançada quando há erro na API externa
    /// </summary>
    public class ExternalApiException : WeatherApiException
    {
        public string ApiProvider { get; }
        public int? StatusCode { get; }
        
        public ExternalApiException(string apiProvider, string message, int? statusCode = null) 
            : base($"External API error from {apiProvider}: {message}", "EXTERNAL_API_ERROR")
        {
            ApiProvider = apiProvider;
            StatusCode = statusCode;
        }
        
        public ExternalApiException(string apiProvider, string message, Exception innerException, int? statusCode = null) 
            : base($"External API error from {apiProvider}: {message}", "EXTERNAL_API_ERROR", innerException)
        {
            ApiProvider = apiProvider;
            StatusCode = statusCode;
        }
    }

    /// <summary>
    /// Exceção lançada quando os parâmetros de entrada são inválidos
    /// </summary>
    public class InvalidParametersException : WeatherApiException
    {
        public string ParameterName { get; }
        
        public InvalidParametersException(string parameterName, string message) 
            : base($"Invalid parameter '{parameterName}': {message}", "INVALID_PARAMETERS")
        {
            ParameterName = parameterName;
        }
    }

    /// <summary>
    /// Exceção lançada quando o limite de rate é excedido
    /// </summary>
    public class RateLimitExceededException : WeatherApiException
    {
        public TimeSpan RetryAfter { get; }
        
        public RateLimitExceededException(TimeSpan retryAfter) 
            : base($"Rate limit exceeded. Retry after {retryAfter.TotalSeconds} seconds", "RATE_LIMIT_EXCEEDED")
        {
            RetryAfter = retryAfter;
        }
    }

    /// <summary>
    /// Exceção lançada quando o serviço está temporariamente indisponível
    /// </summary>
    public class ServiceUnavailableException : WeatherApiException
    {
        public ServiceUnavailableException(string message) 
            : base(message, "SERVICE_UNAVAILABLE")
        {
        }
        
        public ServiceUnavailableException(string message, Exception innerException) 
            : base(message, "SERVICE_UNAVAILABLE", innerException)
        {
        }
    }
}

