using CalorieTracker.Graphql.Types;
using CalorieTracker.Models;
using CalorieTracker.Repositories.Nutrition;
using GraphQL;
using GraphQL.Types;

namespace CalorieTracker.GraphQL.Query
{
    public class NutrientQuery : ObjectGraphType
    {
        public NutrientQuery(INutritionRepository<Nutrient> nutrientRepository)
        {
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
