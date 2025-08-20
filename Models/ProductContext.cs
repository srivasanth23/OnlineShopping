using Microsoft.EntityFrameworkCore;
using OnlineShopping.Models;

namespace OnlineShopping.Models
{
    public class ProductContext :DbContext
    {
        public ProductContext() { }

        public ProductContext(DbContextOptions<ProductContext> options) : base(options) { }

        //static string connectionString = @"Data Source=IBM-6WN3SB4\SQLEXPRESS;Initial Catalog=ProductDB;TrustServerCertificate= True; Integrated Security=True;";
        public DbSet<OnlineShopping.Models.Products> Products { get; set; } = default!; // Used to create the model in database server
        public DbSet<OnlineShopping.Models.Customers> Customers { get; set; } = default!;
        public DbSet<OnlineShopping.Models.Sale> Sale { get; set; } = default!;



        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            //if (!optionsBuilder.IsConfigured)
            //{
            base.OnConfiguring(optionsBuilder);
            //optionsBuilder.UseSqlServer(connectionString);
            //}
        }

        //protected override void OnModelCreating(ModelBuilder modelBuilder)
        //{
        //    modelBuilder.Entity<Trainee>().ToTable("Trainees");
        //    base.OnModelCreating(modelBuilder);
        //}
    }
}
