using CalorieTracker.GraphQL.Types;
using CalorieTracker.Services.FatSecretAPI;
using GraphQL;
using GraphQL.Types;

namespace CalorieTracker.GraphQL.Query;

public class FatSecretQuery: ObjectGraphType<object>
{
    public FatSecretQuery(FatSecretService fatSecretService)
    {
        Field<ListGraphType<RecipeAPIType>>("searchRecipes")
            .Argument<StringGraphType>("search").ResolveAsync(async context =>
            {
                var search = context.GetArgument<string?>("search", null);
                
                var res = await fatSecretService.SearchRecipeByName(search);
                
                return res;
            });
        
        Field<ListGraphType<FoodItemFullType>>("searchFoodItem")
            .Argument<StringGraphType>("search").ResolveAsync(async context =>
            {
                var search = context.GetArgument<string?>("search", null);
                
                var res = await fatSecretService.SearchFoodByName(search);
                
                return res;
            });
    }
}