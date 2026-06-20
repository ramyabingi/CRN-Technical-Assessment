using ProductManagementAPI.Domain.Entities;

namespace ProductManagementAPI.Infrastructure.Data.Repositories;

public interface IProductRepository
{
    Task<IEnumerable<Product>> GetAllAsync();

    Task<Product?> GetByIdAsync(int id);

    Task AddAsync(Product product);

    Task UpdateAsync(Product product);

    Task DeleteAsync(Product product);
    Task<IEnumerable<Product>> GetPagedAsync(
    int pageNumber,
    int pageSize);
}