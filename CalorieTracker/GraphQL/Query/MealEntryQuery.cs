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
        Field<ListGraphType<MealEntryFullType>>("getByUserId")
            .ResolveAsync(async context =>
            {
                var id = context.GetUserId();
                
                return await mealEntryFullRepo.GetFullMealEntriesByUserIdAsync(id);
            });

        Field<ListGraphType<MealEntryFullType>>("getByDate")
            .Argument<NonNullGraphType<DateGraphType>>("date")
            .ResolveAsync(async context =>
            {
                var id = context.GetUserId();
                var date = context.GetArgument<DateTime>("date");
                
                return await mealEntryFullRepo.GetFullMealEntriesByDateAsync(id, date);
            });

    }
}