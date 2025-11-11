using RATI_SHOP.Common;
using RATI_SHOP.DTOs.Carts;
using RATI_SHOP.Models;

namespace RATI_SHOP.Services.Carts;

public interface ICartsService
{
    Task<Result> Create(int productId, int userId);
    Task<Result> Edit(EditCartRequest req);
    Task<Result> Delete(int id);
    Task<Result<List<CartResponse>>> Get(int userId);
    Task<Result> Checkout(int userId);
}