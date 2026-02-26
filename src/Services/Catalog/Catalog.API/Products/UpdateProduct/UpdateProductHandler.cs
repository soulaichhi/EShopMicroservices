
namespace Catalog.API.Products.UpdateProduct
{
    public record UpdateProductCommand(
      Guid Id,
      string Name,
      string Description,
      decimal Price,
      List<string> Category,
      string ImageFile):ICommand<UpdateProductResult>;
    public record UpdateProductResult(
   bool isSuccess);
    public class UpdateProductCommandValidator : AbstractValidator<UpdateProductCommand>
    {
        public UpdateProductCommandValidator()
        {
            RuleFor(x => x.Id).NotEmpty().WithMessage("Id is required");
            RuleFor(x => x.Name).NotEmpty().WithMessage("Name is required").Length(2,150).WithMessage("length should be between 2 & 150 characters");
            RuleFor(x => x.Price).GreaterThan(0).WithMessage("price must be greater than 0");
        }
    }
    internal class UpdateProductCommandHandler(IDocumentSession session, ILogger<UpdateProductCommandHandler> logger) : ICommandHandler<UpdateProductCommand, UpdateProductResult>
    {
        public async Task<UpdateProductResult> Handle(UpdateProductCommand command, CancellationToken cancellationToken)
        {
          logger.LogInformation("Handling UpdateProductCommand for Product Id: {ProductId}", command.Id);
            var product =await session.LoadAsync<Product>(command.Id, cancellationToken);
            if (product is null) {
                throw new ProductNotFoundException();
            }
            product.Name = command.Name;
            product.Description = command.Description;
            product.Price = command.Price;
            product.Category = command.Category;
            product.ImageFile = command.ImageFile;
            session.Update(product);
            await session.SaveChangesAsync(cancellationToken);
            return new UpdateProductResult(true);
        }
    }
}
