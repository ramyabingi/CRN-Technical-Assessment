using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProductManagementAPI.Application.DTOs;
using ProductManagementAPI.Domain.Entities;
[Authorize]
[ApiController]
[ApiVersion("1.0")]

[Route("api/v{version:apiVersion}/[controller]")]
public class ItemsController : ControllerBase
{
    private readonly IItemService _service;

    public ItemsController(IItemService service)
    {
        _service = service;
    }

    [HttpGet]
    //public async Task<IActionResult> GetAll()
    //{
    //    return Ok(await _service.GetAllAsync());
    //}
    public async Task<IActionResult> GetAll(
    int pageNumber = 1,
    int pageSize = 10)
    {
        var items = await _service
            .GetPagedAsync(
                pageNumber,
                pageSize);

        return Ok(items);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var item = await _service.GetByIdAsync(id);

        if (item == null)
            return NotFound();

        return Ok(item);
    }
    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateItemDto dto)
    {
        var item = new Item
        {
            ProductId = dto.ProductId,
            ItemName = dto.ItemName,
            Quantity = dto.Quantity
        };

        await _service.AddAsync(item);

        return Ok(item);
    }
    [Authorize(Roles = "Admin")]
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, UpdateItemDto dto)
    {
        var item = await _service.GetByIdAsync(id);

        if (item == null)
            return NotFound();

        item.ItemName = dto.ItemName;
        item.Quantity = dto.Quantity;

        await _service.UpdateAsync(item);

        return Ok(item);
    }
    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.DeleteAsync(id);

        return NoContent();
    }
  
}