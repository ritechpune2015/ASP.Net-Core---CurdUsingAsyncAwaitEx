using Microsoft.EntityFrameworkCore;

namespace CurdUsingAsyncAwaitEx.Models
{
	public class CompanyContext:DbContext
	{
		public CompanyContext(DbContextOptions<CompanyContext> options) : base(options) { }

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			modelBuilder.Entity<Product>().HasData(
				 new Product() {ProductID=1,ProductName="Mouse",Mfgname="Intex",Price=450},
				 new Product() { ProductID = 2, ProductName = "Keyboard", Mfgname = "Logitech", Price =850 },
				  new Product() { ProductID = 3, ProductName = "Monitor", Mfgname = "LG", Price = 1850 }
				);
		}
		public DbSet<Product> Products { get; set; }
	}
}
