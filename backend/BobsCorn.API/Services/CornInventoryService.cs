using System.Collections.Concurrent;
using System.Linq; 
using BobsCorn.API.DTOs;
using BobsCorn.API.Data;
using Microsoft.EntityFrameworkCore;

namespace BobsCorn.API.Services;

public class CornInventoryService : ICornInventoryService
{
    //Primero se trabajo en memoria local
    //private readonly ConcurrentDictionary<string, int> _inventory = new();

    //Luego se hizo un upgrade a DB en SQLite
    private readonly CornContext _context;

    public CornInventoryService(CornContext context)
    {
        _context = context;
    }

    public int AddCorn(string customerId)
    {
        var customer = _context.CustomerPurchases.FirstOrDefault(c => c.CustomerId == customerId);
        
        if (customer == null)
        {
            customer = new CustomerPurchase { CustomerId = customerId, TotalCorn = 0 };
            _context.CustomerPurchases.Add(customer);
        }

        customer.TotalCorn++;
        _context.SaveChanges();
        return customer.TotalCorn;
        //return _inventory.AddOrUpdate(clientId, 1, (_, currentVal) => currentVal + 1);
    }

    public int GetBalance(string customerId)
    {
        return _context.CustomerPurchases
            .Where(c => c.CustomerId == customerId)
            .Select(c => c.TotalCorn)
            .FirstOrDefault();
        //return _inventory.TryGetValue(clientId, out var balance) ? balance : 0;
    }

    public List<CustomerLeaderboardDto> GetAllCustomers()
    {
        return _context.CustomerPurchases
            .OrderByDescending(c => c.TotalCorn)
            .Select(c => new CustomerLeaderboardDto 
            { 
                CustomerId = c.CustomerId, 
                TotalCorn = c.TotalCorn 
            })
            .ToList();
        /*return _inventory.Select(kvp => new CustomerInventoryDto
        {
            CustomerId = kvp.Key,
            TotalCorn = kvp.Value
        })
        .OrderByDescending(c => c.TotalCorn) 
        .ToList();*/
    }
}