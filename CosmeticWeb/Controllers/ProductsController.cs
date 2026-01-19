using CosmeticWeb.Data;
using CosmeticWeb.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Authorization;

namespace CosmeticWeb.Controllers
{
    public class ProductsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _HostEnvironment;

        public ProductsController(ApplicationDbContext context, IWebHostEnvironment hostEnvironment)
        {
            _context = context;
            _HostEnvironment = hostEnvironment;
        }

        [Authorize(Roles = "Admin,Employee")]
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.Products!.Include(p => p.Category);
            return View(await applicationDbContext.ToListAsync());
        }

        [Authorize(Roles = "Admin,Employee")]
        public IActionResult Create()
        {
            ViewData["CategoryId"] = new SelectList(_context.Categories, "Id", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Employee")]
        public async Task<IActionResult> Create([Bind("Id,Name,Price,PreviousPrice,Description,Rating,StockQuantity,CreatedAt,ModifiedAt,ImageFile,CategoryId")] Product product)
        {
            // Kontrollojmë nëse përdoruesi ka ngarkuar një foto
            if (product.ImageFile != null)
            {
                string wwwRootPath = _HostEnvironment.WebRootPath;
                string fileName = Path.GetFileNameWithoutExtension(product.ImageFile.FileName);
                string extension = Path.GetExtension(product.ImageFile.FileName);
                product.Image = fileName + DateTime.Now.ToString("yymmssfff") + extension;

                // Përdorim Path.Combine me presje për siguri
                string path = Path.Combine(wwwRootPath, "CreatedProductsImages", product.Image);

                using (var fileStream = new FileStream(path, FileMode.Create))
                {
                    await product.ImageFile.CopyToAsync(fileStream);
                }
            }

            if (ModelState.IsValid)
            {
                product.Id = Guid.NewGuid();
                product.CreatedAt = DateTime.Now;
                product.ModifiedAt = DateTime.Now;
                _context.Add(product);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewData["CategoryId"] = new SelectList(_context.Categories, "Id", "Name", product.CategoryId);
            return View(product);
        }

        [Authorize(Roles = "Admin,Employee")]
        public async Task<IActionResult> Edit(Guid? id)
        {
            if (id == null || _context.Products == null) return NotFound();

            var product = await _context.Products.FindAsync(id);
            if (product == null) return NotFound();

            ViewData["CategoryId"] = new SelectList(_context.Categories, "Id", "Name", product.CategoryId);
            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Employee")]
        public async Task<IActionResult> Edit(Guid id, [Bind("Id,Name,Price,PreviousPrice,Description,Rating,StockQuantity,CreatedAt,ModifiedAt,ImageFile,CategoryId")] Product product)
        {
            if (id != product.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    
                    var productInDb = await _context.Products!.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

                    if (productInDb == null) return NotFound();

                    if (product.ImageFile != null)
                    {
                        
                        if (!string.IsNullOrEmpty(productInDb.Image))
                        {
                            var oldImagePath = Path.Combine(_HostEnvironment.WebRootPath, "CreatedProductsImages", productInDb.Image);
                            if (System.IO.File.Exists(oldImagePath))
                            {
                                System.IO.File.Delete(oldImagePath);
                            }
                        }

                        
                        string wwwRootPath = _HostEnvironment.WebRootPath;
                        string fileName = Path.GetFileNameWithoutExtension(product.ImageFile.FileName);
                        string extension = Path.GetExtension(product.ImageFile.FileName);
                        product.Image = fileName + DateTime.Now.ToString("yymmssfff") + extension;
                        string path = Path.Combine(wwwRootPath, "CreatedProductsImages", product.Image);

                        using (var fileStream = new FileStream(path, FileMode.Create))
                        {
                            await product.ImageFile.CopyToAsync(fileStream);
                        }
                    }
                    else
                    {
                        
                        product.Image = productInDb.Image;
                    }

                    product.ModifiedAt = DateTime.Now;
                    _context.Update(product);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ProductExists(product.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["CategoryId"] = new SelectList(_context.Categories, "Id", "Name", product.CategoryId);
            return View(product);
        }

        [Authorize(Roles = "Admin,Employee")]
        public async Task<IActionResult> Delete(Guid? id)
        {
            if (id == null || _context.Products == null) return NotFound();

            var product = await _context.Products.Include(p => p.Category).FirstOrDefaultAsync(m => m.Id == id);
            if (product == null) return NotFound();

            return View(product);
        }

        public async Task<IActionResult> LowStockReport()
        {
            
            var lowStockProducts = await _context.Products
                .FromSqlRaw("EXEC sp_GetLowStockProducts @Threshold = 5")
                .ToListAsync();

            return View(lowStockProducts);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Employee")]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            var product = await _context.Products!.FindAsync(id);
            if (product != null)
            {
                if (!string.IsNullOrEmpty(product.Image))
                {
                    var imagePath = Path.Combine(_HostEnvironment.WebRootPath, "CreatedProductsImages", product.Image);
                    if (System.IO.File.Exists(imagePath)) System.IO.File.Delete(imagePath);
                }
                _context.Products.Remove(product);
            }
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ProductExists(Guid id)
        {
            return (_context.Products?.Any(e => e.Id == id)).GetValueOrDefault();
        }

        public async Task<IActionResult> AllProducts(string? filterValue = null)
        {
            var query = _context.Products!.AsQueryable();

            if (!string.IsNullOrEmpty(filterValue))
            {
                if (filterValue == "Price") query = query.OrderByDescending(e => e.Price);
                else if (filterValue == "Rating") query = query.OrderByDescending(e => e.Rating);
            }

            return View(await query.ToListAsync());
        }
    }
}