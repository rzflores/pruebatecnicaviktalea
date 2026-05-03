namespace CatalogOrders.Api.Controllers;

using CatalogOrders.Api.DTOs.Categories;
using CatalogOrders.Domain.BusinessRules;
using CatalogOrders.Domain.Entities;
using CatalogOrders.Domain.Interfaces.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/categories")]
[Authorize]
public class CategoriesController : ControllerBase
{
    private readonly ICategoryRepository _categoryRepository;

    public CategoriesController(ICategoryRepository categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        var result = await _categoryRepository.GetAllAsync(page, pageSize);

        return Ok(new
        {
            items = result.Items.Select(c => new CategoryDto
            {
                Id = c.Id,
                Name = c.Name,
                IsActive = c.IsActive
            }),
            totalCount = result.TotalCount,
            totalPages = result.TotalPages,
            page = result.Page
        });
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var category = await _categoryRepository.GetByIdAsync(id);
        if (category is null) return NotFound(new { message = "Categoría no encontrada." });

        return Ok(new CategoryDto
        {
            Id = category.Id,
            Name = category.Name,
            IsActive = category.IsActive
        });
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([FromBody] CreateCategoryRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            return BadRequest(new { message = "El nombre es obligatorio." });

        var category = new Category
        {
            Id = Guid.NewGuid(),
            Name = request.Name
        };

        await _categoryRepository.AddAsync(category);
        await _categoryRepository.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = category.Id },
            new CategoryDto { Id = category.Id, Name = category.Name, IsActive = category.IsActive });
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateCategoryRequest request)
    {
        var category = await _categoryRepository.GetByIdAsync(id);
        if (category is null) return NotFound(new { message = "Categoría no encontrada." });

        if (string.IsNullOrWhiteSpace(request.Name))
            return BadRequest(new { message = "El nombre es obligatorio." });

        category.Name = request.Name;
        _categoryRepository.Update(category);
        await _categoryRepository.SaveChangesAsync();

        return Ok(new CategoryDto { Id = category.Id, Name = category.Name, IsActive = category.IsActive });
    }

    [HttpPatch("{id}/deactivate")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Deactivate(Guid id)
    {
        var category = await _categoryRepository.GetByIdAsync(id);
        if (category is null) return NotFound(new { message = "Categoría no encontrada." });

        var hasActiveProducts = await _categoryRepository.HasActiveProductsAsync(id);
        var rule = CategoryRules.CanDeactivate(hasActiveProducts);

        if (!rule.IsSuccess)
            return UnprocessableEntity(new { message = rule.Error });

        category.IsActive = false;
        _categoryRepository.Update(category);
        await _categoryRepository.SaveChangesAsync();

        return NoContent();
    }
}