using Application.UnitOfWorks;
using Microsoft.AspNetCore.Mvc;

namespace UIStoreAppMvc.Components
{
    public class FeaturedCategoriesViewComponent : ViewComponent
    {
        private readonly IServiceUnit _service;

        public FeaturedCategoriesViewComponent(IServiceUnit service)
        {
            _service = service;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            // Öne çıkan kategori isimleri
            var featuredCategoryNames = new List<string>
            {
                "Akıllı Aydınlatma",
                "Güvenlik & Kamera",
                "Akıllı Priz & Enerji",
                "Termostat & Isıtma"
            };

            // Tüm kategorileri getir
            var allCategories = await _service.CategoryService.GetAllAsync();

            // Öne çıkan kategorileri bul ve sıralı şekilde döndür
            var featuredCategories = featuredCategoryNames
                .Select(name => allCategories.FirstOrDefault(c => c.Name == name))
                .Where(c => c != null)
                .ToList();

            return View(featuredCategories);
        }
    }
}
