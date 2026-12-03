namespace DotNET10Goal.Models;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public decimal Price { get; set; }
    public int Stock { get; set; }

    public bool IsDeleted { get; set; }
    public bool IsDiscontinued { get; set; }
    public DateTime? UpdatedAt { get; set; }

    public int CategoryId { get; set; }
    public Category? Category { get; set; }

    public List<Review> Reviews { get; set; } = new();
}
