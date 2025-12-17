
using System.Data;
using CalorieTracker.GraphQL;
using CalorieTracker.GraphQL.Query;
using GraphQL.Types;

namespace CalorieTracker.Graphql;

public class AppQuery : ObjectGraphType<Object> 
{
    public AppQuery(IServiceProvider sp)
    {
        Field<MealEntryQuery>("mealEntry").Resolve(context => new { });
        Field<CalorieLimitQuery>("calorieLimit").Resolve(context => new { });
        Field<MealTypeQuery>("mealType").Resolve(context => new { });
        Field<RecipeQuery>("recipe").Resolve(context => new { });
        Field<CalorieQuery>("calorie").Resolve(context => new { });
        Field<NutrientQuery>("nutrient").Resolve(context => new { });
        Field<FoodItemQuery>("foodItem").Resolve(context => new { });
        Field<UserQuery>("user").Resolve(context => new { });
        Field<FoodItemFullQuery>("foodItemFull").Resolve(context => new { });
        Field<StatisticQuery>("statistics").Resolve(context => new { });
        Field<FatSecretQuery>("fatSecret").Resolve(context => new { });
    }
}
