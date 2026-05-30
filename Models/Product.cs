namespace API_Cafe.Models
{
    public class Product
    {
        public Guid ProductId { get; set; }

        public Guid CategoryId { get; set; }

        public string ProductName { get; set; } = "";

        public string? Description { get; set; }

        public decimal Price { get; set; }

        public string? ImageUrl { get; set; }

        public bool IsAvailable { get; set; }

        public bool IsFeatured { get; set; }

        public bool IsBestSeller { get; set; }

        public DateTime CreatedAt { get; set; }

        public Category Category { get; set; } = null!;
    }
}
