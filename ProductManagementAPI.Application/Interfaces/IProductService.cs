using ProductManagementAPI.Domain.Entities;

namespace ProductManagementAPI.Application.Interfaces;

public interface IProductService
{
    Task<IEnumerable<Product>> GetAllAsync();

    Task<Product?> GetByIdAsync(int id);

    Task AddAsync(Product product);

    Task UpdateAsync(Product product);

    Task DeleteAsync(int id);
    Task<IEnumerable<Product>> GetPagedAsync(
    int pageNumber,
    int pageSize);
}