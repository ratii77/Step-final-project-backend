using Microsoft.AspNetCore.Mvc;

namespace RATI_SHOP.DTOs.Products.Requests;

public class FilterProductsRequest
{
    [FromQuery]
    public string? Query { get; set; }

    [FromQuery]
    public double? MaxPrice { get; set; }

    [FromQuery]
    public int? CategoryId { get; set; }
}