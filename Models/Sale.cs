using System.ComponentModel.DataAnnotations;

namespace OnlineShopping.Models
{
    public class Sale
    {
        [Key]
        public int SaleId { get; set; }
        public int BookId { get; set; }

        public int CustomerId { get; set; }

        public virtual Products? ProdProduct_Name { get; set; }
        public virtual Customers? CustomerName { get; set; }
    }
}
