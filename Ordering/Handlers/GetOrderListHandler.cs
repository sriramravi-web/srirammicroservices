using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MediatR;
using Ordering.DTOs;
using Ordering.Mappers;
using Ordering.Queries;
using Ordering.Repositories;

namespace Ordering.Handlers
{
    public class GetOrderListHandler : IRequestHandler<GetOrderList, List<OrderDto>>
    {
        public readonly IOrderRepository _orderRepository;
        public GetOrderListHandler(IOrderRepository orderRepository)
        {
            _orderRepository = orderRepository;            
        }
        public async Task<List<OrderDto>> Handle(GetOrderList request, CancellationToken cancellationToken)
        {
            var orders = await _orderRepository.GetOrdersByUserName(request.UserName);
            return orders.Select(o => o.ToDto()).ToList();
        }
    }
}