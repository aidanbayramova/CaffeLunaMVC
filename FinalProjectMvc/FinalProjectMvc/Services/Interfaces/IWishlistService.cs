using FinalProjectMvc.Models;
using FinalProjectMvc.ViewModels.Admin.Product;
using FinalProjectMvc.ViewModels.UI.Wishlist;

namespace FinalProjectMvc.Services.Interfaces
{
    public interface IWishlistService
    {
        int AddWishlist(int id, ProductVM product);
        int GetCount();
        Task<List<WishlistDetailVM>> GetWishlistDatasAsync();
        void DeleteItem(int id);
        List<WishlistVM> GetDatasFromCookies();
        void SetDatasToCookies(List<WishlistVM> wishlist, Product dbProduct, WishlistVM existProduct);
        Task<Wishlist> GetByUserIdAsync(string userId);
        Task<List<WishlistProduct>> GetAllByWishlistIdAsync(int? wishlistId);
    }
}
