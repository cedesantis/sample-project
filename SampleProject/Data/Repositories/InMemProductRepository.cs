using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using BusinessEntities;
using Common;

namespace Data.Repositories
{
    [AutoRegister]
    public class InMemProductRepository : IProductRepository
    {
        private static readonly ConcurrentDictionary<Guid, Product> _store
            = new ConcurrentDictionary<Guid, Product>();

        public void Save(Product entity)
        {
            _store[entity.Id] = entity;
        }

        public void Delete(Product entity)
        {
            _store.TryRemove(entity.Id, out _);
        }

        public Product Get(Guid id)
        {
            _store.TryGetValue(id, out var product);
            return product;
        }

        public IEnumerable<Product> Get(string name = null, decimal? maxPrice = null)
        {
            var query = _store.Values.AsEnumerable();

            if (name != null)
                query = query.Where(p => p.Name.Contains(name));

            if (maxPrice != null)
                query = query.Where(p => p.Price <= maxPrice);

            return query.ToList();
        }
    }
}