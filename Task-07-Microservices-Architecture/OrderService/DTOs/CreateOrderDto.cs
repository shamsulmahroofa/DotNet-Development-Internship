
using System.ComponentModel.DataAnnotations;

namespace OrderService.DTOs
{
    public class CreateOrderDto
    {
        [Required]
        [StringLength(100)]
        public string CustomerName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string CustomerEmail { get; set; } = string.Empty;

        [Range(1, int.MaxValue)]
        public int ProductId { get; set; }

        [Range(1, 10000)]
        public int Quantity { get; set; }
    }
}
