using System.Data;
using CalorieTracker.GraphQL.Types;
using CalorieTracker.Models;
using CalorieTracker.Repositories;
using GraphQL;
using GraphQL.Types;

namespace CalorieTracker.GraphQL
{
    public class RecipeQuery: ObjectGraphType
    {
        public RecipeQuery(IServiceProvider sp)
        {
            var recipeRepository = sp.GetRequiredService<IRecipeRepository>();
            
            Field<ListGraphType<RecipeType>>("recipes").Argument<NonNullGraphType<IntGraphType>>("userId").ResolveAsync(async context =>
            {
                var userId = context.GetArgument<int>("userId");
                return await recipeRepository.GetAllAsync(userId);
            });

            Field<RecipeType>("recipe").Argument<NonNullGraphType<IntGraphType>>("recipeId").ResolveAsync(async context =>
            {
                var recipeId = context.GetArgument<int>("recipeId");
                return await recipeRepository.GetByIdAsync(recipeId);
            });

            Field<ListGraphType<IngredientType>>("recipeIngredients").Argument<NonNullGraphType<IntGraphType>>("recipeId").ResolveAsync(async context =>
            {
                var recipeId = context.GetArgument<int>("recipeId");
                return await recipeRepository.GetIngridientsAsync(recipeId);
            });

            Field<IngredientType>("recipeIngredient").Argument<NonNullGraphType<IntGraphType>>("recipeId").Argument<NonNullGraphType<IntGraphType>>("ingredientId").ResolveAsync(async context =>
            {
                var recipeId = context.GetArgument<int>("recipeId");
                var ingredientId = context.GetArgument<int>("ingredientId");

                return await recipeRepository.GetIngridientByIdAsync(ingredientId, recipeId);
            });
        }
    }
}
