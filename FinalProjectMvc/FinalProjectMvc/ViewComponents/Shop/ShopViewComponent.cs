using FinalProjectMvc.Data;
using FinalProjectMvc.Models;
using FinalProjectMvc.Services.Interfaces;
using FinalProjectMvc.ViewModels.Admin.Pricing;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FinalProjectMvc.ViewComponents.Shop
{
    public class ShopViewComponent : ViewComponent
    {
        private readonly ICategoryService _categoryService;
        private readonly IProductService _productService;

        public ShopViewComponent(ICategoryService categoryService, IProductService productService)
        {
            _categoryService = categoryService;
            _productService = productService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var categories = await _categoryService.GetAllAsync();
            var products = await _productService.GetAllAsync();

            var productCategoryIds = products.Select(p => p.CategoryId).Distinct().ToHashSet();

            var filteredCategories = categories
                .Where(c => productCategoryIds.Contains(c.Id))
                .ToList();

            if (!filteredCategories.Any())
            {
                return Content(string.Empty);
            }

            var vm = new PricingVM
            {
                Categories = filteredCategories,
                Products = products
            };

            return View(vm);
        }

    }
}
