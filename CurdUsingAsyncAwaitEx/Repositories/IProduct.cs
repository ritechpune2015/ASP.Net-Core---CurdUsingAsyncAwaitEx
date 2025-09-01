using CurdUsingAsyncAwaitEx.Models;

namespace CurdUsingAsyncAwaitEx.Repositories
{
	public interface IProduct
	{
		Task<List<Product>> GetAll();
		Task<Product> GetByID(Int64 id);
		Task Add(Product product);
		Task Update(Product product);
		Task Delete(Int64 id);	
	}
}
