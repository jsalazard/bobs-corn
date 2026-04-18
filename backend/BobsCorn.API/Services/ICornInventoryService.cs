using BobsCorn.API.DTOs; 

namespace BobsCorn.API.Services;

public interface ICornInventoryService
{
    int AddCorn(string customerId);
    int GetBalance(string customerId);
    List<CustomerLeaderboardDto> GetAllCustomers();
}