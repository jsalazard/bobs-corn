namespace BobsCorn.API.Models
{
    public class CornPurchase
    {
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        public int Quantity { get; set; }
        public DateTime PurchaseDate { get; set; }
    }
}