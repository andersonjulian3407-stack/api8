using AdventureGraphQL.Api.Data;
using AdventureGraphQL.Api.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace AdventureGraphQL.Api.GraphQL.DataLoaders;

internal sealed class CategoryByIdDataLoader(
    IBatchScheduler scheduler,
    IDbContextFactory<AdventureWorksContext> factory,
    DataLoaderOptions options)
    : BatchDataLoader<int, ProductCategory>(scheduler, options)
{
    protected override async Task<IReadOnlyDictionary<int, ProductCategory>>
    LoadBatchAsync(IReadOnlyList<int> keys, CancellationToken ct)
    {
        await using var ctx = await factory.CreateDbContextAsync(ct);
        return await ctx.ProductCategories
            .Where(c => keys.Contains(c.ProductCategoryID))
            .ToDictionaryAsync(c => c.ProductCategoryID, ct);
    }
}
