using CalorieTracker.Graphql;
using CalorieTracker.GraphQL.Types;
using CalorieTracker.Repositories;
using GraphQL;
using GraphQL.Types;

namespace CalorieTracker.GraphQL
{
    public class RecipeQuery: ObjectGraphType
    {
        public RecipeQuery(IRecipeRepository recipeRepository)
        {
            Field<ListGraphType<RecipeType>>("recipes")
                .Argument<StringGraphType>("search").ResolveAsync(async context =>
            {
                var userId = context.GetUserId();
                var search = context.GetArgument<string?>("search", null);
                
                return await recipeRepository.GetAllAsync(context.GetUserId(), search);
            });

            Field<RecipeType>("recipe")
                .Argument<NonNullGraphType<IntGraphType>>("recipeId").ResolveAsync(async context =>
            {
                var recipeId = context.GetArgument<int>("recipeId");
                return await recipeRepository.GetByIdAsync(recipeId);
            });

            Field<ListGraphType<IngredientType>>("recipeIngredients")
                .Argument<NonNullGraphType<IntGraphType>>("recipeId").ResolveAsync(async context =>
            {
                var recipeId = context.GetArgument<int>("recipeId");
                return await recipeRepository.GetIngredientsAsync(recipeId);
            });

            Field<IngredientType>("recipeIngredient")
                .Argument<NonNullGraphType<IntGraphType>>("recipeId").Argument<NonNullGraphType<IntGraphType>>("ingredientId").ResolveAsync(async context =>
            {
                var recipeId = context.GetArgument<int>("recipeId");
                var ingredientId = context.GetArgument<int>("ingredientId");

                return await recipeRepository.GetIngridientByIdAsync(ingredientId, recipeId);
            });
        }
    }
}
