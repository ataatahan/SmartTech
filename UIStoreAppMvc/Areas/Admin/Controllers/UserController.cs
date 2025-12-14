using Application.UnitOfWorks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Application.DTOs.UserDTOs;

namespace UIStoreAppMvc.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    public class UserController : Controller
    {
        private readonly IServiceUnit _services;

        public UserController(IServiceUnit services)
        {
            _services = services;
        }

        // GET: /Admin/User/Index (aktif kullanıcılar)
        public async Task<IActionResult> Index()
        {
            var users = await _services.CustomerService.GetAllUsersAsync();
            return View(users);
        }

        // GET: /Admin/User/Trash (silinmiş kullanıcılar)
        public async Task<IActionResult> Trash()
        {
            var users = await _services.CustomerService.GetDeletedUsersAsync();
            return View(users);
        }

        // GET: /Admin/User/Create
        public IActionResult Create()
        {
            return View(new CreateUserDto());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateUserDto model)
        {
            if (!ModelState.IsValid)
                return View(model);

            try
            {
                await _services.CustomerService.RegisterAsync(model);
                TempData["SuccessMessage"] = "Kullanıcı başarıyla eklendi.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Kullanıcı eklenirken hata: " + ex.Message;
                return View(model);
            }
        }

        // GET: /Admin/User/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var user = await _services.CustomerService.GetByIdAsync(id);
            if (user == null)
            {
                TempData["ErrorMessage"] = "Kullanıcı bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            // Rol ve telefon bilgisini UserListDto üzerinden çek
            var allUsers = await _services.CustomerService.GetAllUsersAsync();
            var userListItem = allUsers.FirstOrDefault(u => u.Id == id);

            var model = new UpdateUserDto
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                UserName = user.UserName,
                PhoneNumber = userListItem?.PhoneNumber,
                Role = userListItem?.Role
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(UpdateUserDto model)
        {
            if (!ModelState.IsValid)
                return View(model);

            try
            {
                await _services.CustomerService.UpdateAsync(model);
                TempData["SuccessMessage"] = "Kullanıcı başarıyla güncellendi.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Kullanıcı güncellenirken hata: " + ex.Message;
                return View(model);
            }
        }

        // POST: /Admin/User/Delete/5  (Soft delete -> çöp kutusuna taşır)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _services.CustomerService.SoftDeleteAsync(id);
                TempData["SuccessMessage"] = "Kullanıcı çöp kutusuna taşındı.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Kullanıcı silinirken hata: " + ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }

        // POST: /Admin/User/Restore/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Restore(int id)
        {
            try
            {
                await _services.CustomerService.RestoreAsync(id);
                TempData["SuccessMessage"] = "Kullanıcı başarıyla geri alındı.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Kullanıcı geri alınırken hata: " + ex.Message;
            }

            return RedirectToAction(nameof(Trash));
        }

        // POST: /Admin/User/HardDelete/5 (kalıcı silme)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> HardDelete(int id)
        {
            try
            {
                await _services.CustomerService.DeleteAsync(id);
                TempData["SuccessMessage"] = "Kullanıcı kalıcı olarak silindi.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Kullanıcı kalıcı silinirken hata: " + ex.Message;
            }

            return RedirectToAction(nameof(Trash));
        }
    }
}

