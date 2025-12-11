using POSCartApp.Models;
using System.Collections.Concurrent;
using System.Threading.Tasks;

namespace POSCartApp.Repositories
{
    // Simple in-memory store for suspended carts (keyed by session or custom key)
    public class InMemorySuspendedCartRepository : ISuspendedCartRepository
    {
        private readonly ConcurrentDictionary<string, CartViewModel> _store = new();

        public Task SaveSuspendedAsync(string key, CartViewModel cart)
        {
            _store[key] = cart;
            return Task.CompletedTask;
        }

        public Task<CartViewModel?> GetSuspendedAsync(string key)
        {
            _store.TryGetValue(key, out var cart);
            return Task.FromResult(cart);
        }

        public Task RemoveSuspendedAsync(string key)
        {
            _store.TryRemove(key, out _);
            return Task.CompletedTask;
        }
    }
}
