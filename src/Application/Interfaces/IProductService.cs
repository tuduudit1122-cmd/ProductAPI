using Application.DTOs;

namespace Application.Interfaces;

public interface IProductService
{
    Task<PagedResult<ProductDto>> GetAllAsync(int page, int pageSize);
    Task<ProductDto> GetByIdAsync(int id);
    Task<ProductDto> CreateAsync(CreateProductDto dto, string username);
    Task<ProductDto> UpdateAsync(int id, UpdateProductDto dto, string username);
    Task DeleteAsync(int id);
}