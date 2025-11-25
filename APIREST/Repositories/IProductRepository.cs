using APIREST.Entities;
using APIREST.Models;

namespace APIREST.Repositories
{
    public interface IProductRepository
    {

        Task<IEnumerable<Producto>> GetAllAsync();
        Task<Producto?> GetByIdAsync(int id);
        Task<int> CreateAsync(ProductCreateDto dto);
        Task UpdateAsync(int id, ProductUpdateDto dto);
        Task DeleteAsync(int id);
    }
}
