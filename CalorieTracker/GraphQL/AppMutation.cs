using System.Data;
using CalorieTracker.GraphQL;
using CalorieTracker.Models;
using GraphQL.Types;

namespace CalorieTracker.Graphql;

public class AppMutation : ObjectGraphType<Object>
{
    public AppMutation(IServiceProvider sp, JwtService jwtService)
    {
        Field<UserMutation>("user").Resolve(context => new { });
        Field<MealEntryMutation>("mealEntry").Resolve(context => new { });
        Field<CalorieLimitMutation>("calorieLimit").Resolve(context => new { });
        Field<FoodItemMutation>("foodItem").Resolve(context => new { });
        Field<MealTypeMutation>("mealType").Resolve(context => new { });
        Field<NutrientMutation>("nutrient").Resolve(context => new { });
        Field<CalorieMutation>("calorie").Resolve(context => new { });
        Field<RecipeMutation>("recipe").Resolve(context => new { });
    }
}