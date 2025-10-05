using System.Data;
using CalorieTracker.Graphql.Types;
using CalorieTracker.Models;
using CalorieTracker.Repositories;
using GraphQL;
using GraphQL.Types;

namespace CalorieTracker.Graphql;

public class MealEntryMutation : ObjectGraphType<Object>
{
    public MealEntryMutation(IServiceProvider sp)
    {
        var repo = sp.GetRequiredService<IMealEntryRepository>();

        FieldAsync<MealEntryType>(
            name: "add",
            arguments: new QueryArguments(
                new QueryArgument<NonNullGraphType<MealEntryInputType>> { Name = "mealEntry" }
            ),
            resolve: async context =>
            {
                var userContext = context.UserContext as GraphqlUserContext;
                var id = userContext?.UserId
                         ?? throw new InvalidOperationException();

                var mealEntryInput = context.GetArgument<MealEntry>("mealEntry");

                var weightGrams = context.GetArgument<decimal>("weightGrams");
                var mealTypeId = context.GetArgument<int>("mealTypeId");
                var consumedAt = context.GetArgument<DateTime>("consumedAt");

                var mealEntry = new MealEntry
                {
                    UserId = id,
                    WeightGrams = weightGrams,
                    MealTypeId = mealTypeId,
                    ConsumedAt = consumedAt
                };

                return repo.Create(mealEntry);
            }
        );
    }
}