using System;
using System.Collections.Generic;
using BusinessEntities;

namespace WebApi.Models.Orders
{
    public class OrderData : IdObjectData
    {
        public OrderData(Order order) : base(order)
        {
            UserId = order.UserId;
            CreatedDate = order.CreatedDate;
            ProductIds = order.ProductIds;
        }

        public Guid UserId { get; set; }
        public DateTime CreatedDate { get; set; }
        public IEnumerable<Guid> ProductIds { get; set; }
    }
}