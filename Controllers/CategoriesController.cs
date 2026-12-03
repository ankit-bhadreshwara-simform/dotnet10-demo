using DotNET10Goal.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DotNET10Goal.Controllers;

[ApiController]
[Route("api/categories")]
public class CategoriesController : ControllerBase
{
    private readonly AppDbContext _db;

    public CategoriesController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var list = await _db.Categories
            .AsNoTracking()
            .AsSplitQuery()
            .OrderBy(c => c.Name)
            .Select(c => new
            {
                c.Id,
                c.Name,
                Products = c.Products
                    .OrderBy(p => p.Name)
                    .Select(p => new { p.Id, p.Name, p.Price, p.Stock })
            })
            .ToListAsync();

        return Ok(list);
    }
}
