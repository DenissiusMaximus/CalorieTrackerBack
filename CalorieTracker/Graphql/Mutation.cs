using CalorieTracker.Graphql.Types;
using CalorieTracker.Models;
using CalorieTracker.Repositories.Nutrition;
using GraphQL;
using GraphQL.Builders;
using GraphQL.Resolvers;
using GraphQL.Types;
using System.Data;

namespace CalorieTracker.Graphql
{
    public class Mutation : ObjectGraphType
    {
        public Mutation(CalorieRepository calorieRepository,
            NutrientRepository nutrientRepository)
        {
            Field<CalorieType>("createCalorie")
                .Argument<NonNullGraphType<CalorieInputType>>("calorie")
                .ResolveAsync(async context =>
                {
                    var argument = context.GetArgument<Calorie>("calorie");
                    return await calorieRepository.CreateAsync(argument);
                });

            Field<NutrientType>("createNutrient")
                .Argument<NonNullGraphType<NutrientInputType>>("nutrient")
                .ResolveAsync(async context =>
                {
                    var argument = context.GetArgument<Nutrient>("nutrient");
                    return await nutrientRepository.CreateAsync(argument);
                });

            Field<CalorieType>("updateCalorie")
                .Argument<NonNullGraphType<CalorieInputType>>("calorie")
                .ResolveAsync(async context =>
                {
                    var argument = context.GetArgument<Calorie>("calorie");
                    return await calorieRepository.UpdateAsync(argument);
                });

            Field<NutrientType>("updateNutrient")
               .Argument<NonNullGraphType<NutrientInputType>>("nutrient")
               .ResolveAsync(async context =>
               {
                   var argument = context.GetArgument<Nutrient>("nutrient");
                   return await nutrientRepository.UpdateAsync(argument);
               });

            Field<CalorieType>("getCalorieByFoodItemId")
               .Argument<NonNullGraphType<IntGraphType>>("id")
               .ResolveAsync(async context =>
               {
                   var argument = context.GetArgument<int>("id");
                   return await calorieRepository.GetByFoodItemIdAsync(argument);
               });

            Field<NutrientType>("getNutrientByFoodItemId")
              .Argument<NonNullGraphType<IntGraphType>>("id")
              .ResolveAsync(async context =>
              {
                  var argument = context.GetArgument<int>("id");
                  return await nutrientRepository.GetByFoodItemIdAsync(argument);
              });
        }
    }
}
