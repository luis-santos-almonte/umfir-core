using System;
using System.Threading.Tasks;

namespace UMFIR.Application.Caching
{
    /// <summary>
    /// Interface for caching service with Redis backend
    /// </summary>
    public interface ICacheService
    {
        /// <summary>
        /// Gets a cached value by key
        /// </summary>
        Task<T> GetAsync<T>(string key) where T : class;

        /// <summary>
        /// Sets a value in cache with expiration
        /// </summary>
        Task SetAsync<T>(string key, T value, TimeSpan? expiration = null) where T : class;

        /// <summary>
        /// Sets a value in cache with expiration in minutes
        /// </summary>
        Task SetAsync<T>(string key, T value, int expirationMinutes) where T : class;

        /// <summary>
        /// Removes a value from cache
        /// </summary>
        Task RemoveAsync(string key);

        /// <summary>
        /// Removes all values matching a pattern
        /// </summary>
        Task RemoveByPatternAsync(string pattern);

        /// <summary>
        /// Checks if a key exists in cache
        /// </summary>
        Task<bool> ExistsAsync(string key);

        /// <summary>
        /// Gets or sets a cached value using a factory function
        /// </summary>
        Task<T> GetOrSetAsync<T>(string key, Func<Task<T>> getItem, TimeSpan? expiration = null) where T : class;

        /// <summary>
        /// Gets cache statistics
        /// </summary>
        Task<CacheStats> GetStatsAsync();
    }

    /// <summary>
    /// Cache statistics
    /// </summary>
    public class CacheStats
    {
        public long TotalKeys { get; set; }
        public long UsedMemory { get; set; }
        public long MaxMemory { get; set; }
        public double HitRate { get; set; }
        public long Hits { get; set; }
        public long Misses { get; set; }
        public string RedisVersion { get; set; }
        public bool IsConnected { get; set; }
    }
}