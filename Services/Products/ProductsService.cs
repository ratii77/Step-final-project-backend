using Microsoft.EntityFrameworkCore;
using RATI_SHOP.DTOs.Products.Requests;
using RATI_SHOP.Common;
using RATI_SHOP.Data;
using RATI_SHOP.DTOs.Products.Responses;
using RATI_SHOP.Models;

namespace RATI_SHOP.Services.Products;

public class ProductsService : IProductsService
{
    private readonly DataContext _context;

    public ProductsService(DataContext context)
    {
        _context = context;
    }

    public async Task<Result> Create(CreateProductRequest req)
    {
        Product product = new Product()
        {
            Title = req.Title,
            Price = req.Price,
            Image = req.Image,
            CategoryId = req.CategoryId,
            Description = req.Description,
        };

        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        return Result.Success();
    }

    public async Task<Result> Edit(EditProductRequest req)
    {
        var product = await _context.Products.FindAsync(req.ProductId);

        if (product == null) return Result.Failure(404, "Product not found");

        if (!string.IsNullOrWhiteSpace(req.Title)) product.Title = req.Title;

        if (!string.IsNullOrWhiteSpace(req.Description)) product.Description = req.Description;

        if (!string.IsNullOrWhiteSpace(req.Image)) product.Image = req.Image;

        if (req.CategoryId.HasValue) product.CategoryId = req.CategoryId.Value;

        if (req.Price.HasValue) product.Price = req.Price.Value;


        await _context.SaveChangesAsync();

        return Result.Success();
    }

    public async Task<Result> Delete(int id)
    {
        var product = await _context.Products.FindAsync(id);

        if (product == null) return Result.Failure(404, "Product not found");

        _context.Products.Remove(product);
        await _context.SaveChangesAsync();

        return Result.Success();
    }

    public async Task<Result<List<ProductResponse>>> Filter(FilterProductsRequest req)
    {
        var query = _context.Products.AsQueryable();

        if (req.CategoryId.HasValue)
            query = query.Where(x => x.CategoryId == req.CategoryId);

        if (req.MaxPrice.HasValue)
            query = query.Where(x => x.Price <= req.MaxPrice.Value);

        if (!string.IsNullOrWhiteSpace(req.Query))
            query = query.Where(x =>
                x.Title.ToLower().Contains(req.Query.ToLower()) ||
                x.Description.ToLower().Contains(req.Query.ToLower())
            );

        var products = await query
            .Select(e => new ProductResponse()
            {
                Id = e.Id,
                Image = e.Image,
                Title = e.Title,
                Price = e.Price,
                Description = e.Description,
            })
            .ToListAsync();

        return Result<List<ProductResponse>>.Success(products);
    }

    public async Task<Result<List<ProductResponse>>> GetAll()
    {
        var products = await _context.Products
            .Select(e => new ProductResponse()
            {
                Id = e.Id,
                Image = e.Image,
                Title = e.Title,
                Price = e.Price,
                Description = e.Description,
            }).ToListAsync();

        return Result<List<ProductResponse>>.Success(products);
    }

    public async Task<Result<Product>> GetDetails(int id)
    {
        var product = await _context.Products
            .FirstOrDefaultAsync(e => e.Id == id);

        if (product == null) return Result<Product>.Failure(404, "Product not found");

        return Result<Product>.Success(product);
    }
}