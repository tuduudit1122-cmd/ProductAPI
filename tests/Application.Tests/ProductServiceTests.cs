using Application.Services;
using Domain.Entities;
using Application.Interfaces;
using Moq;
using FluentAssertions;
using AutoMapper;

namespace Application.Tests;

public class ProductServiceTests
{
    private readonly Mock<IProductRepository> _repoMock = new();
    private readonly Mock<IMapper> _mapperMock = new();

    [Fact]
    public async Task GetByIdAsync_ThrowsNotFoundException_WhenNotExists()
    {
        _repoMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Product?)null);
        var service = new ProductService(_repoMock.Object, _mapperMock.Object);
        await Assert.ThrowsAsync<Domain.Exceptions.NotFoundException>(() => service.GetByIdAsync(99));
    }

    [Fact]
    public async Task DeleteAsync_ThrowsNotFoundException_WhenNotExists()
    {
        _repoMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Product?)null);
        var service = new ProductService(_repoMock.Object, _mapperMock.Object);
        await Assert.ThrowsAsync<Domain.Exceptions.NotFoundException>(() => service.DeleteAsync(99));
    }
}