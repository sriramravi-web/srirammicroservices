using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Discount.DTOs;
using Discount.Entities;
using Discount.Mappers;
using Discount.Queries;
using Discount.Repositories;
using Grpc.Core;
using MediatR;

namespace Discount.Handlers
{
    public class GetDiscountHandler : IRequestHandler<GetDiscountQuery, CouponDto>
    {
        private readonly IDiscountRepository _discountRepository;
        public GetDiscountHandler(IDiscountRepository discountRepository)
        {
            _discountRepository = discountRepository;            
        }
        public async Task<CouponDto> Handle(GetDiscountQuery request, CancellationToken cancellationToken)
        {
            if(string.IsNullOrWhiteSpace(request.productName))
            {
                var validationErrors =new Dictionary<string, string>
                {
                    {"ProductName", "Product Name must not be Empty"}
                };
            }

            // Fetching
            var coupon = await _discountRepository.GetDiscount(request.productName);
            if(coupon == null)
            {
                throw new RpcException(new Status(StatusCode.NotFound, $"Discount for the prodcut {request.productName} not found."));
            }

            // Mapping
            return coupon.ToDto();
        }
    }
}