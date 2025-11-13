using System.ComponentModel.DataAnnotations;

namespace Orders_Ms.Controllers.Models
{
    public class Order
    {
        [Key]
        public int OrderId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public double Amount { get; set; }
    }
}
