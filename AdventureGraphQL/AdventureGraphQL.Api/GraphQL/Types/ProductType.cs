using AdventureGraphQL.Api.Data;
using AdventureGraphQL.Api.Data.Entities;
using AdventureGraphQL.Api.GraphQL.DataLoaders;
using Microsoft.EntityFrameworkCore;

namespace AdventureGraphQL.Api.GraphQL.Types;

public class ProductType : ObjectType<Product>
{
    protected override void Configure(IObjectTypeDescriptor<Product> descriptor)
    {
        descriptor
            .Field("category")
            .Resolve(async (ctx, ct) =>
            {
                var product = ctx.Parent<Product>();
                if (product.ProductSubcategoryID == null)
                    return null;

                // Primero necesitamos obtener la subcategoría para saber qué categoría es
                var dbFactory = ctx.Service<IDbContextFactory<AdventureWorksContext>>();
                await using var db = await dbFactory.CreateDbContextAsync(ct);
                
                var subcat = await db.ProductSubcategories
                    .FirstOrDefaultAsync(s => s.ProductSubcategoryID == product.ProductSubcategoryID, ct);
                    
                if (subcat == null)
                    return null;

                // Luego usamos el DataLoader para evitar el N+1 en ProductCategory
                var dataLoader = ctx.DataLoader<CategoryByIdDataLoader>();
                return await dataLoader.LoadAsync(subcat.ProductCategoryID, ct);
            });
    }
}
