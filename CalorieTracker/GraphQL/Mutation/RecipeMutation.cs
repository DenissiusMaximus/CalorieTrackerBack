using System.Data;
using CalorieTracker.Graphql;
using CalorieTracker.GraphQL.Inputs;
using CalorieTracker.GraphQL.Types;
using CalorieTracker.Models;
using CalorieTracker.Repositories;
using GraphQL;
using GraphQL.Types;

namespace CalorieTracker.GraphQL
{
    public class RecipeMutation : ObjectGraphType
    {
        public RecipeMutation(IRecipeRepository recipeRepository)
        {
            Field<RecipeType>("addRecipe").Argument<NonNullGraphType<AddRecipeInputType>>("recipe").ResolveAsync(async
                context =>
            {
                var recipe = context.GetArgument<Recipe>("recipe");
                recipe.UserId = context.GetUserId();
                return await recipeRepository.CreateAsync(recipe);
            });

            Field<RecipeType>("updateRecipe").Argument<NonNullGraphType<UpdateRecipeInputType>>("recipe")
                .ResolveAsync(async context =>
                {
                    var recipe = context.GetArgument<Recipe>("recipe");
                    recipe.UserId = context.GetUserId();
                    return await recipeRepository.UpdateAsync(recipe);
                });

            Field<RecipeType>("deleteRecipe").Argument<NonNullGraphType<IntGraphType>>("recipeId").ResolveAsync(async context =>
                {
                    var recipeId = context.GetArgument<int>("recipeId");
                    return await recipeRepository.DeleteAsync(recipeId, context.GetUserId());
                });

            Field<IngredientType>("addIngredient").Argument<NonNullGraphType<IntGraphType>>("recipeId")
                .Argument<NonNullGraphType<IngredientInputType>>("ingredient").ResolveAsync(async context =>
                {
                    var recipeId = context.GetArgument<int>("recipeId");
                    var ingridient = context.GetArgument<Ingredient>("ingredient");
                    ingridient.RecipeId = recipeId;

                    return await recipeRepository.AddIngridientAsync(ingridient);
                });

            Field<IngredientType>("removeIngredient").Argument<NonNullGraphType<IntGraphType>>("recipeId")
                .Argument<NonNullGraphType<IntGraphType>>("ingredientId").ResolveAsync(async context =>
                {
                    var recipeId = context.GetArgument<int>("recipeId");
                    var ingredientId = context.GetArgument<int>("ingredientId");

                    return await recipeRepository.RemoveIngridientAsync(ingredientId, recipeId);
                });
        }
    }
}