using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MediatR;
using Ordering.DTOs;

namespace Ordering.Queries
{
    public record GetOrderList(string UserName): IRequest<List<OrderDto>>;
}