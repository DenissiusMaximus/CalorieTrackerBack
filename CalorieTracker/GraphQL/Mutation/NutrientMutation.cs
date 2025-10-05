using System.Data;
using CalorieTracker.Graphql.Types;
using CalorieTracker.Models;
using CalorieTracker.Repositories;
using CalorieTracker.Repositories.Nutrition;
using GraphQL;
using GraphQL.Types;

namespace CalorieTracker.Graphql
{
    public class NutrientMutation : ObjectGraphType
    {
        public NutrientMutation(IServiceProvider sp)
        {
            var nutrientRepository = sp.GetRequiredService<INutritionRepository<Nutrient>>();
            
            Field<NutrientType>("createNutrient")
                .Argument<NonNullGraphType<NutrientInputType>>("nutrient")
                .ResolveAsync(async context =>
                {
                    var argument = context.GetArgument<Nutrient>("nutrient");
                    return await nutrientRepository.CreateAsync(argument);
                });

            Field<NutrientType>("updateNutrient")
               .Argument<NonNullGraphType<NutrientInputType>>("nutrient")
               .ResolveAsync(async context =>
               {
                   var argument = context.GetArgument<Nutrient>("nutrient");
                   return await nutrientRepository.UpdateAsync(argument);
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
