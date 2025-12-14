using Application.DTOs.CartItemDTOs;
using Application.DTOs.OrderDTOs;
using Application.DTOs.AdressDTOs;
using Application.UnitOfWorks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using UIStoreAppMvc.Models;

namespace UIStoreAppMvc.Controllers
{
    [Authorize]
    public class OrderController : Controller
    {
        private readonly IServiceUnit _services;
        private readonly UserManager<Domain.Entities.Customer> _userManager;

        public OrderController(IServiceUnit services, UserManager<Domain.Entities.Customer> userManager)
        {
            _services = services;
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> Checkout()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToAction("Login", "Account", new { returnUrl = Url.Action("Index", "Cart") });

            var items = await _services.ShoppingCartService.GetCartItemDtoAsync(user.Id);
            var vm = new CheckoutViewModel();
            vm.Items = items;
            vm.SubTotal = items.Sum(x => x.UnitPrice * x.Quantity);

            // Corporate and Agency discounts
            var roles = await _userManager.GetRolesAsync(user);
            vm.IsCorporate = roles.Contains("CorporateCustomer");
            vm.IsAgency = roles.Contains("Agency");

            if (vm.IsCorporate)
            {
                vm.Discount = Math.Round(vm.SubTotal * 0.15m, 2);
                vm.Shipping = 0m; // Corporate customers always get free shipping
            }
            else if (vm.IsAgency)
            {
                vm.Discount = Math.Round(vm.SubTotal * 0.30m, 2);
                vm.Shipping = 0m; // Agency customers always get free shipping
            }
            else
            {
                // Normal customers: free shipping for orders over 750 TL
                vm.Discount = 0m;
                vm.Shipping = vm.SubTotal >= 750 ? 0m : 29.90m;
            }

            vm.Total = vm.SubTotal - vm.Discount + vm.Shipping;

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout(CheckoutViewModel model)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login", "Account");

            // Recalculate totals on server side from current cart to avoid trusting client values
            var cartItems = await _services.ShoppingCartService.GetCartItemDtoAsync(user.Id);
            if (!cartItems.Any())
            {
                TempData["Error"] = "Sepetiniz boş olduğu için sipariş oluşturulamadı.";
                return RedirectToAction("Index", "Cart");
            }

            var subTotal = cartItems.Sum(x => x.UnitPrice * x.Quantity);

            var roles = await _userManager.GetRolesAsync(user);
            var isCorporate = roles.Contains("CorporateCustomer");
            var isAgency = roles.Contains("Agency");
            var discount = 0m;
            if (isCorporate) discount = Math.Round(subTotal * 0.15m, 2);
            if (isAgency) discount = Math.Round(subTotal * 0.30m, 2);

            // Shipping calculation: Corporate and Agency always free, normal customers free over 750 TL
            var shipping = 0m;
            if (isCorporate || isAgency)
            {
                shipping = 0m; // Corporate and Agency always get free shipping
            }
            else
            {
                // Normal customers: free shipping for orders over 750 TL
                shipping = subTotal >= 750 ? 0m : 29.90m;
            }

            var total = subTotal - discount + shipping;

            // Sipariş özeti, hata olsa bile sahte onay ekranı göstermek için önceden hazırlanır
            var totalFormatted = total.ToString("C2");
            var orderNumber = "ORD" + DateTime.UtcNow.ToString("yyyyMMddHHmmss");

            try
            {
                // Kullanıcının ödeme ekranında girdiği adres bilgilerini kullan
                var addressDto = new CreateAddressDto
                {
                    Title = "Sipariş Adresi " + DateTime.UtcNow.ToString("yyyyMMddHHmmss"),
                    Country = string.IsNullOrWhiteSpace(model.Country) ? "Türkiye" : model.Country,
                    City = string.IsNullOrWhiteSpace(model.City) ? "Bilinmiyor" : model.City,
                    District = string.IsNullOrWhiteSpace(model.District) ? "Bilinmiyor" : model.District,
                    PostalCode = string.IsNullOrWhiteSpace(model.PostalCode) ? "00000" : model.PostalCode,
                    Line = string.IsNullOrWhiteSpace(model.AddressLine) ? "Adres belirtilmedi" : model.AddressLine,
                    UserId = user.Id
                };

                await _services.AddressService.AddAsync(addressDto);
                var addressList = (await _services.AddressService.GetAllByCustomerIdAsync(user.Id)).ToList();
                var selectedAddress = addressList.OrderByDescending(a => a.Id).First();

                // Build CreateOrderDto from cart items and selected address
                var createDto = new CreateOrderDto
                {
                    UserId = user.Id,
                    AddressId = selectedAddress.Id
                };

                // map items
                foreach (var ci in cartItems)
                {
                    createDto.Items.Add(new CreateOrderItemDto
                    {
                        ProductId = ci.ProductId,
                        Quantity = ci.Quantity,
                        Price = ci.UnitPrice
                    });
                }

                // Persist order using application service
                var orderId = await _services.OrderService.CreateOrderAsync(createDto);
                // Mark order as Paid after successful payment simulation
                await _services.OrderService.UpdateStatusAsync(orderId, (int)Domain.Enums.OrderStatus.Paid);

                // Clear user's shopping cart
                try
                {
                    await _services.ShoppingCartService.ClearCartAsync(user.Id);
                }
                catch
                {
                    // ignore
                }

            }
            catch (Exception ex)
            {
                TempData["Error"] = "Siparişiniz oluşturulurken bir hata oluştu: " + ex.Message;
                return RedirectToAction(nameof(Checkout));
            }

            // Kullanıcıya sahte de olsa onay ekranı göster
            TempData["OrderTotal"] = totalFormatted;
            TempData["OrderNumber"] = orderNumber;
            TempData["IsCorporate"] = isCorporate.ToString();
            TempData["IsAgency"] = isAgency.ToString();
            TempData["Success"] = "Siparişiniz başarıyla oluşturuldu.";

            return RedirectToAction("Success");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddAddress(string Title, string Country, string City, string District, string PostalCode, string Line)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login", "Account");

            try
            {
                var dto = new CreateAddressDto
                {
                    Title = Title,
                    Country = Country,
                    City = City,
                    District = District,
                    PostalCode = PostalCode,
                    Line = Line,
                    UserId = user.Id
                };

                await _services.AddressService.AddAsync(dto);
                TempData["Success"] = "Adres ba�ar�yla eklendi.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Adres eklenirken hata: " + ex.Message;
            }

            return RedirectToAction("Checkout");
        }

