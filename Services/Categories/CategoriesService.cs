using Microsoft.EntityFrameworkCore;
using RATI_SHOP.Common;
using RATI_SHOP.Data;
using RATI_SHOP.Models;

namespace RATI_SHOP.Services.Categories;

public class CategoriesService : ICategoriesService
{
    private readonly DataContext _context;

    public CategoriesService(DataContext context)
    {
        _context = context;
    }

    public async Task<Result> Create(string name)
    {
        Category category = new Category() { Name = name };

        _context.Categories.Add(category);
        await _context.SaveChangesAsync();

        return Result.Success();
    }

    public async Task<Result> Edit(string name, int id)
    {
        var category = await _context.Categories.FindAsync(id);

        if (category == null) return Result.Failure(404, "Category not found");

        category.Name = name;

        await _context.SaveChangesAsync();

        return Result.Success();
    }

    public async Task<Result> Delete(int id)
    {
        var category = await _context.Categories.FindAsync(id);

        if (category == null) return Result.Failure(404, "Category not found");

        _context.Categories.Remove(category);
        await _context.SaveChangesAsync();

        return Result.Success();
    }

    public async Task<Result<List<Category>>> GetAll()
    {
        var categories = await _context.Categories.ToListAsync();

        return Result<List<Category>>.Success(categories);
    }
}