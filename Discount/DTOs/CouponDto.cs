using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Discount.DTOs
{
    public record CouponDto(
        int Id,
        string ProductName,
        string Description,
        int Amount
    );
}