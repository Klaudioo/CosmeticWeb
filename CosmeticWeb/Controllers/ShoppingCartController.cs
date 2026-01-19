using CosmeticWeb.Data;
using CosmeticWeb.Helpers;
using CosmeticWeb.Models;
using CosmeticWeb.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace CosmeticWeb.Controllers
{
    public class ShoppingCartController : Controller
    {
        #region Injekto databazen ne kontroller

        private readonly ApplicationDbContext _context;

        public ShoppingCartController
        (
            ApplicationDbContext context
        )
        {
            _context = context;
        }

        #endregion

        #region Shfaq shopping cart me produkte 

        [Authorize]
        public IActionResult Index()
        {
            var cart = HttpContext.Session.GetJson<List<CartItemViewModel>>("ShoppingCart") ?? new List<CartItemViewModel>();

            var cartVM = new CartViewModel
            {
                CartItems = cart,
                GrandTotal = cart.Sum(x => x.Price * x.Quantity)
            };

            ViewData["grand_total"] = cartVM.GrandTotal;

            return View(cartVM);
        }

        #endregion

        #region Shton nje produkt ne shopping cart 

        [Authorize]
        public async Task<IActionResult> Add(Guid id, int quantity)
        {
            var product = await _context.Products!.Include(x => x.Category).FirstOrDefaultAsync(x => x.Id == id);
            var cart = HttpContext.Session.GetJson<List<CartItemViewModel>>("ShoppingCart") ?? new List<CartItemViewModel>();
            var cartItem = cart.FirstOrDefault(x => x.ProductId == id);

            
            int amountToAdd = quantity > 0 ? quantity : 1;

            if (cartItem == null)
            {
                cart.Add(new CartItemViewModel(product!, amountToAdd));
            }
            else
            {
                cartItem.Quantity += amountToAdd;
            }

            HttpContext.Session.SetJson("ShoppingCart", cart);
            return RedirectToAction("Index");
        }

        #endregion

        #region Heq 1 nga sasia e nje produkti nga shopping carta 

        [Authorize]
        public IActionResult Decrease(Guid id)
        {
            var cart = HttpContext.Session.GetJson<List<CartItemViewModel>>("ShoppingCart");

            var cartItem = cart!.Where(x => x.ProductId.Equals(id)).FirstOrDefault();

            if (cartItem!.Quantity > 1)
                --cartItem.Quantity;
            else
                cart!.RemoveAll(x => x.ProductId.Equals(id));

            if (cart!.Count == 0)
                HttpContext.Session.Remove("ShoppingCart");
            else
                HttpContext.Session.SetJson("ShoppingCart", cart!);

            return RedirectToAction("Index");
        }

        #endregion

        #region Heq te gjithe produktin nga shopping cart pavarsisht sasise

        [Authorize]
        public IActionResult Remove(Guid id)
        {
            var cart = HttpContext.Session.GetJson<List<CartItemViewModel>>("ShoppingCart");

            cart!.RemoveAll(x => x.ProductId.Equals(id));

            if (cart.Count == 0)
                HttpContext.Session.Remove("ShoppingCart");
            else
                HttpContext.Session.SetJson("ShoppingCart", cart);

            return RedirectToAction("Index");
        }

        #endregion

        #region I heq te gjithe produktet nga shopping carta   

        [Authorize]
        public IActionResult Clear()
        {
            HttpContext.Session.Remove("ShoppingCart");

            return RedirectToAction("Index");
        }

        #endregion

        #region Shfaq formen e check outit 

        [HttpGet]
        [Authorize]
        public IActionResult ProccedToCheckout()
        {
            var cart = HttpContext.Session.GetJson<List<CartItemViewModel>>("ShoppingCart");

            ViewData["grand_total"] = cart!.Sum(x => x.Price * x.Quantity);

            return View();
        }

        #endregion

        #region Ploteson tabelen order te dhenat nga forma e check out, dhe order items me produktet e bera order nga useri 

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ProccedToCheckout(ProceedCheckOutViewModel checkOut)
        {
            if (ModelState.IsValid)
            {
                var cart = HttpContext.Session.GetJson<List<CartItemViewModel>>("ShoppingCart");
                if (cart == null || cart.Count == 0) return RedirectToAction("Index");

                
                using var transaction = await _context.Database.BeginTransactionAsync();

                try
                {
                    
                    foreach (var item in cart)
                    {
                        var product = await _context.Products!.FindAsync(item.ProductId);
                        if (product == null || product.StockQuantity < item.Quantity)
                        {
                            ModelState.AddModelError("", $"Nuk ka stok të mjaftueshëm për: {product?.Name}");
                            return View(checkOut);
                        }
                    }

                    
                    var order = new Order()
                    {
                        Id = Guid.NewGuid(),
                        CustomerName = checkOut.Name,
                        CustomerPhone = checkOut.PhoneNumber,
                        CustomerEmail = checkOut.Email,
                        CustomerAddress = checkOut.Address,
                        CreatedDate = DateTime.Now,
                        Status = "Paid"
                    };

                    _context.Orders!.Add(order);
                  
                    foreach (var stCart in cart)
                    {
                        var product = await _context.Products!.FindAsync(stCart.ProductId);

                        
                        product!.StockQuantity -= stCart.Quantity;
                        _context.Update(product);

                        
                        OrderItem orderDetail = new OrderItem()
                        {
                            OrderId = order.Id,
                            ProductId = stCart.ProductId,
                            Quantity = stCart.Quantity,
                            Price = stCart.Price
                        };
                        _context.OrderItems!.Add(orderDetail);
                    }

                    
                    await _context.SaveChangesAsync();

                    
                    await transaction.CommitAsync();

                    HttpContext.Session.Remove("ShoppingCart");
                    return RedirectToAction("ThankYou");
                }
                catch (Exception ex)
                {
                   
                    await transaction.RollbackAsync();
                    ModelState.AddModelError("", "Ndodhi një gabim gjatë procesimit të porosisë. Ju lutem provoni përsëri.");
                }
            }
            return View(checkOut);
        }

        #endregion

        #region Shfaq pamjen e thank you pasi useri ka bere check out 

        [Authorize]
        public IActionResult ThankYou()
        {
            return View();
        }

        #endregion
    }
}