using System.Collections.Concurrent;
namespace BobsCorn.API.Services;

    public class RateLimiterService : IRateLimiterService
    {
        private static readonly ConcurrentDictionary<string, DateTime> _customerLastPurchase = new();
        private TimeSpan _limitInterval = TimeSpan.FromMinutes(1);

        public bool TryPurchase(string customerId)
        {
            var now = DateTime.UtcNow;

            if (_customerLastPurchase.TryGetValue(customerId, out var lastPurchase))
            {
                if (now - lastPurchase < _limitInterval)
                {
                    return false;
                }
            }

            _customerLastPurchase[customerId] = now;
            return true;
        }
    }
