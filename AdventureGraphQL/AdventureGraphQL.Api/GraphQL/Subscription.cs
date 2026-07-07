using HotChocolate.Subscriptions;

public class Subscription
{
    [Subscribe]
    [Topic]
    public AddProductPayload OnProductAdded(
        [EventMessage] AddProductPayload product) => product;

    [Subscribe]
    [Topic]
    public AdventureGraphQL.Api.Data.Entities.Product OnPriceChanged(
        [EventMessage] AdventureGraphQL.Api.Data.Entities.Product product) => product;
}