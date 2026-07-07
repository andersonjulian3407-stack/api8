using AdventureGraphQL.Api.Data;
using AdventureGraphQL.Api.Data.Entities;
using HotChocolate.Subscriptions;
using AdventureGraphQL.Api.GraphQL.Exceptions;

public record AddProductInput(
    string Name,
    string ProductNumber,
    decimal ListPrice,
    int? ProductSubcategoryId);

public record AddProductPayload(
    int ProductID,
    string Name,
    decimal ListPrice);

public class Mutation
{
    public async Task<AddProductPayload> AddProductAsync(
        AddProductInput input,
        AdventureWorksContext context,
        [Service] ITopicEventSender sender,
        CancellationToken ct)
    {
        if (input.ListPrice < 0)
            throw new GraphQLException("El precio no puede ser negativo.");

        var product = new Product
        {
            Name = input.Name,
            ProductNumber = input.ProductNumber,
            ListPrice = input.ListPrice,
            ProductSubcategoryID = input.ProductSubcategoryId,
            SellStartDate = DateTime.UtcNow,
            ModifiedDate = DateTime.UtcNow,
            rowguid = Guid.NewGuid(),
            MakeFlag = false,
            FinishedGoodsFlag = true,
            SafetyStockLevel = 1000,
            ReorderPoint = 750,
            StandardCost = input.ListPrice > 0 ? input.ListPrice : 1,
            DaysToManufacture = 0
        };

        context.Products.Add(product);
        await context.SaveChangesAsync(ct);

        var payload = new AddProductPayload(
            product.ProductID, product.Name, product.ListPrice);

        await sender.SendAsync(nameof(Subscription.OnProductAdded), payload, ct);

        return payload;
    }

    [Error(typeof(ProductNotFoundException))]
    public async Task<Product> UpdatePriceAsync(
        int id, decimal newPrice, AdventureWorksContext context, [Service] ITopicEventSender sender, CancellationToken ct)
    {
        var product = await context.Products.FindAsync([id], ct)
            ?? throw new ProductNotFoundException(id);
        
        product.ListPrice = newPrice;
        await context.SaveChangesAsync(ct);
        
        // Disparar suscripción (Escenario C)
        await sender.SendAsync(nameof(Subscription.OnPriceChanged), product, ct);

        return product;
    }

    public async Task<Customer> UpdateCustomerAsync(
        int id, int? personId, int? storeId, int? territoryId,
        AdventureWorksContext context, CancellationToken ct)
    {
        var customer = await context.Customers.FindAsync([id], ct)
            ?? throw new GraphQLException($"Cliente con ID {id} no encontrado.");

        if (personId.HasValue) customer.PersonID = personId.Value;
        if (storeId.HasValue) customer.StoreID = storeId.Value;
        if (territoryId.HasValue) customer.TerritoryID = territoryId.Value;
        customer.ModifiedDate = DateTime.UtcNow;

        await context.SaveChangesAsync(ct);
        return customer;
    }

    public async Task<bool> DeleteCustomerAsync(
        int id, AdventureWorksContext context, CancellationToken ct)
    {
        var customer = await context.Customers.FindAsync([id], ct)
            ?? throw new GraphQLException($"Cliente con ID {id} no encontrado.");

        context.Customers.Remove(customer);
        await context.SaveChangesAsync(ct);
        return true;
    }
}