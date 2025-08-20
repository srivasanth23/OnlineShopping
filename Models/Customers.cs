using System.ComponentModel.DataAnnotations;

namespace OnlineShopping.Models
{
    public class Customers
    {
        [Key]
        public int CustomerId { get; set; }
        [Required]
        public string? CustomerName { get; set; }

        [EmailAddress]
        public string? CustomerEmail { get; set; }
    }
}
