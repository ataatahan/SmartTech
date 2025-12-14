using Application.UnitOfWorks;
using Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace UIStoreAppMvc.Components
{
    public class CartCountViewComponent : ViewComponent
    {
        private readonly IServiceUnit _services;
        private readonly UserManager<Customer> _userManager;

        public CartCountViewComponent(IServiceUnit services, UserManager<Customer> userManager)
        {
            _services = services;
            _userManager = userManager;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            int cartCount = 0;

            if (User.Identity.IsAuthenticated)
            {
                var user = await _userManager.GetUserAsync(UserClaimsPrincipal);
                if (user != null)
                {
                    var cartItems = await _services.ShoppingCartService.GetCartItemDtoAsync(user.Id);
                    cartCount = cartItems.Sum(x => x.Quantity);
                }
            }
            else
            {
                var sessionItems = _services.SessionCartService.GetCart();
                cartCount = sessionItems.Sum(x => x.Quantity);
            }

            return View(cartCount);
        }
    }
}
