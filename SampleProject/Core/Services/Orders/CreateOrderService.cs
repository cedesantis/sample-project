using System;
using System.Collections.Generic;
using BusinessEntities;
using Common;
using Data.Repositories;

namespace Core.Services.Orders
{
    [AutoRegister]
    public class CreateOrderService : ICreateOrderService
    {
        private readonly IOrderRepository _orderRepository;

        public CreateOrderService(IOrderRepository orderRepository)
        {
            _orderRepository = orderRepository;
        }

        public Order Create(Guid userId, IEnumerable<Guid> productIds)
        {
            var order = new Order();
            order.SetUserId(userId);
            order.SetProductIds(productIds);
            order.SetCreatedDate(DateTime.UtcNow);
            _orderRepository.Save(order);
            return order;
        }
    }
}