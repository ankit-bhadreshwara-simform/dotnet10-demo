using DotNET10Goal.Data;
using DotNET10Goal.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DotNET10Goal.Controllers;

[ApiController]
[Route("api/products")]
public class ProductsController : ControllerBase
{
    private readonly AppDbContext _db;

    public ProductsController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(string? term)
    {
        var query = _db.Products.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(term))
            query = query.Where(p => EF.Functions.Like(p.Name, "%" + term + "%"));

        var list = await query
            .OrderBy(p => p.Name)
            .Select(p => new ProductItem
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                Stock = p.Stock
            })
            .ToListAsync();

        return Ok(list);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id)
    {
        var product = await ProductQueries.ById(_db, id);
        if (product == null)
            return NotFound();

        return Ok(product);
    }

    [HttpPost]
    public async Task<IActionResult> Add(List<AddProduct> items)
    {
        var rows = new List<Product>();
        foreach (var item in items)
        {
            rows.Add(new Product
            {
                Name = item.Name,
                Price = item.Price,
                Stock = item.Stock,
                CategoryId = item.CategoryId
            });
        }

        _db.Products.AddRange(rows);
        var count = await _db.SaveChangesAsync();
        return Ok(new { count });
    }
}

public class AddProduct
{
    public string Name { get; set; } = "";
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public int CategoryId { get; set; }
}
