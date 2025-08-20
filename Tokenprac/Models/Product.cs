namespace Tokenprac.Models
{
    public class Product
    {
        public int ProductId { get; set; }

        public string? ProductName { get; set; }

        public bool IsAvailable { get; set; }

        public decimal ProductPrice { get; set; }
    }
}
