using FinalProjectMvc.Services;
using FinalProjectMvc.Services.Interfaces;
using FinalProjectMvc.ViewModels.Admin.Product;
using Microsoft.AspNetCore.Mvc;

namespace FinalProjectMvc.Controllers
{
    public class ShopController : Controller
    {
        private readonly IProductService _productService;
        private readonly IBasketService _basketService;
        private readonly IWishlistService _wishlistService;

        public ShopController(IProductService productService,IBasketService basketService, IWishlistService wishlistService)
        {

            _productService = productService;
            _basketService = basketService;
            _wishlistService = wishlistService;
        }
        public IActionResult Index()
        {
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> AddBasket(int? id)
        {
            if (!User.Identity.IsAuthenticated)
            {
                return Unauthorized(); // 401 qaytarır
            }

            if (id is null) return RedirectToAction("Index", "Error");

            ProductDetailVM product = await _productService.GetDetailAsync((int)id);

            if (product is null) return RedirectToAction("Index", "Error");

            _basketService.AddBasket((int)id, product);

            return Ok();
        }


        [HttpPost]
        public async Task<IActionResult> AddWishlist(int? id)
        {

            if (!User.Identity.IsAuthenticated)
            {
                return Unauthorized();
            }

            if (id is null) return RedirectToAction("Index", "Error"); ;

            ProductVM product = await _productService.GetByIdWithIncludesAsync((int)id);

            if (product is null) return RedirectToAction("Index", "Error"); ;

            int a = _wishlistService.AddWishlist((int)id, product);

            return Ok(a);
        }

    }
}
