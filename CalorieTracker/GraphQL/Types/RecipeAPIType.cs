using CalorieTracker.Models;
using CalorieTracker.Services.FatSecretAPI;
using GraphQL.Types;

namespace CalorieTracker.GraphQL.Types;

public class RecipeAPIType : ObjectGraphType<RecipeAPI>
{
    public RecipeAPIType()
    {
        Field(x => x.Id);
        Field(x => x.Name);
        Field(x => x.Description);
        Field<NutritionsType>("nutritions", resolve: context => context.Source.Nutritions);
        Field<IntGraphType>("fatSecretId", resolve: context => context.Source.Id);
    }
}