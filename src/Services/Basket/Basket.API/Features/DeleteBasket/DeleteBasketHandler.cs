namespace Basket.API.Features.DeleteBasket
{
    public record DeleteBasketCommand(string UserName) : ICommand<DeleteBasketResult>;
    public record DeleteBasketResult(string UserName);
    public class DeleteBasketHandler : ICommandHandler<DeleteBasketCommand, DeleteBasketResult>
    {
        public async Task<DeleteBasketResult> Handle(DeleteBasketCommand command, CancellationToken cancellationToken)
        {
            var userName = command.UserName;
            // TODO: Implement the logic to delete the basket for the specified user
            return new DeleteBasketResult(userName);
        }
    }
}
