using DotNET10Goal.Models;
using Microsoft.EntityFrameworkCore;

namespace DotNET10Goal.Data;

public static class Seed
{
    public static async Task Run(DbContext context, bool _, CancellationToken ct)
    {
        if (await context.Set<Category>().AnyAsync(ct))
            return;

        var laptops = new Category { Name = "Laptops" };
        var phones = new Category { Name = "Phones" };
        var accessories = new Category { Name = "Accessories" };

        laptops.Products.Add(new Product
        {
            Name = "ThinkPad X1",
            Price = 145000,
            Stock = 12,
            Reviews =
            [
                new Review { Rating = 5, Comment = "Great keyboard" },
                new Review { Rating = 4, Comment = "Pricey" }
            ]
        });
        laptops.Products.Add(new Product
        {
            Name = "MacBook Air M4",
            Price = 114900,
            Stock = 20,
            Reviews = [new Review { Rating = 5, Comment = "Battery lasts all day" }]
        });
        laptops.Products.Add(new Product { Name = "Dell XPS 13", Price = 99000, Stock = 0 });
        laptops.Products.Add(new Product { Name = "Old Inspiron", Price = 35000, Stock = 0, IsDiscontinued = true });

        phones.Products.Add(new Product
        {
            Name = "Pixel 10",
            Price = 79999,
            Stock = 30,
            Reviews = [new Review { Rating = 4, Comment = "Camera is solid" }]
        });
        phones.Products.Add(new Product { Name = "iPhone 17", Price = 82900, Stock = 25 });
        phones.Products.Add(new Product { Name = "Galaxy S25", Price = 74999, Stock = 5 });
        phones.Products.Add(new Product { Name = "Test phone", Price = 1, Stock = 1, IsDeleted = true });

        context.Add(laptops);
        context.Add(phones);
        context.Add(accessories);
        await context.SaveChangesAsync(ct);
    }
}
