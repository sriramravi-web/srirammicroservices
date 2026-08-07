using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EventBus.Messages.Events;
using Newtonsoft.Json;
using Ordering.Commands;
using Ordering.Constants;
using Ordering.DTOs;
using Ordering.Entities;
using Ordering.Handlers;

namespace Ordering.Mappers
{
    public static class OrderMapper
    {
        public static OrderDto ToDto(this Order order) =>
        new(order.Id, order.UserName!, order.TotalPrice, order.FirstName!, order.LastName!,
        order.EmailAddress!, order.AddressLine!, order.Country!, order.State!, order.ZipCode!,
        order.CardName!, order.CardNumber!, order.Expiration!, order.Cvv!, order.PaymentMethod ?? 0);

        public static Order ToEntity(this CheckoutOrderCommand command)
        {
            return new Order
            {
                UserName = command.UserName,
                TotalPrice = command.TotalPrice,
                FirstName = command.FirstName,
                LastName = command.LastName,
                EmailAddress = command.EmailAddress,
                AddressLine = command.AddressLine,
                CardName = command.CardName,
                CardNumber = command.CardNumber,
                Country = command.Country,
                Cvv = command.Cvv,
                Expiration = command.Expiration,
                PaymentMethod = command.PaymentMethod,
                State = command.State,
                ZipCode = command.ZipCode
            };
        }

        public static CheckoutOrderCommand ToCommand(this CreateOrderDto dto)
        {
            return new CheckoutOrderCommand
            {
                UserName = dto.UserName,
                TotalPrice = dto.TotalPrice,
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                EmailAddress = dto.EmailAddress,
                AddressLine = dto.AddressLine,
                CardName = dto.CardName,
                CardNumber = dto.CardNumber,
                Country = dto.Country,
                Cvv = dto.CVV,
                Expiration = dto.Expiration,
                PaymentMethod = dto.PaymentMethod,
                State = dto.State,
                ZipCode = dto.ZipCode
            };
        }

        public static UpdateOrderCommand ToCommand(this OrderDto dto)
        {
            return new UpdateOrderCommand
            {
                Id = dto.Id,
                UserName = dto.UserName,
                TotalPrice = dto.TotalPrice,
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                EmailAddress = dto.EmailAddress,
                AddressLine = dto.AddressLine,
                CardName = dto.CardName,
                CardNumber = dto.CardNumber,
                Country = dto.Country,
                Cvv = dto.CVV,
                Expiration = dto.Expiration,
                PaymentMethod = dto.PaymentMethod,
                State = dto.State,
                ZipCode = dto.ZipCode
            };
        }

        public static void MapUpdate(this Order orderToUpdate, UpdateOrderCommand request)
        {
            orderToUpdate.UserName = request.UserName;
            orderToUpdate.TotalPrice = request.TotalPrice;
            orderToUpdate.FirstName = request.FirstName;
            orderToUpdate.LastName = request.LastName;
            orderToUpdate.AddressLine = request.AddressLine;
            orderToUpdate.EmailAddress = request.EmailAddress;
            orderToUpdate.CardName = request.CardName;
            orderToUpdate.CardNumber = request.CardNumber;
            orderToUpdate.Country = request.Country;
            orderToUpdate.State = request.State;
            orderToUpdate.ZipCode = request.ZipCode;
            orderToUpdate.Cvv = request.Cvv;
            orderToUpdate.Expiration = request.Expiration;
            orderToUpdate.PaymentMethod = request.PaymentMethod;
        }

        public static CheckoutOrderCommand ToCheckoutOrderCommand(this BasketCheckoutEvent message)
        {
            return new CheckoutOrderCommand
            {
                UserName = message.UserName!,
                TotalPrice = message.TotalPrice ?? 0,
                FirstName = message.FirstName!,
                LastName = message.LastName!,
                EmailAddress = message.EmailAddress!,
                AddressLine = message.AddressLine!,
                Country = message.Country!,
                State = message.State!,
                ZipCode = message.ZipCode!,
                CardName = message.CardName!,
                CardNumber = message.CardNumber!,
                Expiration = message.Expiration!,
                Cvv = message.Cvv!,
                PaymentMethod = message.PaymentMethod ?? 0,

                CorrelationId = message.CorrelationId
            };
        }

        public static OutboxMessage ToOutboxMessage(Order order, Guid correlationId)
        {
            var integrationEvent = new OrderCreatedEvent
            {
                Id = order.Id,
                UserName = order.UserName,
                TotalPrice = (decimal)order.TotalPrice,
                FirstName = order.FirstName,
                LastName = order.LastName,
                AddressLine = order.AddressLine,
                Country = order.Country,
                State = order.State,
                ZipCode = order.ZipCode,
                CardName = order.CardName,
                CardNumber = order.CardNumber,
                Expiration = order.Expiration,
                Cvv = order.Cvv,
                PaymentMethod = (int)order.PaymentMethod,
                Status = order.Status.ToString(),
                CorrelationId = correlationId,
                CreationDate = DateTime.UtcNow
            };

            return new OutboxMessage
            {
                CorrelationId = correlationId.ToString(),
                Type = OutboxMessageTypes.OrderCreated,
                OccuredOn = DateTime.UtcNow,
                Content = JsonConvert.SerializeObject(integrationEvent) // serialize the full event
            };
        }

        public static OutboxMessage ToOutboxMessageForUpdate(Order orderToUpdate, Guid correlationId)
        {
            return new OutboxMessage
            {
                CorrelationId = correlationId.ToString(),
                Type = OutboxMessageTypes.OrderCreated,
                OccuredOn = DateTime.UtcNow,
                Content = JsonConvert.SerializeObject(new
                {
                    orderToUpdate.Id,
                    orderToUpdate.UserName,
                    orderToUpdate.TotalPrice,
                    orderToUpdate.FirstName,
                    orderToUpdate.LastName,
                    orderToUpdate.AddressLine,
                    orderToUpdate.Country,
                    orderToUpdate.State,
                    orderToUpdate.ZipCode,
                    orderToUpdate.CardName, // PCI sensitive
                    orderToUpdate.CardNumber, // PCI sensitive
                    orderToUpdate.Expiration, // PCI sensitive
                    orderToUpdate.Cvv, // PCI sensitive
                    orderToUpdate.PaymentMethod, // PCI sensitive
                    orderToUpdate.Status
                })
            };
        }
    }
}