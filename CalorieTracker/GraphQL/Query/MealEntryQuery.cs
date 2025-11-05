using System.Data;
using CalorieTracker.Graphql.Types;
using CalorieTracker.GraphQL.Types;
using CalorieTracker.Models;
using CalorieTracker.Repositories;
using GraphQL;
using GraphQL.Types;

namespace CalorieTracker.Graphql;

public class MealEntryQuery : ObjectGraphType<object>
{
    public MealEntryQuery(IMealEntryRepository mealEntryRepo, IMealEntryFullRepository mealEntryFullRepo)
    {
        Field<MealEntryFullType>("getByUserId")
            .ResolveAsync(async context =>
            {
                var id = context.GetUserId();

                var nutritions = new Nutritions();
                
                var mealEntries = await mealEntryFullRepo.GetFullMealEntriesByUserIdAsync(id);
                
                foreach (var item in mealEntries)
                {
                    nutritions.CalorieAmount += item?.Nutritions.CalorieAmount ?? 0;
                    nutritions.Carbohydrates += item?.Nutritions.Carbohydrates ?? 0;
                    nutritions.Fat += item?.Nutritions.Fat ?? 0;
                    nutritions.Protein += item?.Nutritions.Protein ?? 0;
                }

                return new
                {
                    nutritions,
                    mealEntries
                };
            });

        Field<MealEntryFullType>("getByDate")
            .Argument<NonNullGraphType<DateGraphType>>("date")
            .ResolveAsync(async context =>
            {
                var id = context.GetUserId();
                var date = context.GetArgument<DateTime>("date");

                var nutritions = new Nutritions();
                
                var mealEntries = await mealEntryFullRepo.GetFullMealEntriesByDateAsync(id, date);
                
                foreach (var item in mealEntries)
                {
                    nutritions.CalorieAmount += item?.Nutritions.CalorieAmount ?? 0;
                    nutritions.Carbohydrates += item?.Nutritions.Carbohydrates ?? 0;
                    nutritions.Fat += item?.Nutritions.Fat ?? 0;
                    nutritions.Protein += item?.Nutritions.Protein ?? 0;
                }

                return new
                {
                    nutritions,
                    mealEntries
                };
            });

    }
}