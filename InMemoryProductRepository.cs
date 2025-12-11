using POSCartApp.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace POSCartApp.Repositories
{
    public class InMemoryProductRepository : IProductRepository
    {
        private readonly List<Product> _products;

        public InMemoryProductRepository()
        {
            _products = new List<Product>
            {
                new Product { Id = 1, Code = "P001", Name = "Product A", Price = 100 },
                new Product { Id = 2, Code = "P002", Name = "Product B", Price = 150 },
                new Product { Id = 3, Code = "P003", Name = "Product C", Price = 200 }
            };
        }

        public Task<List<Product>> GetAllAsync()
        {
            // return a copy to prevent external modification
            return Task.FromResult(_products.Select(p => new Product
            {
                Id = p.Id,
                Code = p.Code,
                Name = p.Name,
                Price = p.Price,
                Stock = p.Stock
            }).ToList());
        }

        public Task<Product?> GetByIdAsync(int id)
        {
            var p = _products.FirstOrDefault(x => x.Id == id);
            if (p == null) return Task.FromResult<Product?>(null);

            // return a copy
            var copy = new Product
            {
                Id = p.Id,
                Code = p.Code,
                Name = p.Name,
                Price = p.Price,
                Stock = p.Stock
            };

            return Task.FromResult<Product?>(copy);
        }

        public Task AddAsync(Product product)
        {
            var nextId = _products.Any() ? _products.Max(p => p.Id) + 1 : 1;
            product.Id = nextId;
            _products.Add(new Product
            {
                Id = product.Id,
                Code = product.Code,
                Name = product.Name,
                Price = product.Price,
                Stock = product.Stock
            });

            return Task.CompletedTask;
        }

        public Task UpdateAsync(Product product)
        {
            var existing = _products.FirstOrDefault(p => p.Id == product.Id);
            if (existing != null)
            {
                existing.Code = product.Code;
                existing.Name = product.Name;
                existing.Price = product.Price;
                existing.Stock = product.Stock;
            }

            return Task.CompletedTask;
        }

        public Task DeleteAsync(int id)
        {
            var existing = _products.FirstOrDefault(p => p.Id == id);
            if (existing != null) _products.Remove(existing);
            return Task.CompletedTask;
        }
    }
}
