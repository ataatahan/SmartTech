using Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace UIStoreAppMvc.Components
{
    public class UserNameViewComponent : ViewComponent
    {
        private readonly UserManager<Customer> _userManager;

        public UserNameViewComponent(UserManager<Customer> userManager)
        {
            _userManager = userManager;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                var user = await _userManager.GetUserAsync(UserClaimsPrincipal);
                if (user != null)
                {
                    // FullName varsa onu göster, yoksa UserName göster
                    var displayName = !string.IsNullOrWhiteSpace(user.FullName) 
                        ? user.FullName 
                        : user.UserName ?? "Kullanıcı";
                    
                    return View(new UserNameViewModel
                    {
                        UserName = displayName
                    });
                }
            }

            return View(new UserNameViewModel { UserName = null });
        }
    }

    public class UserNameViewModel
    {
        public string UserName { get; set; }
    }
}
