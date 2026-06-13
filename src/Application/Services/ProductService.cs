using Application.DTOs;
using Application.Interfaces;
using AutoMapper;
using Domain.Entities;
using Domain.Exceptions;

namespace Application.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _repo;
    private readonly IMapper _mapper;

    public ProductService(IProductRepository repo, IMapper mapper)
    {
        _repo = repo;
        _mapper = mapper;
    }

    public async Task<PagedResult<ProductDto>> GetAllAsync(int page, int pageSize)
    {
        var (items, total) = await _repo.GetAllAsync(page, pageSize);
        return new PagedResult<ProductDto>
        {
            Items = _mapper.Map<List<ProductDto>>(items),
            TotalCount = total,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<ProductDto> GetByIdAsync(int id)
    {
        var product = await _repo.GetByIdAsync(id)
            ?? throw new NotFoundException(nameof(Product), id);
        return _mapper.Map<ProductDto>(product);
    }

    public async Task<ProductDto> CreateAsync(CreateProductDto dto, string username)
    {
        var product = _mapper.Map<Product>(dto);
        product.CreatedBy = username;
        product.CreatedOn = DateTime.UtcNow;
        var created = await _repo.CreateAsync(product);
        return _mapper.Map<ProductDto>(created);
    }

    public async Task<ProductDto> UpdateAsync(int id, UpdateProductDto dto, string username)
    {
        var product = await _repo.GetByIdAsync(id)
            ?? throw new NotFoundException(nameof(Product), id);
        _mapper.Map(dto, product);
        product.ModifiedBy = username;
        product.ModifiedOn = DateTime.UtcNow;
        var updated = await _repo.UpdateAsync(product);
        return _mapper.Map<ProductDto>(updated);
    }

    public async Task DeleteAsync(int id)
    {
        var product = await _repo.GetByIdAsync(id)
            ?? throw new NotFoundException(nameof(Product), id);
        await _repo.DeleteAsync(product);
    }
}