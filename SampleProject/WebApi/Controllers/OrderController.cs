using System;
using System.Linq;
using System.Net.Http;
using System.Web.Http;
using Core.Services.Orders;
using WebApi.Models.Orders;

namespace WebApi.Controllers
{
    [RoutePrefix("orders")]
    public class OrderController : BaseApiController
    {
        private readonly ICreateOrderService _createOrderService;
        private readonly IDeleteOrderService _deleteOrderService;
        private readonly IGetOrderService _getOrderService;
        private readonly IUpdateOrderService _updateOrderService;

        public OrderController(ICreateOrderService createOrderService, IDeleteOrderService deleteOrderService, IGetOrderService getOrderService, IUpdateOrderService updateOrderService)
        {
            _createOrderService = createOrderService;
            _deleteOrderService = deleteOrderService;
            _getOrderService = getOrderService;
            _updateOrderService = updateOrderService;
        }

        [Route("create")]
        [HttpPost]
        public HttpResponseMessage CreateOrder([FromBody] OrderModel model)
        {
            var order = _createOrderService.Create(model.UserId, model.ProductIds);
            return Found(new OrderData(order));
        }

        [Route("{orderId:guid}/update")]
        [HttpPut]
        public HttpResponseMessage UpdateOrder(Guid orderId, [FromBody] OrderModel model)
        {
            var order = _getOrderService.GetOrder(orderId);
            if (order == null)
                return DoesNotExist();

            _updateOrderService.Update(order, model.ProductIds);
            return Found(new OrderData(order));
        }

        [Route("{orderId:guid}/delete")]
        [HttpDelete]
        public HttpResponseMessage DeleteOrder(Guid orderId)
        {
            var order = _getOrderService.GetOrder(orderId);
            if (order == null)
                return DoesNotExist();

            _deleteOrderService.Delete(order);
            return Found();
        }

        [Route("{orderId:guid}")]
        [HttpGet]
        public HttpResponseMessage GetOrder(Guid orderId)
        {
            var order = _getOrderService.GetOrder(orderId);
            if (order == null)
                return DoesNotExist();

            return Found(new OrderData(order));
        }

        [Route("list/user/{userId:guid}")]
        [HttpGet]
        public HttpResponseMessage GetOrdersByUser(Guid userId)
        {
            var orders = _getOrderService.GetOrdersByUser(userId)
                                         .Select(o => new OrderData(o))
                                         .ToList();
            return Found(orders);
        }
    }
}