        [HttpGet]
        public IActionResult Success()
        {
            // Read TempData values
            var total = TempData["OrderTotal"] as string ?? "-";
            var orderNumber = TempData["OrderNumber"] as string ?? "-";
            var isCorporate = false;
            var isAgency = false;
            if (TempData["IsCorporate"] is string s && bool.TryParse(s, out var parsedC)) isCorporate = parsedC;
            if (TempData["IsAgency"] is string a && bool.TryParse(a, out var parsedA)) isAgency = parsedA;

            var vm = new OrderSuccessViewModel
            {
                OrderNumber = orderNumber,
                Total = total,
                IsCorporate = isCorporate
            };

            // Pass agency flag via ViewData for view
            ViewData["IsAgency"] = isAgency;

            return View(vm);
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> MyOrderDetails(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login", "Account");

            try
            {
                var order = await _services.OrderService.GetByIdAsync(id);
                
                // Kullanıcının kendi siparişini görüntülediğinden emin ol
                if (order == null || order.CustomerId != user.Id)
                {
                    TempData["Error"] = "Bu siparişi görüntüleme yetkiniz yok.";
                    return RedirectToAction("Orders", "Account");
                }

                return View(order);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Sipariş yüklenirken bir hata oluştu: " + ex.Message;
                return RedirectToAction("Orders", "Account");
            }
        }
    }
}