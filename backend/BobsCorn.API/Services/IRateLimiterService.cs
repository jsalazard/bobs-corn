namespace BobsCorn.API.Services
{
    public interface IRateLimiterService
    {
        bool TryPurchase(string customerId);
    }
}