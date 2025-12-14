using Application.UnitOfWorks;

using Domain.RequestParameters;

using Microsoft.AspNetCore.Authorization;

using Microsoft.AspNetCore.Mvc;



namespace UIStoreAppMvc.Areas.Admin.Controllers

{

    [Area("Admin")]

    [Authorize]

    public class AdminCartController : Controller

    {

        private readonly IServiceUnit _services;



        public AdminCartController(IServiceUnit services)

        {

            _services = services;

        }



        // GET: /Admin/AdminCart/Index

        public async Task<IActionResult> Index(string? search, decimal? minTotal, int? minItems)

        {

            var filters = new CartFilterParameters

            {

                UserNameOrEmail = search,

                MinTotalPrice = minTotal,

                MinItemCount = minItems

            };



            var carts = await _services.ShoppingCartService.GetFilteredCartsAsync(filters);

            return View(carts);

        }

    }

}

