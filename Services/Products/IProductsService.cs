using RATI_SHOP.Common;
using RATI_SHOP.DTOs.Products.Requests;
using RATI_SHOP.DTOs.Products.Responses;
using RATI_SHOP.Models;

namespace RATI_SHOP.Services.Products;

public interface IProductsService
{
    Task<Result> Create(CreateProductRequest req);
    Task<Result> Edit(EditProductRequest req);
    Task<Result> Delete(int id);
    Task<Result<List<ProductResponse>>> Filter(FilterProductsRequest req);
    Task<Result<List<ProductResponse>>> GetAll();
    Task<Result<Product>> GetDetails(int id);
}