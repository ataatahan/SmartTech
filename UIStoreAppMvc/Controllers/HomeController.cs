using Application.UnitOfWorks;
using Application.DTOs.CartItemDTOs;
using Microsoft.AspNetCore.Mvc;
using UIStoreAppMvc.Models;
using Microsoft.AspNetCore.Identity;
using Domain.Entities;

namespace UIStoreAppMvc.Controllers
{
    public class HomeController : Controller
    {
        private readonly IServiceUnit _services;
        private readonly UserManager<Customer> _userManager;

        public HomeController(IServiceUnit services, UserManager<Customer> userManager)
        {
            _services = services;
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            // Pending agency application banner for logged-in users
            if (User?.Identity?.IsAuthenticated == true)
            {
                var user = await _userManager.GetUserAsync(User);
                if (user != null)
                {
                    var myApp = await _services.AgencyApplicationService.GetMyApplicationAsync(user.Id);
                    ViewBag.MyAgencyApplication = myApp; // null or dto
                }
            }

            var featured = await _services.ProductService.GetFeaturedProductsAsync(8);
            return View(featured);
        }

        [HttpGet]
        public IActionResult Campaigns()
        {
            ViewData["Title"] = "Akıllı Ev Kampanyaları";
            return View();
        }

        [HttpGet]
        public IActionResult About()
        {
            ViewData["Title"] = "Hakkımızda";
            return View();
        }

        [HttpGet]
        public IActionResult Contact()
        {
            ViewData["Title"] = "İletişim";
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Contact(string name, string email, string subject, string message)
        {
            try
            {
                var dto = new Application.DTOs.ContactMessageDTOs.CreateContactMessageDto
                {
                    Name = name,
                    Email = email,
                    Subject = subject,
                    Message = message
                };

                await _services.ContactMessageService.AddAsync(dto);
                TempData["Success"] = "Mesajınız başarıyla gönderildi. En kısa sürede size dönüş yapacağız.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Mesaj gönderilirken bir hata oluştu: " + ex.Message;
            }
            
            return RedirectToAction("Contact");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddPackage(string packageName, string returnUrl = null)
        {
            try
            {
                // Paket ürün listeleri
                var packageProducts = new Dictionary<string, List<string>>
                {
                    ["Enerji Tasarrufu Paketi"] = new List<string>
                    {
                        "Wi-Fi Akıllı Priz (Tekli)",
                        "Akıllı Oda Termostatı",
                        "Wi-Fi Akıllı LED Ampul (Renkli)"
                    },
                    ["Güvenlik Seti"] = new List<string>
                    {
                        "1080p Akıllı Güvenlik Kamerası (Wi-Fi)",
                        "Kapı/Pencere Akıllı Sensör Seti",
                        "Hareket Algılayan Akıllı Sensör"
                    },
                    ["Tam Ev Paketi"] = new List<string>
                    {
                        "Wi-Fi Akıllı LED Ampul (Renkli)",
                        "1080p Akıllı Güvenlik Kamerası (Wi-Fi)",
                        "Wi-Fi Akıllı Priz (Tekli)",
                        "Akıllı Oda Termostatı",
                        "Kapı/Pencere Akıllı Sensör Seti"
                    },
                    ["Başlangıç Paketi"] = new List<string>
                    {
                        "Wi-Fi Akıllı LED Ampul (Renkli)",
                        "Wi-Fi Akıllı Priz (Tekli)"
                    },
                    ["Premium Paket"] = new List<string>
                    {
                        "Wi-Fi Akıllı LED Ampul (Renkli)",
                        "1080p Akıllı Güvenlik Kamerası (Wi-Fi)",
                        "Wi-Fi Akıllı Priz (Tekli)",
                        "Akıllı Oda Termostatı"
                    },
                    ["Sensör Seti"] = new List<string>
                    {
                        "Kapı/Pencere Akıllı Sensör Seti",
                        "Hareket Algılayan Akıllı Sensör",
                        "Akıllı Su Kaçağı Sensörü",
                        "Akıllı Duman ve Gaz Sensörü",
                        "Akıllı Ortam Sıcaklık & Nem Sensörü",
                        "Kablosuz Titreşim ve Açıklık Sensörü"
                    }
                };

                if (!packageProducts.ContainsKey(packageName))
                {
                    TempData["Error"] = "Geçersiz paket seçimi.";
                    return Redirect(returnUrl ?? Url.Action("Campaigns"));
                }

                var productNames = packageProducts[packageName];
                var addedCount = 0;

                // Tüm ürünleri bir kez al
                var allProducts = (await _services.ProductService.GetAllAsync()).ToList();

                foreach (var productName in productNames)
                {
                    // Ürün adını normalize et (parantez içindeki kısımları kaldır)
                    var normalizedSearchName = productName.Split('(')[0].Trim().ToLower();
                    
                    // En iyi eşleşmeyi bul
                    var product = allProducts.FirstOrDefault(p => 
                        p.Name.ToLower().Contains(normalizedSearchName) || 
                        normalizedSearchName.Contains(p.Name.Split('(')[0].Trim().ToLower()) ||
                        p.Name.ToLower() == normalizedSearchName);
                    
                    if (product == null)
                    {
                        // Daha esnek arama - kelime bazında
                        var searchWords = normalizedSearchName.Split(' ');
                        product = allProducts.FirstOrDefault(p => 
                            searchWords.All(word => p.Name.ToLower().Contains(word)));
                    }
                    
                    if (product != null)
                    {
                        if (User.Identity.IsAuthenticated)
                        {
                            var user = await _userManager.GetUserAsync(User);
                            if (user != null)
                            {
                                await _services.ShoppingCartService.AddItemAsync(user.Id, product.Id, 1);
                                addedCount++;
                            }
                        }
                        else
                        {
                            // Session cart'a ekle
                            var cartItem = new CartItemDto
                            {
                                ProductId = product.Id,
                                Name = product.Name,
                                ImageUrl = product.ImageUrl ?? "Default.png",
                                UnitPrice = product.Price,
                                Quantity = 1
                            };
                            _services.SessionCartService.AddToCart(cartItem);
                            addedCount++;
                        }
                    }
                }

                if (addedCount > 0)
                {
                    TempData["Success"] = $"{packageName} sepete eklendi. ({addedCount} ürün)";
                }
                else
                {
                    TempData["Error"] = "Paket ürünleri bulunamadı. Lütfen daha sonra tekrar deneyin.";
                }

                return Redirect(returnUrl ?? Url.Action("Campaigns"));
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Paket sepete eklenirken bir hata oluştu: " + ex.Message;
                return Redirect(returnUrl ?? Url.Action("Campaigns"));
            }
        }
    }
}
