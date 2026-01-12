using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using sim1.Context;
using sim1.Models;
using sim1.ViewModels.ProductViewModels;
using System.Diagnostics;
using System.Threading.Tasks;


namespace sim1.Controllers;

public class HomeController(AppDbContext _context) : Controller
{
    public async Task<IActionResult> Index()
    {
        var products = await _context.Products.Select(product => new ProductGetVM()
        {
            Id = product.Id,
            Title = product.Title,
            Description = product.Description,
            Rating = product.Rating,
            Price = product.Price,
            ImagePath = product.ImagePath,
            CategoryName = product.Category.Name
        }).ToListAsync();
        return View(products);
    }
    
}
