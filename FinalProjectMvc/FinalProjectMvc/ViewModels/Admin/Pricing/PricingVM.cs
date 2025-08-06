using FinalProjectMvc.Models;
using FinalProjectMvc.ViewModels.Admin.Category;
using FinalProjectMvc.ViewModels.Admin.Product;

namespace FinalProjectMvc.ViewModels.Admin.Pricing
{
    public class PricingVM
    {
        public int Id { get; set; }
        public List<CategoryVM> Categories { get; set; }
        public List<ProductVM> Products { get; set; }
        public List<Question> Questions { get; set; }
        public int Count { get; set; }
        public ICollection<ProductVM> AllProducts { get; set; }
    }
}
