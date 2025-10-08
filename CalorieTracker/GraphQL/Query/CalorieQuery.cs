using CalorieTracker.Graphql.Types;
using CalorieTracker.Models;
using CalorieTracker.Repositories.Nutrition;
using GraphQL;
using GraphQL.Types;

namespace CalorieTracker.GraphQL.Query
{
    public class CalorieQuery : ObjectGraphType
    {
        public CalorieQuery(INutritionRepository<Calorie> calorieRepository)
        {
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
