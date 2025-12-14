using Application.UnitOfWorks;
using Domain.RequestParameters;
using Microsoft.AspNetCore.Mvc;
using UIStoreAppMvc.Models;

namespace UIStoreAppMvc.Controllers
{
    public class ProductController : Controller
    {
        private readonly IServiceUnit _services;

        public ProductController(IServiceUnit services)
        {
            _services = services;
        }

        public async Task<IActionResult> Index(ProductRequestParameters p)
        {
            var products = await _services.ProductService.GetAllWithParametersAsync(p);

            switch (p.SortOrder)
            {
                case "price_asc":
                    products = products.OrderBy(x => x.Price);
                    break;
                case "price_desc":
                    products = products.OrderByDescending(x => x.Price);
                    break;
                case "name_asc": 
                    products = products.OrderBy(x => x.Price);
                    break;
                case "name_desc":
                    products = products.OrderByDescending(x => x.Price);
                    break;
                default:
                    break;
            }

            var productCount = await _services.ProductService.GetProductCount(p.CategoryId);

            // Kategorileri ViewBag'e ekle (sekmeler için)
            var categories = await _services.CategoryService.GetAllAsync();
            ViewBag.Categories = categories;

            // Kategori bilgisini ViewBag'e ekle
            if (p.CategoryId.HasValue)
            {
                var category = await _services.CategoryService.GetByIdAsync(p.CategoryId.Value);
                if (category != null)
                {
                    ViewBag.CategoryName = category.Name;
                    ViewBag.SelectedCategoryId = p.CategoryId.Value;
                    ViewData["Title"] = $"{category.Name} - Ürünler";
                }
            }
            else
            {
                ViewBag.SelectedCategoryId = null;
                ViewData["Title"] = "Tüm Ürünler";
            }

            var pagination = new PaginationInfo()
            {
                CurrentPage = p.PageNumber,
                PageSize = p.PageSize,
                Controller = "Product",
                TotalItems = productCount
            };

            return View(new ProductListViewModel() { Products= products, Pagination=pagination });

        }

        // Added alias action so links using /Product/List work
        [HttpGet]
        public async Task<IActionResult> List(ProductRequestParameters p)
        {
            var products = await _services.ProductService.GetAllWithParametersAsync(p);

            switch (p.SortOrder)
            {
                case "price_asc":
                    products = products.OrderBy(x => x.Price);
                    break;
                case "price_desc":
                    products = products.OrderByDescending(x => x.Price);
                    break;
                case "name_asc": 
                    products = products.OrderBy(x => x.Price);
                    break;
                case "name_desc":
                    products = products.OrderByDescending(x => x.Price);
                    break;
                default:
                    break;
            }

            var productCount = await _services.ProductService.GetProductCount(p.CategoryId);

            // Kategorileri ViewBag'e ekle (sekmeler için)
            var categories = await _services.CategoryService.GetAllAsync();
            ViewBag.Categories = categories;

            // Kategori bilgisini ViewBag'e ekle
            if (p.CategoryId.HasValue)
            {
                var category = await _services.CategoryService.GetByIdAsync(p.CategoryId.Value);
                if (category != null)
                {
                    ViewBag.CategoryName = category.Name;
                    ViewBag.SelectedCategoryId = p.CategoryId.Value;
                    ViewData["Title"] = $"{category.Name} - Ürünler";
                }
            }
            else
            {
                ViewBag.SelectedCategoryId = null;
                ViewData["Title"] = "Tüm Ürünler";
            }

            var pagination = new PaginationInfo()
            {
                CurrentPage = p.PageNumber,
                PageSize = p.PageSize,
                Controller = "Product",
                TotalItems = productCount
            };

            return View("Index", new ProductListViewModel() { Products = products, Pagination = pagination });
        }
    }
}
