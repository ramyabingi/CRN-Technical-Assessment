using Microsoft.EntityFrameworkCore;
using ProductManagementAPI.Domain.Entities;
using ProductManagementAPI.Infrastructure.Data;

public class ItemRepository : IItemRepository
{
    private readonly ApplicationDbContext _context;

    public ItemRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Item>> GetAllAsync()
    {
        return await _context.Items.AsNoTracking()
      .ToListAsync();
    }

    public async Task<Item?> GetByIdAsync(int id)
    {
        return await _context.Items

        .AsNoTracking()

        .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task AddAsync(Item item)
    {
        await _context.Items.AddAsync(item);

        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Item item)
    {
        _context.Items.Update(item);

        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var item = await _context.Items.FindAsync(id);

        if (item != null)
        {
            _context.Items.Remove(item);

            await _context.SaveChangesAsync();
        }
    }
    public async Task<IEnumerable<Item>> GetPagedAsync(
    int pageNumber,
    int pageSize)
    {
        return await _context.Items

            .AsNoTracking()

            .Skip((pageNumber - 1) * pageSize)

            .Take(pageSize)

            .ToListAsync();
    }
}