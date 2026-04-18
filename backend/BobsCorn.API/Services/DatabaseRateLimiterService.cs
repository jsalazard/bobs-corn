using BobsCorn.API.Data;
using Microsoft.EntityFrameworkCore;

namespace BobsCorn.API.Services;

public class DatabaseRateLimiterService : IRateLimiterService
{
    private readonly CornContext _context;

    public DatabaseRateLimiterService(CornContext context)
    {
        _context = context;
    }

    public bool TryPurchase(string customerId)
    {
        var log = _context.PurchaseLogs.FirstOrDefault(p => p.CustomerId == customerId);
        var now = DateTime.UtcNow;

        if (log != null)
        {
            if (now - log.LastPurchaseTime < TimeSpan.FromMinutes(1))
            {
                return false;
            }
            log.LastPurchaseTime = now;
        }
        else
        {
            _context.PurchaseLogs.Add(new PurchaseLog 
            { 
                CustomerId = customerId, 
                LastPurchaseTime = now 
            });
        }

        _context.SaveChanges();
        return true;
    }
}