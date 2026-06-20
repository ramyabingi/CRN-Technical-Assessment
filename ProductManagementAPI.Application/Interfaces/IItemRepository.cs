using ProductManagementAPI.Domain.Entities;

public interface IItemRepository
{
    Task<IEnumerable<Item>> GetAllAsync();

    Task<Item?> GetByIdAsync(int id);

    Task AddAsync(Item item);

    Task UpdateAsync(Item item);

    Task DeleteAsync(int id);
    Task<IEnumerable<Item>> GetPagedAsync(
    int pageNumber,
    int pageSize);
}