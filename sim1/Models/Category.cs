using sim1.Models.Common;

namespace sim1.Models;

public class Category : BaseEntity 
{
    public string Name { get; set; } = null!;
    public ICollection<Product> Products { get; set; } = [];
}
