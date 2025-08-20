using System.ComponentModel.DataAnnotations;

namespace OnlineShopping.Models
{
    public class Products
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string? Product_Name { get; set; }
        [Required]
        public string? Product_Description { get; set; }
        [Required]
        public double Price { get; set; }
        [Required]
        public int Stock_Quantity { get; set; }

        public Products() { }

        public Products(int id, string? product_name, string? product_description, double price, int stock_quantity)
        {
            Id = id;
            Product_Name = product_name;
            Product_Description = product_description;
            Price = price;
            Stock_Quantity = stock_quantity;
        }

        public override string ToString()
        {
            return $"Product Name : {Product_Name}, Product Description : {Product_Description}, Price : {Price}, Stock_Quantity : {Stock_Quantity}";
        }
    }
}
