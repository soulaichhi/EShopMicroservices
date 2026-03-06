namespace Basket.API.Features.DeleteBasket
{
    public record DeleteBasketCommand(string UserName) : ICommand<DeleteBasketResult>;
    public record DeleteBasketResult(string UserName);
    public class DeleteBasketHandler(IBasketRepository repository) : ICommandHandler<DeleteBasketCommand, DeleteBasketResult>
    {
        public async Task<DeleteBasketResult> Handle(DeleteBasketCommand command, CancellationToken cancellationToken)
        {
      
            // TODO: Implement the logic to delete the basket for the specified user
            await repository.DeleteBasket(command.UserName, cancellationToken);
            return new DeleteBasketResult(command.UserName);
        }
    }
}
