namespace TizianaTerenzi.Services.Models
{
    public class OrderProductServiceModel
    {
        public int Id { get; set; }

        public string ProductId { get; set; }

        public ProductServiceModel Product { get; set; }

        public int Quantity { get; set; }

        public decimal Price { get; set; }
    }
}
