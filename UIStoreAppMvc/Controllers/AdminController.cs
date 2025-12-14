using Application.UnitOfWorks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace UIStoreAppMvc.Controllers
{
    [Authorize]
    public class AdminController : Controller
    {
        private readonly IServiceUnit _services;

        public AdminController(IServiceUnit services)
        {
            _services = services;
        }

        [HttpGet]
        public async Task<IActionResult> ContactMessages()
        {
            ViewData["Title"] = "İletişim Mesajları";
            var messages = await _services.ContactMessageService.GetAllAsync();
            var unreadCount = await _services.ContactMessageService.GetUnreadCountAsync();
            ViewBag.UnreadCount = unreadCount;
            return View(messages);
        }

        [HttpGet]
        public async Task<IActionResult> ContactMessageDetail(int id)
        {
            var message = await _services.ContactMessageService.GetByIdAsync(id);
            if (message == null)
            {
                TempData["Error"] = "Mesaj bulunamadı.";
                return RedirectToAction("ContactMessages");
            }

            // Mesajı okundu olarak işaretle
            if (!message.IsRead)
            {
                await _services.ContactMessageService.MarkAsReadAsync(id);
            }

            ViewData["Title"] = "Mesaj Detayı";
            return View(message);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkAsRead(int id)
        {
            try
            {
                await _services.ContactMessageService.MarkAsReadAsync(id);
                TempData["Success"] = "Mesaj okundu olarak işaretlendi.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Hata: " + ex.Message;
            }
            return RedirectToAction("ContactMessages");
        }
    }
}
