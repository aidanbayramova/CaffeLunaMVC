using FinalProjectMvc.Models;
using FinalProjectMvc.ViewModels.Admin.Product;
using FinalProjectMvc.ViewModels.UI.Basket;

namespace FinalProjectMvc.Services.Interfaces
{
    public interface IBasketService
    {
        void AddBasket(int id, ProductDetailVM product);
        int GetCount();
        Task<List<BasketDetailVM>> GetBasketDatasAsync();
        Task<CountPlusAndMinus> PlusIcon(int id);
        Task<CountPlusAndMinus> MinusIcon(int id);
        Task<DeleteBasketItemResponse> DeleteItem(int id);
        List<BasketVM> GetDatasFromCoockies();
        Task<Basket> GetByUserIdAsync(string userId);
        Task<List<BasketProduct>> GetAllByBasketIdAsync(int? basketId);

    }
}
