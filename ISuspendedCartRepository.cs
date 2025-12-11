using POSCartApp.Models;
using System.Threading.Tasks;

namespace POSCartApp.Repositories
{
    public interface ISuspendedCartRepository
    {
        Task SaveSuspendedAsync(string key, CartViewModel cart);
        Task<CartViewModel?> GetSuspendedAsync(string key);
        Task RemoveSuspendedAsync(string key);
    }
}
