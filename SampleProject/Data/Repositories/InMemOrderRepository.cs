using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using BusinessEntities;
using Common;

namespace Data.Repositories
{
    [AutoRegister]
    public class InMemOrderRepository : IOrderRepository
    {
        private static readonly ConcurrentDictionary<Guid, Order> _store
            = new ConcurrentDictionary<Guid, Order>();

        public void Save(Order entity)
        {
            _store[entity.Id] = entity;
        }

        public void Delete(Order entity)
        {
            _store.TryRemove(entity.Id, out _);
        }

        public Order Get(Guid id)
        {
            _store.TryGetValue(id, out var order);
            return order;
        }

        public IEnumerable<Order> GetByUser(Guid userId)
        {
            return _store.Values
                         .Where(o => o.UserId == userId)
                         .ToList();
        }
    }
}