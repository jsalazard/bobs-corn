using Microsoft.EntityFrameworkCore;
using BobsCorn.API.Models;

namespace BobsCorn.API.Data;

public class CornContext : DbContext
{
    public CornContext(DbContextOptions<CornContext> options) : base(options) { }

    public DbSet<CustomerPurchase> CustomerPurchases { get; set; } = null!;
    
    public DbSet<PurchaseLog> PurchaseLogs { get; set; } = null!;
}

public class CustomerPurchase
{
    public int Id { get; set; }
    public string CustomerId { get; set; } = string.Empty;
    public int TotalCorn { get; set; }
}

public class PurchaseLog
{
    public int Id { get; set; }
    public string CustomerId { get; set; } = string.Empty;
    public DateTime LastPurchaseTime { get; set; }
}