

using BuildingBlocks.CQRS;
using FluentValidation;
using Ordering.Application.Dtos;

namespace Ordering.Application.Orders.Commands.UpdateOrder
{
    public record UpdateOrderCommand(OrderDto Order) : ICommand<UpdateOrderResult>;
    
    public record UpdateOrderResult(bool isSuccess);

    public class UpdateOrderCommandValidator : AbstractValidator<UpdateOrderCommand>
    {
        public UpdateOrderCommandValidator()
        {
            RuleFor(x => x.Order.Id).NotNull().WithMessage("Order ID is required.");
            RuleFor(x => x.Order.CustomerId).NotEmpty().WithMessage("Customer ID is required.");
            RuleFor(x => x.Order.OrderName).NotEmpty().WithMessage("Order Name is required.");
           
        }
    }

}
