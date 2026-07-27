using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Discount.DTOs;
using MediatR;

namespace Discount.Queries
{
    public record GetDiscountQuery(string productName): IRequest<CouponDto>;
}