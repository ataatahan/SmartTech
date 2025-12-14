using Application.DTOs.OrderDTOs;
using Application.UnitOfWorks;
using Microsoft.AspNetCore.Mvc;

namespace UIStoreAppMvc.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class DashboardController : Controller
    {
        private readonly IServiceUnit _services;

        public DashboardController(IServiceUnit services)
        {
            _services = services;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var allOrders = await _services.OrderService.GetAllAsync();
                var allUsers = await _services.CustomerService.GetAllUsersAsync();
                var totalProducts = await _services.ProductService.GetProductCount(null);

                ViewBag.TotalOrders = allOrders.Count();
                ViewBag.TotalCustomers = allUsers?.Count ?? 0;
                ViewBag.TotalProducts = totalProducts;

                var today = DateTime.Today;
                var todaysOrders = allOrders.Where(o => o.OrderDate.Date == today).ToList();
                ViewBag.TodayOrders = todaysOrders.Count;
                ViewBag.TodayRevenue = todaysOrders.Sum(o => o.TotalPrice);

                var recentOrders = allOrders
                    .OrderByDescending(o => o.OrderDate)
                    .Take(5)
                    .ToList();

                // Grafik verileri
                // Son 6 ayın satış verileri
                var monthlySales = new List<decimal>();
                var monthlyLabels = new List<string>();
                for (int i = 5; i >= 0; i--)
                {
                    var monthDate = DateTime.Today.AddMonths(-i);
                    var monthOrders = allOrders.Where(o => o.OrderDate.Year == monthDate.Year && o.OrderDate.Month == monthDate.Month).ToList();
                    monthlySales.Add(monthOrders.Sum(o => o.TotalPrice));
                    monthlyLabels.Add(monthDate.ToString("MMM yyyy", new System.Globalization.CultureInfo("tr-TR")));
                }
                ViewBag.MonthlySales = monthlySales;
                ViewBag.MonthlyLabels = monthlyLabels;

                // Sipariş durumları
                var statusCounts = allOrders
                    .GroupBy(o => o.Status)
                    .Select(g => new { Status = g.Key, Count = g.Count() })
                    .ToList();
                ViewBag.StatusCounts = statusCounts;

                // Son 7 günün sipariş sayıları
                var dailyOrders = new List<int>();
                var dailyLabels = new List<string>();
                for (int i = 6; i >= 0; i--)
                {
                    var day = DateTime.Today.AddDays(-i);
                    var dayOrders = allOrders.Where(o => o.OrderDate.Date == day.Date).Count();
                    dailyOrders.Add(dayOrders);
                    dailyLabels.Add(day.ToString("dd MMM", new System.Globalization.CultureInfo("tr-TR")));
                }
                ViewBag.DailyOrders = dailyOrders;
                ViewBag.DailyLabels = dailyLabels;

                // Kategori bazında ürün sayıları
                var categories = await _services.CategoryService.GetAllAsync();
                var categoryProductCounts = new List<object>();
                var categoryNames = new List<string>();
                foreach (var category in categories)
                {
                    var count = await _services.ProductService.GetProductCount(category.Id);
                    categoryProductCounts.Add(count);
                    categoryNames.Add(category.Name);
                }
                ViewBag.CategoryProductCounts = categoryProductCounts;
                ViewBag.CategoryNames = categoryNames;

                return View(recentOrders);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Dashboard verileri yüklenemedi: " + ex.Message;
                return View(Enumerable.Empty<OrderDto>());
            }
        }
    }
}
