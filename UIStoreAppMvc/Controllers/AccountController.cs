using Application.UnitOfWorks;
using Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.IO;
using UIStoreAppMvc.Models;

namespace UIStoreAppMvc.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<Customer> _userManager;
        private readonly RoleManager<IdentityRole<int>> _roleManager;
        private readonly SignInManager<Customer> _signInManager;
        private readonly IServiceUnit _services;
        private readonly IWebHostEnvironment _env;

        public AccountController(UserManager<Customer> userManager, RoleManager<IdentityRole<int>> roleManager, SignInManager<Customer> signInManager, IServiceUnit services, IWebHostEnvironment env)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _signInManager = signInManager;
            _services = services;
            _env = env;
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> Profile()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login");

            var roles = await _userManager.GetRolesAsync(user);

            var model = new ProfileViewModel
            {
                FullName = user.FullName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                UserName = user.UserName,
                AvatarUrl = GetAvatarUrl(user),
                Roles = roles.ToList(),
                CreatedDate = user.CreatedDate
            };

            return View(model);
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Profile(ProfileViewModel model)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login");

            if (!ModelState.IsValid)
            {
                model.AvatarUrl = GetAvatarUrl(user);
                model.Roles = (await _userManager.GetRolesAsync(user)).ToList();
                model.UserName = user.UserName;
                model.CreatedDate = user.CreatedDate;
                return View(model);
            }
            try
            {
                // Temel kullanıcı bilgilerini güncelle
                var dto = new Application.DTOs.UserDTOs.UpdateUserDto
                {
                    Id = user.Id,
                    FullName = model.FullName,
                    Email = model.Email,
                    UserName = user.UserName,
                    PhoneNumber = model.PhoneNumber,
                    Role = string.Empty // rolü burada değiştirmiyoruz
                };

                await _services.CustomerService.UpdateAsync(dto);

                TempData["Success"] = "Profiliniz güncellendi.";

                // PRG (Post-Redirect-Get) deseni: yenilemede form tekrar gönderilmesin
                return RedirectToAction(nameof(Profile));
            }
            catch (Application.Exceptions.NotFoundException ex)
            {
                TempData["Error"] = ex.Message;
                ModelState.AddModelError("", ex.Message);
            }
            catch (Application.Exceptions.ApplicationException ex)
            {
                TempData["Error"] = ex.Message;
                ModelState.AddModelError("", ex.Message);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Profil güncellenirken bir hata oluştu: " + ex.Message;
                ModelState.AddModelError("", "Profil güncellenirken bir hata oluştu.");
            }

            // Hata durumunda, sayfayı güncel verilerle tekrar göster
            user = await _userManager.GetUserAsync(User);
            if (user != null)
            {
                model.AvatarUrl = GetAvatarUrl(user);
                model.Roles = (await _userManager.GetRolesAsync(user)).ToList();
                model.UserName = user.UserName;
                model.CreatedDate = user.CreatedDate;
                // Model'deki değerler boşsa, kullanıcıdan gelen değerleri kullan
                if (string.IsNullOrEmpty(model.FullName))
                    model.FullName = user.FullName;
                if (string.IsNullOrEmpty(model.Email))
                    model.Email = user.Email;
                if (string.IsNullOrEmpty(model.PhoneNumber))
                    model.PhoneNumber = user.PhoneNumber;
            }

            return View(model);
        }

        private string GetAvatarUrl(Customer user)
        {
            var root = Path.Combine(_env.WebRootPath ?? "wwwroot", "images", "avatars");
            if (!Directory.Exists(root)) Directory.CreateDirectory(root);

            var pattern = $"user-{user.Id}.*";
            var file = Directory.GetFiles(root, pattern).FirstOrDefault();
            if (file == null)
            {
                var name = string.IsNullOrWhiteSpace(user.FullName) ? user.UserName : user.FullName;
                name ??= "Kullanıcı";

                var encoded = System.Uri.EscapeDataString(name);
                return $"https://ui-avatars.com/api/?background=111827&color=ffffff&name={encoded}";
            }

            var fileName = Path.GetFileName(file);
            var version = System.IO.File.GetLastWriteTimeUtc(file).Ticks;
            return $"/images/avatars/{fileName}?v={version}";
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = new Customer(model.FullName, model.Email);

            var result = await _userManager.CreateAsync(user, model.Password);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
                return View(model);
            }

            await _userManager.AddToRoleAsync(user, "Customer");

            // Sign in the user
            await _signInManager.SignInAsync(user, isPersistent: false);

            // Merge session cart into persistent cart after registration
            try
            {
                var sessionItems = _services.SessionCartService.GetCart();
                if (sessionItems != null && sessionItems.Count > 0)
                {
                    // Ensure user has a cart in DB
                    await _services.ShoppingCartService.GetOrCreateCartAsync(user.Id);

                    foreach (var item in sessionItems)
                    {
                        await _services.ShoppingCartService.AddItemAsync(user.Id, item.ProductId, item.Quantity);
                    }

                    // Clear session cart once merged
                    _services.SessionCartService.ClearCart();
                }
            }
            catch
            {
                // Do not block registration on cart merge failure
            }

            return RedirectToAction("Welcome", "Account");
        }

        [HttpGet]
        public IActionResult Login() => View();

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
        {
            if (!ModelState.IsValid)
                return View();

            // Find by email, then use UserName for sign-in
            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null)
            {
                ModelState.AddModelError("", "Geçersiz giriş bilgileri");
                return View(model);
            }

            var result = await _signInManager.PasswordSignInAsync(user.UserName, model.Password, model.RememberMe, false);

            if (result.Succeeded)
            {
                var roles = await _userManager.GetRolesAsync(user);

                // Merge session cart into persistent cart after successful login
                var sessionItems = _services.SessionCartService.GetCart();
                if (sessionItems != null && sessionItems.Count > 0)
                {
                    // Ensure user has a cart
                    await _services.ShoppingCartService.GetOrCreateCartAsync(user.Id);

                    foreach (var item in sessionItems)
                    {
                        await _services.ShoppingCartService.AddItemAsync(user.Id, item.ProductId, item.Quantity);
                    }

                    // Clear session cart once merged
                    _services.SessionCartService.ClearCart();
                }

                if (roles.Contains("Customer") && !roles.Contains("CorporateCustomer") && !roles.Contains("Agency"))
                    return RedirectToAction("Welcome", "Account");

                if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                    return Redirect(returnUrl);

                return RedirectToAction("Index", "Home");
            }

            ModelState.AddModelError("", "Geçersiz giriş bilgileri");
            return View(model);
        }

        [HttpGet]
        public IActionResult AdminLogin()
        {
            // Eğer zaten admin olarak giriş yapılmışsa, dashboard'a yönlendir
            if (User.Identity.IsAuthenticated && User.IsInRole("Admin"))
            {
                return RedirectToAction("Index", "Dashboard", new { area = "Admin" });
            }
            return View("~/Areas/Admin/Views/Account/AdminLogin.cshtml");
        }

        [HttpPost]
        public async Task<IActionResult> AdminLogin(AdminLoginViewModel model, string? returnUrl = null)
        {
            if (!ModelState.IsValid)
                return View("~/Areas/Admin/Views/Account/AdminLogin.cshtml", model);

            // Find by email, then use UserName for sign-in
            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null)
            {
                TempData["Error"] = "Geçersiz giriş bilgileri";
                return View("~/Areas/Admin/Views/Account/AdminLogin.cshtml", model);
            }

            // Kullanıcının Admin rolüne sahip olup olmadığını kontrol et
            var roles = await _userManager.GetRolesAsync(user);
            if (!roles.Contains("Admin"))
            {
                TempData["Error"] = "Bu sayfaya erişim yetkiniz bulunmamaktadır. Sadece admin kullanıcıları giriş yapabilir.";
                return View("~/Areas/Admin/Views/Account/AdminLogin.cshtml", model);
            }

            var result = await _signInManager.PasswordSignInAsync(user.UserName, model.Password, model.RememberMe, false);

            if (result.Succeeded)
            {
                // Admin girişinde sepet birleştirme yapmıyoruz
                if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                    return Redirect(returnUrl);

                // Admin dashboard'a yönlendir
                return RedirectToAction("Index", "Dashboard", new { area = "Admin" });
            }

            TempData["Error"] = "Geçersiz giriş bilgileri";
            return View("~/Areas/Admin/Views/Account/AdminLogin.cshtml", model);
        }

        [HttpGet]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> Welcome()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user != null)
            {
                var myApp = await _services.AgencyApplicationService.GetMyApplicationAsync(user.Id);
                ViewBag.MyAgencyApplication = myApp;
            }
            return View();
        }

        [HttpGet]
        [Authorize(Roles = "Customer")]
        public IActionResult ApplyCorporate()
        {
            var model = new CorporatePaymentViewModel { Amount = 100m };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> ApplyCorporate(CorporatePaymentViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.Amount = 100m;
                return View(model);
            }

            var digitsOnly = new string(model.CardNumber.Where(char.IsDigit).ToArray());
            if (digitsOnly.Length < 16 || digitsOnly.Length > 19)
            {
                ModelState.AddModelError("CardNumber", "Geçerli bir kart numarası giriniz.");
                model.Amount = 100m;
                return View(model);
            }

            if (string.IsNullOrWhiteSpace(model.CardHolderName) || model.CardHolderName.Length < 3)
            {
                ModelState.AddModelError("CardHolderName", "Kart sahibinin adı geçersiz.");
                model.Amount = 100m;
                return View(model);
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login");
            }

            if (!await _roleManager.RoleExistsAsync("CorporateCustomer"))
            {
                await _roleManager.CreateAsync(new IdentityRole<int>("CorporateCustomer"));
            }

            var addRoleResult = await _userManager.AddToRoleAsync(user, "CorporateCustomer");
            if (!addRoleResult.Succeeded)
            {
                foreach (var error in addRoleResult.Errors)
                    ModelState.AddModelError(string.Empty, error.Description);

                model.Amount = 100m;
                return View(model);
            }

            await _signInManager.RefreshSignInAsync(user);

            return RedirectToAction("CorporateSuccess", "Account");
        }

        [HttpGet]
        [Authorize(Roles = "Customer")]
        public IActionResult ApplyAgencyPayment()
        {
            var model = new CorporatePaymentViewModel { Amount = 100m };
            return View("ApplyCorporate", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> ApplyAgencyPayment(CorporatePaymentViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.Amount = 100m;
                return View("ApplyCorporate", model);
            }

            var digitsOnly = new string(model.CardNumber.Where(char.IsDigit).ToArray());
            if (digitsOnly.Length < 16 || digitsOnly.Length > 19)
            {
                ModelState.AddModelError("CardNumber", "Geçerli bir kart numarası giriniz.");
                model.Amount = 100m;
                return View("ApplyCorporate", model);
            }

            if (string.IsNullOrWhiteSpace(model.CardHolderName) || model.CardHolderName.Length < 3)
            {
                ModelState.AddModelError("CardHolderName", "Kart sahibinin adı geçersiz.");
                model.Amount = 100m;
                return View("ApplyCorporate", model);
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login");

            if (!await _roleManager.RoleExistsAsync("Agency"))
            {
                await _roleManager.CreateAsync(new IdentityRole<int>("Agency"));
            }

            var addRoleResult = await _userManager.AddToRoleAsync(user, "Agency");
            if (!addRoleResult.Succeeded)
            {
                foreach (var error in addRoleResult.Errors)
                    ModelState.AddModelError(string.Empty, error.Description);

                model.Amount = 100m;
                return View("ApplyCorporate", model);
            }

            await _signInManager.RefreshSignInAsync(user);

            return RedirectToAction("AgencySuccess", "Account");
        }

        [HttpGet]
        [Authorize(Roles = "CorporateCustomer")]
        public IActionResult CorporateSuccess()
        {
            return View();
        }

        [HttpGet]
        [Authorize(Roles = "Agency")]
        public IActionResult AgencySuccess()
        {
            return View();
        }

        // Ajans Başvurusu
        [HttpGet]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> ApplyAgency()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user != null)
            {
                var myApp = await _services.AgencyApplicationService.GetMyApplicationAsync(user.Id);
                if (myApp != null)
                {
                    TempData["Warning"] = "Mevcut bir ajans başvurunuz bulunmaktadır.";
                    return RedirectToAction("Welcome");
                }
            }
            return View(new AgencyApplicationViewModel());
        }

        [HttpPost]
        [Authorize(Roles = "Customer")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ApplyAgency(AgencyApplicationViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToAction("Login");

            var myApp = await _services.AgencyApplicationService.GetMyApplicationAsync(user.Id);
            if (myApp != null)
            {
                TempData["Warning"] = "Mevcut bir ajans başvurunuz bulunmaktadır.";
                return RedirectToAction("Index", "Home");
            }

            string uploadsRoot = Path.Combine(_env.WebRootPath ?? "wwwroot", "uploads", "agency");
            if (!Directory.Exists(uploadsRoot)) Directory.CreateDirectory(uploadsRoot);
            string fileName = $"{user.Id}_{DateTime.UtcNow:yyyyMMddHHmmss}_{Path.GetFileName(model.Document.FileName)}";
            string filePath = Path.Combine(uploadsRoot, fileName);
            using (var stream = System.IO.File.Create(filePath))
            {
                await model.Document.CopyToAsync(stream);
            }

            var app = new AgencyApplication
            {
                UserId = user.Id,
                CompanyName = model.CompanyName,
                TaxNumber = model.TaxNumber,
                Phone = model.ContactPhone,
                ContactPerson = user.FullName,
                TaxDocumentPath = fileName,
                SignatureCircularPath = string.Empty,
                TradeRegistryPath = null,
                IsApproved = false,
                AppliedDate = DateTime.Now
            };

            await _services.AgencyApplicationService.AddAsync(app);

            TempData["Success"] = "Başvurunuz alınmıştır. İnceleme tamamlandığında bilgilendirileceksiniz.";
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> Orders()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login");

            var orders = await _services.OrderService.GetAllByCustomerIdAsync(user.Id);
            return View(orders);
        }
    }
}
