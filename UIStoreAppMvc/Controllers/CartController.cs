using Application.DTOs.CartItemDTOs;
using Application.UnitOfWorks;
using Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace UIStoreAppMvc.Controllers
{
    public class CartController : Controller
    {
        private readonly IServiceUnit _services;
        private readonly UserManager<Customer> _userManager;

        public CartController(IServiceUnit services, UserManager<Customer> userManager)
        {
            _services = services;
            _userManager = userManager;
        }

        // Sepet sayfasý
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            IEnumerable<CartItemDto> cartItems;

            if (User.Identity.IsAuthenticated)
            {
                var user = await _userManager.GetUserAsync(User);
                cartItems = await _services.ShoppingCartService.GetCartItemDtoAsync(user.Id);
            }
            else
            {
                cartItems = _services.SessionCartService.GetCart();
            }

            return View(cartItems);
        }

        // Sepete ürün ekleme
        [HttpPost]
        public async Task<IActionResult> Add(int productId, int quantity = 1)
        {
            try
            {
                // Ürün bilgilerini al
                var product = await _services.ProductService.GetByIdAsync(productId);
                if (product == null)
                {
                    TempData["Error"] = "Ürün bulunamadý.";
                    return RedirectToAction("Index", "Product");
                }

                if (User.Identity.IsAuthenticated)
                {
                    // Giriþ yapmýþ kullanýcý - Database'e ekle
                    var user = await _userManager.GetUserAsync(User);
                    await _services.ShoppingCartService.AddItemAsync(user.Id, productId, quantity);
                }
                else
                {
                    // Giriþ yapmamýþ kullanýcý - Session'a ekle
                    var cartItem = new CartItemDto
                    {
                        ProductId = productId,
                        Name = product.Name,
                        ImageUrl = product.ImageUrl ?? "Default.png",
                        UnitPrice = product.Price,
                        Quantity = quantity
                    };
                    _services.SessionCartService.AddToCart(cartItem);
                }

                TempData["Success"] = $"{product.Name} sepete eklendi.";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Ürün sepete eklenirken bir hata oluþtu.";
                return RedirectToAction("Index", "Product");
            }
        }

        // Sepetten ürün çýkarma
        [HttpPost]
        public async Task<IActionResult> Remove(int productId)
        {
            try
            {
                if (User.Identity.IsAuthenticated)
                {
                    var user = await _userManager.GetUserAsync(User);
                    await _services.ShoppingCartService.RemoveItemAsync(user.Id, productId);
                }
                else
                {
                    _services.SessionCartService.RemoveFromCart(productId);
                }

                TempData["Success"] = "Ürün sepetten kaldýrýldý.";
            }
            catch (Exception)
            {
                TempData["Error"] = "Ürün silinirken bir hata oluþtu.";
            }

            return RedirectToAction("Index");
        }

        // Adet güncelleme
        [HttpPost]
        public async Task<IActionResult> UpdateQuantity(int productId, int quantity)
        {
            try
            {
                if (quantity <= 0)
                {
                    return await Remove(productId);
                }

                if (User.Identity.IsAuthenticated)
                {
                    var user = await _userManager.GetUserAsync(User);
                    await _services.ShoppingCartService.UpdateQuantityAsync(user.Id, productId, quantity);
                }
                else
                {
                    _services.SessionCartService.UpdateQuantity(productId, quantity);
                }

                TempData["Success"] = "Sepet güncellendi.";
            }
            catch (Exception)
            {
                TempData["Error"] = "Adet güncellenirken bir hata oluþtu.";
            }

            return RedirectToAction("Index");
        }

        // Sepeti temizle
        [HttpPost]
        public async Task<IActionResult> Clear()
        {
            try
            {
                if (User.Identity.IsAuthenticated)
                {
                    var user = await _userManager.GetUserAsync(User);
                    await _services.ShoppingCartService.ClearCartAsync(user.Id);
                }
                else
                {
                    _services.SessionCartService.ClearCart();
                }

                TempData["Success"] = "Sepet temizlendi.";
            }
            catch (Exception)
            {
                TempData["Error"] = "Sepet temizlenirken bir hata oluþtu.";
            }

            return RedirectToAction("Index");
        }

        // AJAX için sepet sayýsý
        [HttpGet]
        public async Task<IActionResult> GetCartCount()
        {
            int count = 0;

            if (User.Identity.IsAuthenticated)
            {
                var user = await _userManager.GetUserAsync(User);
                var items = await _services.ShoppingCartService.GetCartItemDtoAsync(user.Id);
                count = items.Sum(x => x.Quantity);
            }
            else
            {
                var items = _services.SessionCartService.GetCart();
                count = items.Sum(x => x.Quantity);
            }

            return Json(new { count });
        }
    }
}
