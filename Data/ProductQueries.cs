using DotNET10Goal.Models;
using Microsoft.EntityFrameworkCore;

namespace DotNET10Goal.Data;

public static class ProductQueries
{
    public static readonly Func<AppDbContext, int, Task<Product?>> ById =
        EF.CompileAsyncQuery((AppDbContext db, int id) =>
            db.Products.AsNoTracking().FirstOrDefault(p => p.Id == id));
}
