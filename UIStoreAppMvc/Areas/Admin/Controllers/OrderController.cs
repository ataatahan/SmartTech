using Application.DTOs.OrderDTOs;
using Application.UnitOfWorks;
using Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace UIStoreAppMvc.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class OrderController : Controller
    {
        private readonly IServiceUnit _services;

        public OrderController(IServiceUnit services)
        {
            _services = services;
        }

        // GET: /Admin/Order/Index
        public async Task<IActionResult> Index()
        {
            try
            {
                var orders = await _services.OrderService.GetAllAsync();
                return View(orders);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Siparişler yüklenemedi: " + ex.Message;
                return View(Enumerable.Empty<OrderDto>());
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int id, int status)
        {
            try
            {
                await _services.OrderService.UpdateStatusAsync(id, status);
                TempData["SuccessMessage"] = "Sipari� durumu g�ncellendi.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Durum g�ncelleme ba�ar�s�z: " + ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            try
            {
                await _services.OrderService.CancelOrderAsync(id);
                TempData["SuccessMessage"] = "Sipariş iptal edildi.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Sipariş iptal edilirken hata: " + ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _services.OrderService.DeleteAsync(id);
                TempData["SuccessMessage"] = "Sipariş kalıcı olarak kaldırıldı.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Sipariş silinirken hata: " + ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }

        // Optional: details
        public async Task<IActionResult> Details(int id)
        {
            try
            {
                var order = await _services.OrderService.GetByIdAsync(id);
                if (order == null)
                {
                    TempData["ErrorMessage"] = "Sipari� bulunamad�.";
                    return RedirectToAction(nameof(Index));
                }

                return View(order);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Sipari� y�klenirken hata: " + ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }
    }
}
