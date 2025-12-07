using Repository.Models;

namespace Repository
{
  public interface IProductRepository
  {
    Task<List<Product>> GetProducts(int[]? categoryId, int? minPrice, int? maxPrice, int? limit, int? page, bool desc);
    Task<IEnumerable<Product>> GetProducts();
  }
}