using Repository.Models;

namespace Services
{
  public interface ICategoryService
  {
    Task<IEnumerable<Category>> GetCategories();
  }
}
