using Xunit;
using Moq;
using Microsoft.AspNetCore.Mvc;

using ProductManagementAPI.Controllers;

using ProductManagementAPI.Application.Interfaces;

using ProductManagementAPI.Domain.Entities;

namespace ProductManagementAPI.Tests.Controllers;

public class ProductsControllerTests
{
    [Fact]
    public async Task GetAll_ShouldReturnOkResult()
    {
        // Arrange

        var mockService = new Mock<IProductService>();

        mockService.Setup(x => x.GetAllAsync())

            .ReturnsAsync(new List<Product>
            {
                new Product
                {
                    Id = 1,
                    ProductName = "Laptop"
                }
            });

        var controller =
            new ProductsController(mockService.Object);

        // Act

        var result = await controller.GetAll();

        // Assert

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task GetById_WhenProductNotFound_ShouldReturnNotFound()
    {
        // Arrange

        var mockService = new Mock<IProductService>();

        mockService.Setup(x => x.GetByIdAsync(1))
                   .ReturnsAsync((Product)null);

        var controller =
            new ProductsController(mockService.Object);

        // Act

        var result = await controller.GetById(1);

        // Assert

        Assert.IsType<NotFoundResult>(result);
    }
}