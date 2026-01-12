using sim1.Models.Common;

namespace sim1.Models;

public class Product:BaseEntity
{
    public string Title {  get; set; }=string.Empty;
    public string Description { get; set; } = string.Empty;
    public string ImagePath { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Rating { get; set; }
    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;

}
