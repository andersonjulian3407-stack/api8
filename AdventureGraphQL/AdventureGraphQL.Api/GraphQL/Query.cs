using AdventureGraphQL.Api.Data;
using AdventureGraphQL.Api.Data.Entities;
using HotChocolate.Data;

public class Query
{
    [UsePaging(MaxPageSize = 50, IncludeTotalCount = true)]
    [UseProjection]
    [UseFiltering]
    [UseSorting]
    public IQueryable<Product> GetProducts(AdventureWorksContext context)
        => context.Products;

    [UsePaging(IncludeTotalCount = true)]
    [UseProjection]
    [UseFiltering]
    [UseSorting]
    public IQueryable<Customer> GetCustomers(AdventureWorksContext context)
        => context.Customers;

    [UseProjection]
    public IQueryable<Product> GetProductById(int id, AdventureWorksContext context)
        => context.Products.Where(p => p.ProductID == id);

    [UsePaging(IncludeTotalCount = true)]
    [UseProjection]
    [UseFiltering]
    [UseSorting]
    public IQueryable<Customer> GetTopCustomers(int year, AdventureWorksContext context)
        => context.Customers
            .Where(c => c.SalesOrderHeaders.Any(o => o.OrderDate.Year == year))
            .OrderByDescending(c => c.SalesOrderHeaders
                .Where(o => o.OrderDate.Year == year)
                .Sum(o => o.TotalDue));

    [UsePaging(MaxPageSize = 50, IncludeTotalCount = true)]
    [UseProjection]
    [UseFiltering]
    [UseSorting]
    public IQueryable<SalesOrderHeader> GetOrders(AdventureWorksContext context)
        => context.SalesOrderHeaders;

    [UsePaging(MaxPageSize = 50, IncludeTotalCount = true)]
    [UseProjection]
    [UseFiltering]
    [UseSorting]
    public IQueryable<ProductCategory> GetCategories(AdventureWorksContext context)
        => context.ProductCategories;
}