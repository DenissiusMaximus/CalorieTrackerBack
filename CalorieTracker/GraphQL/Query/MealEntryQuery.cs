using System.Data;
using CalorieTracker.Graphql.Types;
using CalorieTracker.Models;
using CalorieTracker.Repositories;
using GraphQL;
using GraphQL.Types;

namespace CalorieTracker.Graphql;

public class MealEntryQuery : ObjectGraphType<object>
{
    public MealEntryQuery(IMealEntryRepository mealEntryRepo, IFoodEntryRepository foodEntryRepo, IRecipeEntryRepository recipeEntryRepo)
    {
        Field<StringGraphType>("getByUserId")
            .ResolveAsync(async context =>
            {
                // var id = context.GetUserId();
                //
                // var mealEntries = await mealEntryRepo.GetByUserId(id);
                // var mealEentryList = mealEntries.ToList();
                // List<FoodEntry?> foodEntries = new();
                // List<RecipeEntry?> recipeEntries = new();
                //
                // foreach (var mealEntry in mealEntries)
                // {
                //     var foodEntry = await foodEntryRepo.GetByMealEntryIdAsync(mealEntry.Id);
                //     if (foodEntry != null)
                //         foodEntries.Add(foodEntry);
                //
                //     var recipeEntry = await recipeEntryRepo.GetByMealEntryIdAsync(mealEntry.Id);
                //     if (recipeEntry != null)
                //         recipeEntries.Add(recipeEntry);
                // }
                //
                // return new
                // {
                //     mealEentryList,
                //     foodEntries,
                //     recipeEntries
                // };

                return "123";
            });

        // Field<ListGraphType<MealEntryType>>("getByDate")
        //     .Arguments(new QueryArguments(
        //         new QueryArgument<NonNullGraphType<DateGraphType>> { Name = "date" }
        //     ))
        //     .ResolveAsync(async context =>
        //     {
        //         var userId = context.GetUserId();
        //
        //         var date = context.GetArgument<DateTime>("date");

                // var res = await mealEntryRepo.GetByConsumedAtAsync(date);

                // return res;
        //     });
        //
        // Field<MealEntryType>("getByMealEntryId")
        //     .Arguments(new QueryArguments(
        //         new QueryArgument<NonNullGraphType<IntGraphType>> { Name = "id" }
        //     ))
        //     .ResolveAsync(async context =>
        //     {
        //         var userId = context.GetUserId();
        //
        //         var id = context.GetArgument<int>("id");
        //
        //         var res = await mealEntryRepo.GetByIdAsync(id);
        //
        //         if (res.UserId != userId)
        //             throw new ExecutionError("You are not authorized to view this entry");
        //
        //         return res;
        //     });

        // Field<MealEntryType>("getByConsumedType")
        //     .Arguments(new QueryArguments(
        //         new QueryArgument<NonNullGraphType<DateGraphType>> { Name = "date" }
        //     ))
        //     .ResolveAsync(async context =>
        //     {
        //         var userId =  context.GetUserId();
        //
        //         var consumedAt = context.GetArgument<DateTime>("date");
        //
        //         var res = await mealEntryRepo.GetByConsumedAt(consumedAt);
        //
        //         if (res.UserId != userId)
        //             throw new ExecutionError("You are not authorized to view this entry");
        //
        //         return res;
        //     });
    }
}