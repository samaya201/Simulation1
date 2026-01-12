using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using sim1.Context;
using sim1.Helpers;
using sim1.Models;
using sim1.ViewModels.ProductViewModels;
using System.Threading.Tasks;

namespace sim1.Areas.Admin.Controllers;
[Area("Admin")]

public class ProductController: Controller
{
    private readonly AppDbContext _context;
    private readonly IWebHostEnvironment _environment;
    private readonly string folderPath ;

    public ProductController(AppDbContext context, IWebHostEnvironment environment)
    {
        _context = context;
        _environment = environment;
        folderPath  = Path.Combine(_environment.WebRootPath, "assets", "images");
    }

    public async Task<IActionResult> Index()
    {
        var products = await _context.Products.Select(product => new ProductGetVM()
        {
            Id=product.Id,
            Title=product.Title,
            Description=product.Description,
            Rating=product.Rating,
            Price=product.Price,
            ImagePath=product.ImagePath,
            CategoryName=product.Category.Name
        }).ToListAsync();
        return View(products);
    }

    public async Task<IActionResult> Create()
    {
        await SendCategoriesWithViewBag();
        return View();
    }

    [HttpPost]

    public async Task<IActionResult> Create(ProductCreateVM vm)
    {
        await SendCategoriesWithViewBag();

        if(!ModelState.IsValid)
        return View(vm);
        //Category check
        var isExistCategory= await _context.Categories.AnyAsync(x=>x.Id == vm.CategoryId);

        if (!isExistCategory)
        {
            ModelState.AddModelError("CategoryId", "This category id not found!");
            return View(vm);
        }

        //Image size check

        if(vm.Image.Length> 2 * 1024 * 1024)
        {
            ModelState.AddModelError("Image", "Image size must be less than 2mb!");
            return View(vm);
        }
        //Check file is it image

        if (!vm.Image.ContentType.Contains("image"))
        {
            ModelState.AddModelError("Image", "File  must be image type!");
            return View(vm);
        }
        //Create Image

        string uniqueFileName = await vm.Image.FileUploadToAsync(folderPath);
        
        Product product = new()
        {
           Title=vm.Title,
           Description=vm.Description,
           Rating=vm.Rating,
           Price=vm.Price,
           CategoryId=vm.CategoryId,
           ImagePath=uniqueFileName

        };
        await _context.Products.AddAsync(product);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));

    }

    public async Task<IActionResult> Delete(int id)
    {
        var products= await _context.Products.FindAsync(id);
        if (products == null) 
            return NotFound();
        _context.Products.Remove(products);
        await _context.SaveChangesAsync();
       

        string deletedFilePath = Path.Combine(folderPath, products.ImagePath);

        FileHelper.FileDelete(deletedFilePath);

        return RedirectToAction("Index");
    }

    public async Task<IActionResult> Update(int id)
    {
        var product=await _context.Products.FindAsync(id);
        if (product == null)
            return NotFound();



        ProductUpdateVM vm = new()
        {
            Id = product.Id,
            Title = product.Title,
            Description = product.Description,
            Rating = product.Rating,
            Price = product.Price,
            CategoryId = product.CategoryId

        };
       await  SendCategoriesWithViewBag();
        return View(vm);

    }

    [HttpPost]
    public async Task<IActionResult> Update(ProductUpdateVM vm)
    {
        await SendCategoriesWithViewBag();


        if (!ModelState.IsValid)
            return View(vm);

        var existProduct=await _context.Products.FindAsync(vm.Id);

        if (existProduct is null)
            return BadRequest();
        var isExistCategory = await _context.Categories.AnyAsync(x => x.Id == vm.CategoryId);

        if (!isExistCategory)
        {
            ModelState.AddModelError("CategoryId", "This category id not found!");
            return View(vm);
        }

        if (!vm.Image?.CheckSize(2)??false)
        {
            ModelState.AddModelError("Image", "Image size must be less than 2mb!");
            return View(vm);
        }
        //Check file is it image

        if (!vm.Image?.CheckType("image")?? false)
        {
            ModelState.AddModelError("Image", "File  must be image type!");
            return View(vm);
        }

        existProduct.Title = vm.Title;
        existProduct.Description = vm.Description;
        existProduct.Price = vm.Price;
        existProduct.Rating = vm.Rating;
        existProduct.CategoryId = vm.CategoryId;
        
        if(vm.Image is { })
        {
            string newImagePath =  await vm.Image.FileUploadToAsync(folderPath);
            string deletedImagePath=Path.Combine(folderPath, existProduct.ImagePath);
            FileHelper.FileDelete(deletedImagePath);
            existProduct.ImagePath = newImagePath;
        }
        _context.Products.Update(existProduct);
        await _context.SaveChangesAsync();

        return RedirectToAction("Index");
    }
    private async Task SendCategoriesWithViewBag()
    {
        var categories = await _context.Categories.ToListAsync();
        ViewBag.Categories = categories;
    }
}
