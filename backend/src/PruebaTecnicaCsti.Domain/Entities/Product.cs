using PruebaTecnicaCsti.Domain.Common;

namespace PruebaTecnicaCsti.Domain.Entities;

public sealed class Product : BaseAuditableEntity
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }

    public static Product Create(string name, decimal price)
    {
        return new Product
        {
            Name = name.Trim(),
            Price = price
        };
    }

    public void UpdateDetails(string name, decimal price)
    {
        Name = name.Trim();
        Price = price;
    }

    public void SoftDelete()
    {
        IsActive = false;
    }
}
