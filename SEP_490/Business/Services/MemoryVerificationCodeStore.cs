using Business.IServices;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Services
{
    public class MemoryVerificationCodeStore : IVerificationCodeStore
    {
        private readonly IMemoryCache _cache;
        private readonly ILogger<MemoryVerificationCodeStore> _logger;
        private static readonly Random _rng = new();

        public MemoryVerificationCodeStore(IMemoryCache cache, ILogger<MemoryVerificationCodeStore> logger)
        {
            _cache = cache;
            _logger = logger;
        }

        public Task<string> IssueCodeAsync(string email, TimeSpan ttl)
        {
            var code = _rng.Next(100000, 999999).ToString(); // 6 chữ số
            var key = $"vcode:{email.ToLowerInvariant()}";
            _cache.Set(key, code, ttl);
            _logger.LogInformation("IssueCode: Generated code={Code} for email={Email}, key={Key}, ttl={TTL}", 
                code, email, key, ttl);
            return Task.FromResult(code);
        }

        public Task<bool> VerifyAsync(string email, string code, bool consume = true)
        {
            var key = $"vcode:{email.ToLowerInvariant()}";
            if (_cache.TryGetValue<string>(key, out var saved))
            {
                _logger.LogInformation("VerifyCode: Found code in cache. key={Key}, saved={Saved}, provided={Provided}, match={Match}", 
                    key, saved, code, saved == code);
                
                if (saved == code)
                {
                    if (consume)
                    {
                        _cache.Remove(key);
                        _logger.LogInformation("VerifyCode: Code consumed and removed from cache. key={Key}", key);
                    }
                    return Task.FromResult(true);
                }
            }
            else
            {
                _logger.LogWarning("VerifyCode: No code found in cache for key={Key}", key);
            }
            return Task.FromResult(false);
        }
    }
}
