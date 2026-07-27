using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Discount.DTOs;
using MediatR;

namespace Discount.Commands
{
    public record CreateDiscountCommand(string ProductName, string Description, int Amount): IRequest<CouponDto>;
}