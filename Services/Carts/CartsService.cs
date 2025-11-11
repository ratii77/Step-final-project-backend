using Microsoft.EntityFrameworkCore;
using RATI_SHOP.Common;
using RATI_SHOP.Data;
using RATI_SHOP.DTOs.Carts;
using RATI_SHOP.DTOs.Products.Responses;
using RATI_SHOP.Models;

namespace RATI_SHOP.Services.Carts;

public class CartsService : ICartsService
{
    private readonly DataContext _context;

    public CartsService(DataContext context)
    {
        _context = context;
    }

    public async Task<Result> Create(int productId, int userId)
    {
        CartItem item = new CartItem()
        {
            ProductId = productId,
            UserId = userId,
            Quantity = 1,
        };

        _context.CartItems.Add(item);
        await _context.SaveChangesAsync();

        return Result.Success();
    }

    public async Task<Result> Edit(EditCartRequest req)
    {
        var item = await _context.CartItems.FindAsync(req.itemId);

        if (item == null) return Result.Failure(404, "Cart item not found");

        item.Quantity = req.quantity;

        await _context.SaveChangesAsync();

        return Result.Success();
    }

    public async Task<Result> Delete(int id)
    {
        var item = await _context.CartItems.FindAsync(id);

        if (item == null) return Result.Failure(404, "Cart item not found");

        _context.CartItems.Remove(item);
        await _context.SaveChangesAsync();

        return Result.Success();
    }

    public async Task<Result<List<CartResponse>>> Get(int userId)
    {
        var items = await _context.CartItems
            .Include(e => e.Product)
            .Where(x => x.UserId == userId)
            .Select(e => new CartResponse()
            {
                Id = e.Id,
                Quantity = e.Quantity,
                Product = new ProductResponse()
                {
                    Id = e.Product.Id,
                    Image = e.Product.Image,
                    Price = e.Product.Price,
                    Title = e.Product.Title,
                    Description = e.Product.Description,
                }
            })
            .ToListAsync();

        return Result<List<CartResponse>>.Success(items);
    }

    public async Task<Result> Checkout(int userId)
    {
        var items = await _context.CartItems
            .Where(e => e.UserId == userId)
            .ToListAsync();

        _context.CartItems.RemoveRange(items);
        await _context.SaveChangesAsync();

        return Result.Success();
    }
}