using Application.DTOs.ProductDTOs;
using Application.UnitOfWorks;
using Microsoft.AspNetCore.Mvc;
using UIStoreAppMvc.Models;

namespace UIStoreAppMvc.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ProductController : Controller
    {
        private readonly IServiceUnit _services;
        private readonly IWebHostEnvironment _env;

        public ProductController(IServiceUnit services, IWebHostEnvironment env)
        {
            _services = services;
            _env = env;
        }

        // GET: /Admin/Product/Index
        public async Task<IActionResult> Index()
        {
            try
            {
                var products = await _services.ProductService.GetAllAsync();
                return View(products);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Ürünler yüklenemedi: " + ex.Message;
                return View(new List<ProductDto>());
            }
        }

        // GET: /Admin/Product/Trash
        public async Task<IActionResult> Trash()
        {
            try
            {
                var products = await _services.ProductService.GetAllDeletedAsync();
                return View(products);
            }
            catch (Exception ex)
            {
                // Silinmiş ürün yoksa veya başka hata varsa boş liste göster
                TempData["ErrorMessage"] = "Silinmiş ürünler yüklenemedi: " + ex.Message;
                return View(new List<ProductDto>());
            }
        }

        // GET: /Admin/Product/Create
        public async Task<IActionResult> Create()
        {
            ViewBag.Categories = await _services.CategoryService.GetAllAsync();
            return View(new CreateProductDto { Discount = 0, Stock = 0, Price = 0 });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateProductDto model)
        {
            ViewBag.Categories = await _services.CategoryService.GetAllAsync();
            if (!ModelState.IsValid)
                return View(model);

            try
            {
                // Save uploaded image to wwwroot/images/products using original filename
                if (model.ImageFile != null && model.ImageFile.Length > 0)
                {
                    var uploads = Path.Combine(_env.WebRootPath ?? "wwwroot", "images", "products");
                    if (!Directory.Exists(uploads)) Directory.CreateDirectory(uploads);
                    var filePath = Path.Combine(uploads, Path.GetFileName(model.ImageFile.FileName));
                    using var stream = System.IO.File.Create(filePath);
                    await model.ImageFile.CopyToAsync(stream);
                }

                await _services.ProductService.AddAsync(model);
                TempData["SuccessMessage"] = "Ürün başarıyla eklendi.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Ürün eklenemedi: " + ex.Message;
                return View(model);
            }
        }

        // GET: /Admin/Product/Update/5
        public async Task<IActionResult> Update(int id)
        {
            try
            {
                var dto = await _services.ProductService.GetUpdateDtoByIdAsync(id);
                if (dto == null)
                {
                    TempData["ErrorMessage"] = "Ürün bulunamadı.";
                    return RedirectToAction(nameof(Index));
                }

                ViewBag.Categories = await _services.CategoryService.GetAllAsync();
                return View(dto);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Ürün yüklenirken hata: " + ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(UpdateProductDto model)
        {
            ViewBag.Categories = await _services.CategoryService.GetAllAsync();
            if (!ModelState.IsValid)
                return View(model);

            try
            {
                if (model.NewImageFile != null && model.NewImageFile.Length > 0)
                {
                    var uploads = Path.Combine(_env.WebRootPath ?? "wwwroot", "images", "products");
                    if (!Directory.Exists(uploads)) Directory.CreateDirectory(uploads);
                    var filePath = Path.Combine(uploads, Path.GetFileName(model.NewImageFile.FileName));
                    using var stream = System.IO.File.Create(filePath);
                    await model.NewImageFile.CopyToAsync(stream);
                }

                await _services.ProductService.UpdateAsync(model);
                TempData["SuccessMessage"] = "Ürün başarıyla güncellendi.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Ürün güncellenemedi: " + ex.Message;
                return View(model);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _services.ProductService.SoftDeleteAsync(id);
                TempData["SuccessMessage"] = "Ürün başarıyla çöp kutusuna taşındı.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Ürün silinirken hata oluştu: " + ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }

        // POST: /Admin/Product/Restore/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Restore(int id)
        {
            try
            {
                await _services.ProductService.RestoreAsync(id);
                TempData["SuccessMessage"] = "Ürün başarıyla geri alındı.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Ürün geri alınırken hata oluştu: " + ex.Message;
            }

            return RedirectToAction(nameof(Trash));
        }

        // POST: /Admin/Product/HardDelete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> HardDelete(int id)
        {
            try
            {
                await _services.ProductService.DeleteAsync(id);
                TempData["SuccessMessage"] = "Ürün kalıcı olarak silindi.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Ürün kalıcı olarak silinirken hata oluştu: " + ex.Message;
            }

            return RedirectToAction(nameof(Trash));
        }
    }
}
