using Moq;
using ProductManagementAPI.Application.Interfaces;
using ProductManagementAPI.Application.Services;
using ProductManagementAPI.Domain.Entities;
using ProductManagementAPI.Infrastructure.Data.Repositories;
using Xunit;

namespace ProductManagementAPI.Tests.Services;

public class ProductServiceTests
{
    [Fact]
    public async Task GetAllAsync_ShouldReturnProducts()
    {
        // Arrange

        var mockRepo = new Mock<IProductRepository>();

        var products = new List<Product>
        {
            new Product
            {
                Id = 1,
                ProductName = "Laptop"
            },

            new Product
            {
                Id = 2,
                ProductName = "Mobile"
            }
        };

        mockRepo.Setup(x => x.GetAllAsync())
                .ReturnsAsync(products);

        var service = new ProductService(mockRepo.Object);

        // Act

        var result = await service.GetAllAsync();

        // Assert

        Assert.NotNull(result);

        Assert.Equal(2, result.Count());
    }
}