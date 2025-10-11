using Carter;

namespace Catalog.API.Products.CreateProducts
{
  public record CreateProductRequest(
      string Name,
      string Description,
      decimal Price,
      List<string> Category,
      string ImageFile);
    public record CreateProductResponse(Guid Id);
    public class CreateProductEndpoint : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            throw new NotImplementedException();
        }
    }
}
