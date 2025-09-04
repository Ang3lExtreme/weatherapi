using System;
using System.Collections.Concurrent;
using System.Text.Json;
using System.Threading.Tasks;
using WeatherAPI.Core.Interfaces;

namespace WeatherAPI.Infrastructure.Services
{
    /// <summary>
    /// Implementação de cache em memória para dados meteorológicos
    /// </summary>
    public class MemoryCacheService : IWeatherCacheService
    {
        private readonly ConcurrentDictionary<string, CacheItem> _cache;
        private readonly object _cleanupLock = new object();
        private DateTime _lastCleanup = DateTime.UtcNow;
        private readonly TimeSpan _cleanupInterval = TimeSpan.FromMinutes(5);

        public MemoryCacheService()
        {
            _cache = new ConcurrentDictionary<string, CacheItem>();
        }

        public Task<T> GetAsync<T>(string key) where T : class
        {
            if (string.IsNullOrEmpty(key))
                return Task.FromResult<T>(null);

            CleanupExpiredItems();

            if (_cache.TryGetValue(key, out var cacheItem))
            {
                if (cacheItem.ExpiresAt > DateTime.UtcNow)
                {
                    try
                    {
                        var data = JsonSerializer.Deserialize<T>(cacheItem.Data);
                        return Task.FromResult(data);
                    }
                    catch (JsonException)
                    {
                        // Se não conseguir deserializar, remove o item do cache
                        _cache.TryRemove(key, out _);
                    }
                }
                else
                {
                    // Item expirado, remove do cache
                    _cache.TryRemove(key, out _);
                }
            }

            return Task.FromResult<T>(null);
        }

        public Task SetAsync<T>(string key, T data, TimeSpan expiration) where T : class
        {
            if (string.IsNullOrEmpty(key) || data == null)
                return Task.CompletedTask;

            try
            {
                var serializedData = JsonSerializer.Serialize(data);
                var cacheItem = new CacheItem
                {
                    Data = serializedData,
                    ExpiresAt = DateTime.UtcNow.Add(expiration),
                    CreatedAt = DateTime.UtcNow
                };

                _cache.AddOrUpdate(key, cacheItem, (k, v) => cacheItem);
            }
            catch (JsonException)
            {
                // Se não conseguir serializar, ignora silenciosamente
            }

            return Task.CompletedTask;
        }

        public Task RemoveAsync(string key)
        {
            if (!string.IsNullOrEmpty(key))
            {
                _cache.TryRemove(key, out _);
            }

            return Task.CompletedTask;
        }

        public Task<bool> ExistsAsync(string key)
        {
            if (string.IsNullOrEmpty(key))
                return Task.FromResult(false);

            CleanupExpiredItems();

            if (_cache.TryGetValue(key, out var cacheItem))
            {
                return Task.FromResult(cacheItem.ExpiresAt > DateTime.UtcNow);
            }

            return Task.FromResult(false);
        }

        /// <summary>
        /// Remove itens expirados do cache periodicamente
        /// </summary>
        private void CleanupExpiredItems()
        {
            if (DateTime.UtcNow - _lastCleanup < _cleanupInterval)
                return;

            lock (_cleanupLock)
            {
                if (DateTime.UtcNow - _lastCleanup < _cleanupInterval)
                    return;

                var now = DateTime.UtcNow;
                var expiredKeys = new List<string>();

                foreach (var kvp in _cache)
                {
                    if (kvp.Value.ExpiresAt <= now)
                    {
                        expiredKeys.Add(kvp.Key);
                    }
                }

                foreach (var key in expiredKeys)
                {
                    _cache.TryRemove(key, out _);
                }

                _lastCleanup = now;
            }
        }

        /// <summary>
        /// Obtém estatísticas do cache
        /// </summary>
        /// <returns>Estatísticas do cache</returns>
        public CacheStatistics GetStatistics()
        {
            CleanupExpiredItems();

            var now = DateTime.UtcNow;
            var totalItems = 0;
            var expiredItems = 0;
            var totalSize = 0L;

            foreach (var kvp in _cache)
            {
                totalItems++;
                totalSize += kvp.Value.Data.Length * sizeof(char);

                if (kvp.Value.ExpiresAt <= now)
                {
                    expiredItems++;
                }
            }

            return new CacheStatistics
            {
                TotalItems = totalItems,
                ExpiredItems = expiredItems,
                ValidItems = totalItems - expiredItems,
                EstimatedSizeBytes = totalSize,
                LastCleanup = _lastCleanup
            };
        }

        /// <summary>
        /// Limpa todo o cache
        /// </summary>
        public void ClearAll()
        {
            _cache.Clear();
            _lastCleanup = DateTime.UtcNow;
        }

        private class CacheItem
        {
            public string Data { get; set; }
            public DateTime ExpiresAt { get; set; }
            public DateTime CreatedAt { get; set; }
        }
    }

    /// <summary>
    /// Estatísticas do cache
    /// </summary>
    public class CacheStatistics
    {
        public int TotalItems { get; set; }
        public int ValidItems { get; set; }
        public int ExpiredItems { get; set; }
        public long EstimatedSizeBytes { get; set; }
        public DateTime LastCleanup { get; set; }

        public double HitRatio => TotalItems > 0 ? (double)ValidItems / TotalItems : 0;
        public string FormattedSize => FormatBytes(EstimatedSizeBytes);

        private string FormatBytes(long bytes)
        {
            string[] suffixes = { "B", "KB", "MB", "GB" };
            int counter = 0;
            decimal number = bytes;

            while (Math.Round(number / 1024) >= 1)
            {
                number /= 1024;
                counter++;
            }

            return $"{number:n1} {suffixes[counter]}";
        }
    }
}

