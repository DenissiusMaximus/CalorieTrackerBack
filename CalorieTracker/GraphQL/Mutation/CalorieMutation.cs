using System.Data;
using CalorieTracker.Graphql.Types;
using CalorieTracker.Models;
using CalorieTracker.Repositories;
using CalorieTracker.Repositories.Nutrition;
using GraphQL;
using GraphQL.Types;

namespace CalorieTracker.Graphql
{
    public class CalorieMutation : ObjectGraphType
    {
        public CalorieMutation(IServiceProvider sp)
        {
            var calorieRepository = sp.GetRequiredService<INutritionRepository<Calorie>>();
            
            Field<CalorieType>("createCalorie")
                .Argument<NonNullGraphType<CalorieInputType>>("calorie")
                .ResolveAsync(async context =>
                {
                    var argument = context.GetArgument<Calorie>("calorie");
                    return await calorieRepository.CreateAsync(argument);
                });

            Field<CalorieType>("updateCalorie")
                .Argument<NonNullGraphType<CalorieInputType>>("calorie")
                .ResolveAsync(async context =>
                {
                    var argument = context.GetArgument<Calorie>("calorie");
                    return await calorieRepository.UpdateAsync(argument);
                });

            Field<CalorieType>("getCalorieByFoodItemId")
               .Argument<NonNullGraphType<IntGraphType>>("id")
               .ResolveAsync(async context =>
               {
                   var argument = context.GetArgument<int>("id");
                   return await calorieRepository.GetByFoodItemIdAsync(argument);
               });
        }
    }
}
