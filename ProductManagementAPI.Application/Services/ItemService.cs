using ProductManagementAPI.Domain.Entities;

public class ItemService : IItemService
{
    private readonly IItemRepository _repository;

    public ItemService(IItemRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<Item>> GetAllAsync()
    {
        return await _repository.GetAllAsync();
    }

    public async Task<Item?> GetByIdAsync(int id)
    {
        return await _repository.GetByIdAsync(id);
    }

    public async Task AddAsync(Item item)
    {
        await _repository.AddAsync(item);
    }

    public async Task UpdateAsync(Item item)
    {
        await _repository.UpdateAsync(item);
    }

    public async Task DeleteAsync(int id)
    {
        await _repository.DeleteAsync(id);
    }
    public async Task<IEnumerable<Item>> GetPagedAsync(
    int pageNumber,
    int pageSize)
    {
        return await _repository
            .GetPagedAsync(pageNumber, pageSize);
    }
}