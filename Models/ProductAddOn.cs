using API_Cafe.Models;
namespace API_Cafe.Models
{
    public class ProductAddOn
    {
        public Guid ProductAddOnId { get; set; }

        public Guid ProductId { get; set; }
        public Product Product { get; set; }   // ✅ ADD THIS

        public Guid AddOnId { get; set; }
      //  public AddOn AddOn { get; set; }       // ✅ ADD THIS
    }
}
