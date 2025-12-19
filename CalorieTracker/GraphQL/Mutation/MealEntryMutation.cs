using CalorieTracker.Graphql.Types;
using CalorieTracker.Models;
using CalorieTracker.Repositories;
using GraphQL;
using GraphQL.Types;

namespace CalorieTracker.Graphql;

public class MealEntryMutation : ObjectGraphType<Object>
{
    public MealEntryMutation(IMealEntryFullRepository mealEntryFullRepo, IFoodItemRepository foodItemRepo, IRecipeRepository recipeRepo, IRecipeEntryRepository recipeEntryRepo, IFoodEntryRepository foodEntryRepo)
    {
        Field<BooleanGraphType>("deleteMealEntry")
            .Arguments(new QueryArguments(
                new QueryArgument<NonNullGraphType<IntGraphType>> { Name = "id" }
            ))
            .ResolveAsync(async context =>
            {
                var userId = context.GetUserId();
                
                var id = context.GetArgument<int>("id");
                
                return await mealEntryFullRepo.DeleteAsync(id, userId);
            });
        
        Field<BooleanGraphType>("deleteRecipeEntry")
            .Arguments(new QueryArguments(
                new QueryArgument<NonNullGraphType<IntGraphType>> { Name = "id" }
            ))
            .ResolveAsync(async context =>
            {
                var userId = context.GetUserId();
                
                var id = context.GetArgument<int>("id");

                return await recipeEntryRepo.DeleteAsync(id, userId);
            });
        
        Field<BooleanGraphType>("deleteFoodEntry")
            .Arguments(new QueryArguments(
                new QueryArgument<NonNullGraphType<IntGraphType>> { Name = "id" }
            ))
            .ResolveAsync(async context =>
            {
                var userId = context.GetUserId();
                
                var id = context.GetArgument<int>("id");

                return await foodEntryRepo.DeleteAsync(id, userId);
            });
        
        Field<BooleanGraphType>("addMealEntryByFatSecretId")
            .Arguments(new QueryArguments(
                new QueryArgument<IntGraphType>{ Name = "mealTypeId" },
                new QueryArgument<NonNullGraphType<DecimalGraphType>>{ Name = "weightGrams" },
                new QueryArgument<DateGraphType>{ Name = "consumedAt" },
                new QueryArgument<NonNullGraphType<IntGraphType>>{ Name = "fatSecretId" },
                new QueryArgument<NonNullGraphType<EnumerationGraphType<MealEntryItemType>>>{ Name = "type" }
            )).ResolveAsync(async context =>
            {
                var userId = context.GetUserId();
                
                var mealTypeId = context.GetArgument<int?>("mealTypeId");
                var weightGrams = context.GetArgument<decimal>("weightGrams");
                var consumedAt = context.GetArgument<DateTime?>("consumedAt");
                var fatSecretId = context.GetArgument<int>("fatSecretId");
                var type = context.GetArgument<MealEntryItemType>("type");
                    
                var res = await mealEntryFullRepo.CreateAsync(consumedAt, userId, fatSecretId, mealTypeId, weightGrams, type);
                
                return res;
            });
        
        Field<BooleanGraphType>("addMealEntry")
            .Arguments(new QueryArguments(
                new QueryArgument<NonNullGraphType<MealEntryInputType>> { Name = "mealEntryInput" }
            ))
            .ResolveAsync(async context =>
            {
                var userId = context.GetUserId();
                
                var input = context.GetArgument<Dictionary<string, object>>("mealEntryInput");

                var mealTypeId = Convert.ToInt32(input["mealTypeId"]);
                var weightGrams = Convert.ToDecimal(input["weightGrams"]);
                var consumedAt = input.ContainsKey("consumedAt") ? (DateTime?)Convert.ToDateTime(input["consumedAt"]) : null;
                var recipeId = input.ContainsKey("recipeId") ? (int?)Convert.ToInt32(input["recipeId"]) : null;
                var foodItemId = input.ContainsKey("foodItemId") ? (int?)Convert.ToInt32(input["foodItemId"]) : null;

                bool returnded = false;
                
                if (foodItemId is not null)
                {
                    var foodItem = await foodItemRepo.GetByIdAsync(foodItemId.Value);
                    var res = await mealEntryFullRepo.CreateAsync(consumedAt, userId, foodItem, mealTypeId, weightGrams);
                    if(res) returnded = true;
                    else returnded = false;
                }
                if (recipeId is not null)
                {
                    var recipe = await recipeRepo.GetByIdAsync(recipeId.Value);
                    var res = await mealEntryFullRepo.CreateAsync(consumedAt, userId, recipe, mealTypeId, weightGrams);
                    if(res) returnded = true;
                    else returnded = false;
                }
                
                return returnded;
            });
    }
}