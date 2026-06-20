using ProductManagementAPI.Application.Interfaces;
using ProductManagementAPI.Domain.Entities;
using ProductManagementAPI.Infrastructure.Data.Repositories;
//using ProductManagementAPI.Application.Interfaces;

namespace ProductManagementAPI.Application.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _repository;

    public ProductService(IProductRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<Product>> GetAllAsync()
    {
        return await _repository.GetAllAsync();
    }

    public async Task<Product?> GetByIdAsync(int id)
    {
        return await _repository.GetByIdAsync(id);
    }

    public async Task AddAsync(Product product)
    {
        product.CreatedOn = DateTime.Now;

        await _repository.AddAsync(product);
    }

    public async Task UpdateAsync(Product product)
    {
        product.ModifiedOn = DateTime.Now;

        await _repository.UpdateAsync(product);
    }

    public async Task DeleteAsync(int id)
    {
        var product = await _repository.GetByIdAsync(id);

        if (product == null)
            throw new Exception("Product not found");

        await _repository.DeleteAsync(product);
    }
    public async Task<IEnumerable<Product>> GetPagedAsync(
    int pageNumber,
    int pageSize)
    {
        return await _repository
            .GetPagedAsync(pageNumber, pageSize);
    }
}