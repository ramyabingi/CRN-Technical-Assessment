using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProductManagementAPI.Application.DTOs;
using ProductManagementAPI.Application.Interfaces;
using ProductManagementAPI.Domain.Entities;

namespace ProductManagementAPI.Controllers;
[Authorize]
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _service;

    public ProductsController(IProductService service)
    {
        _service = service;
    }
    [Authorize]
    [HttpGet]
    public async Task<IActionResult> GetAll(
    int pageNumber = 1,
    int pageSize = 10)
    {
        var products =
            await _service.GetPagedAsync(
                pageNumber,
                pageSize);

        return Ok(products);
    }
    //public async Task<IActionResult> GetAll()
    //{
    //    var products = await _service.GetAllAsync();

    //    return Ok(products);
    //}
    [Authorize]
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var product = await _service.GetByIdAsync(id);

        if (product == null)
            return NotFound();

        return Ok(product);
    }
    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateProductDto dto)
    {
        var product = new Product
        {
            ProductName = dto.ProductName,
            CreatedBy = dto.CreatedBy,
            CreatedOn = DateTime.Now
        };

        await _service.AddAsync(product);

        return Ok(product);
    }
    [Authorize(Roles = "Admin")]
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(
    int id,
    [FromBody] UpdateProductDto dto)
    {
        var product = await _service.GetByIdAsync(id);

        if (product == null)
            return NotFound();

        product.ProductName = dto.ProductName;
        product.CreatedBy = dto.CreatedBy;
        product.ModifiedOn = DateTime.Now;

        await _service.UpdateAsync(product);

        return Ok(product);
    }
    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.DeleteAsync(id);

        return NoContent();
    }
}