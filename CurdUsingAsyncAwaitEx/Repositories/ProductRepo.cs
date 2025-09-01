using CurdUsingAsyncAwaitEx.Models;
using Microsoft.EntityFrameworkCore;

namespace CurdUsingAsyncAwaitEx.Repositories
{
	public class ProductRepo : IProduct
	{
		CompanyContext cc;
		public ProductRepo(CompanyContext cc)
		{ 
		  this.cc=cc;
		}
		public async Task Add(Product product)
		{
			 await this.cc.Products.AddAsync(product);
			 await this.cc.SaveChangesAsync();
		}

		public async Task Delete(long id)
		{
			var rec = await this.cc.Products.FindAsync(id);
			this.cc.Remove(rec);
			await this.cc.SaveChangesAsync();
		}

		public async Task<List<Product>> GetAll()
		{
			return await this.cc.Products.ToListAsync();
		}

		public async Task<Product> GetByID(long id)
		{
			return await this.cc.Products.FindAsync(id);
		}

		public async Task Update(Product product)
		{
			this.cc.Entry(product).State = EntityState.Modified;
			await this.cc.SaveChangesAsync();
		}
	}
}
