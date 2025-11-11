using RATI_SHOP.Common;
using RATI_SHOP.Models;

namespace RATI_SHOP.Services.Categories;

public interface ICategoriesService
{
    Task<Result> Create(string name);
    Task<Result> Edit(string name, int id);
    Task<Result> Delete(int id);
    Task<Result<List<Category>>> GetAll();
}