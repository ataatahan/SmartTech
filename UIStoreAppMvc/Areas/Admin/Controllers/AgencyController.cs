using Application.Interfaces;
using Application.UnitOfWorks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace UIStoreAppMvc.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class AgencyController : Controller
    {
        private readonly IServiceUnit _services;

        public AgencyController(IServiceUnit services)
        {
            _services = services;
        }

        [HttpGet]
        public async Task<IActionResult> AgencyApplications()
        {
            var pending = await _services.AgencyApplicationService.GetPendingApplicationsAsync();
            return View(pending);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Approve(int id)
        {
            await _services.AgencyApplicationService.ApproveAsync(id);
            TempData["SuccessMessage"] = "Baþvuru onaylandý ve kullanýcýya Agency rolü verildi.";
            return RedirectToAction(nameof(AgencyApplications));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reject(int id)
        {
            await _services.AgencyApplicationService.RejectAsync(id);
            TempData["SuccessMessage"] = "Baþvuru reddedildi.";
            return RedirectToAction(nameof(AgencyApplications));
        }
    }
}
