using AdventureGraphQL.Api.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
    options.AddDefaultPolicy(policy =>
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials()));

builder.Services.AddPooledDbContextFactory<AdventureWorksContext>(opt =>
    opt.UseSqlServer(builder.Configuration.GetConnectionString("AdventureWorks")));

builder.Services
    .AddGraphQLServer()
    .AddQueryType<Query>()
    .AddMutationType<Mutation>()
    .AddSubscriptionType<Subscription>()
    .AddInMemorySubscriptions()
    .RegisterDbContextFactory<AdventureWorksContext>()
    .AddProjections()
    .AddFiltering()
    .AddSorting()
    .AddMutationConventions()
    .AddType<AdventureGraphQL.Api.GraphQL.Types.ProductType>()
    .AddDataLoader<AdventureGraphQL.Api.GraphQL.DataLoaders.CategoryByIdDataLoader>()
    .AddMaxExecutionDepthRule(8)
    .ModifyCostOptions(c => {
        c.EnforceCostLimits = false;
        c.MaxFieldCost = 10000;
    })
    .ModifyRequestOptions(o => o.IncludeExceptionDetails = builder.Environment.IsDevelopment());

var app = builder.Build();

app.UseCors();
app.UseWebSockets();
app.MapGraphQL();

app.Run();