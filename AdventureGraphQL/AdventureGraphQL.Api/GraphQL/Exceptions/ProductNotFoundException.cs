namespace AdventureGraphQL.Api.GraphQL.Exceptions;

public class ProductNotFoundException : Exception
{
    public ProductNotFoundException(int id)
        : base($"No existe el producto con id {id}.") { }
}
