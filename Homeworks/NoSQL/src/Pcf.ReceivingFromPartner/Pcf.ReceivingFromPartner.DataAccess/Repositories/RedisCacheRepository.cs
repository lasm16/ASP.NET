using Microsoft.Extensions.Caching.Distributed;
using Pcf.ReceivingFromPartner.Core.Abstractions.Repositories;
using System;
using System.Text.Json;
using System.Threading.Tasks;

namespace Pcf.ReceivingFromPartner.DataAccess.Repositories
{
    public class RedisCacheRepository : IRedisCacheRepository
    {
        private readonly IDistributedCache _cache;
        private readonly string _key ="AllPreferences";

        public RedisCacheRepository(IDistributedCache cache)
        {
            _cache = cache;
        }

        public async Task SetAllAsync<T>(T value, int minutes = 10)
        {
            var options = new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(minutes)
            };

            var json = JsonSerializer.Serialize(value);
            await _cache.SetStringAsync(_key, json, options);
        }

        public async Task<T?> GetAllAsync<T>()
        {
            var json = await _cache.GetStringAsync(_key);
            if (json == null) return default;

            return JsonSerializer.Deserialize<T>(json);
        }

        public async Task RemoveAsync()
        {
            await _cache.RemoveAsync(_key);
        }
    }
}
