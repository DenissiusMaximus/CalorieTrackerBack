using System.Data;
using CalorieTracker.GraphQL;
using CalorieTracker.Models;
using GraphQL.Types;

namespace CalorieTracker.Graphql;

public class AppMutation : ObjectGraphType<Object>
{
    public AppMutation(IServiceProvider sp, JwtService jwtService)
    {
        Field<UserMutation>("user").Resolve(context => new { sp, jwtService });
        Field<MealEntryMutation>("mealEntry").Resolve(context => new { sp });
        Field<CalorieLimitMutation>("calorieLimit").Resolve(context => new { sp });
        Field<FoodItemMutation>("foodItem").Resolve(context => new { sp });
        Field<MealTypeMutation>("mealType").Resolve(context => new { sp });
        Field<NutrientMutation>("nutrient").Resolve(context => new { sp });
        Field<CalorieMutation>("calorie").Resolve(context => new { sp });
        Field<RecipeMutation>("recipe").Resolve(context => new { sp });
    }
}