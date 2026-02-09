using System.Collections.Concurrent;
using ScalarDemo.Domain.Entities;
using ScalarDemo.Domain.Interfaces;

namespace ScalarDemo.Infrastructure.Repositories;

public class InMemoryProductRepository : IProductRepository
{
    private static readonly ConcurrentDictionary<Guid, Product> _products = new();

    public Task AddAsync(Product product)
    {
        _products.TryAdd(product.Id, product);
        return Task.CompletedTask;
    }

    public Task<IEnumerable<Product>> GetAllAsync()
    {
        return Task.FromResult(_products.Values.AsEnumerable());
    }

    public Task<Product?> GetByIdAsync(Guid id)
    {
        _products.TryGetValue(id, out var product);
        return Task.FromResult(product);
    }
}
